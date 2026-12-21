using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.GameColor.Clothes;
using Assets.Scripts.Game.GameUI;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scripts.Game.GameSystem
{
    /// <summary>
    /// オーダーのマネージャー
    /// </summary>
    public class OrderManager : MonoBehaviour
    {
        /// <summary>
        /// オーダーの
        /// </summary>
        public static OrderManager Instance { get; private set; }

        /// <summary>
        /// オーダーの最大数
        /// </summary>
        private const int MaxOrder = 4;

        [SerializeField, Tooltip("オーダー追加までの時間 x_最小 y_最大")]
        Vector2 WaitTime;

        /// <summary>
        /// オーダーに出す色の種類
        /// </summary>
        [SerializeField] private List<ColorState> SetColor = new();
        /// <summary>
        /// オーダーに出す衣類の種類
        /// </summary>
        [SerializeField] private List<ClothingType> SetClothing = new();

        /// <summary>
        /// 今のオーダー
        /// </summary>
        private List<GameColor.Clothes.ClothData> OrderList = new(MaxOrder);

        //オーダーのキャンセルトークン
        private CancellationTokenSource OrderToken = null;

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDisable()
        {
            if (OrderToken != null)
            {
                OrderToken.Cancel();
                OrderToken.Dispose();
                OrderToken = null;
            }
            Instance = null; 
        }

        /// <summary>
        /// オーダーの全削除
        /// </summary>
        public void Initialized()
        {
            OrderList.Clear();
            if(OrderToken != null )
            {
                OrderToken.Cancel();
                OrderToken.Dispose();
                OrderToken = null;
            }
        }

        /// <summary>
        /// オーダーの追加開始
        /// </summary>
        public void GameTrigger()
        {
            OrderToken = new CancellationTokenSource();

            AddOrderAsync().Forget();
        }

        private async UniTask AddOrderAsync()
        {
            while (true)
            {
                await UniTask.WaitWhile(() =>  OrderList.Count >= MaxOrder, cancellationToken: OrderToken.Token);

                float time = Random.Range(WaitTime.x, WaitTime.y);

                await UniTask.Delay(TimeSpan.FromSeconds(time), cancellationToken: OrderToken.Token);

                AddOrder();
            }
        }

        /// <summary>
        /// オーダーの停止
        /// </summary>
        public void StopOrder()
        {
            if (OrderToken != null)
            {
                OrderToken.Cancel();
                OrderToken.Dispose();
                OrderToken = null;
            }
        }

        /// <summary>
        /// 注文の追加
        /// </summary>
        private void AddOrder()
        {
            if (OrderList.Count >= MaxOrder) return;

            var newOrder = new GameColor.Clothes.ClothData(SetColor[RandomValue(SetColor.Count)], SetClothing[RandomValue(SetClothing.Count)]);

            GameUiManager.Instance_.OrderManager.AddOrder(newOrder);

            OrderList.Add(newOrder);
        }
        
        /// <summary>
        /// ランダムな値を返す
        /// </summary>
        /// <param name="maxValue">最大値</param>
        /// <returns>値</returns>
        private int RandomValue(int maxValue)
        {
            return Random.Range(0, maxValue);
        }
        
        /// <summary>
        /// 服の提出
        /// </summary>
        /// <param name="clothes">渡したい服のデータ</param>
        public void Submission(GameColor.Clothes.ClothData clothes)
        {
            for (int i = 0; i < OrderList.Count; i++)
            {
                if(OrderList[i].PaintedColor == clothes.PaintedColor && OrderList[i].CurrentClothingType == clothes.CurrentClothingType)
                {
                    int score = 0;
                    switch (clothes.PaintedColor)
                    {
                        case ColorState.Red: case ColorState.Blue: case ColorState.Yellow:
                            score = 100;
                            break;
                        case ColorState.Purple: case ColorState.Green: case ColorState.Orange:
                            score = 250;
                            break;
                        case ColorState.Black:
                            score = 500;
                            break;
                        default:
                            Debug.LogError("存在しない色を提出");
                            score = 999999999;
                            break;
                    }

                    GameUiManager.Instance_.ScoreManager.AddScorePoint(score);
                    GameUiManager.Instance_.OrderManager.RemoveOrder(i);


                    //  整合性が取れない変な挙動したため追加
                    //  おそらく削除する予定だと思うためRemove
                    OrderList.RemoveAt(i);
                    return;
                }
            }

            GameUiManager.Instance_.ScoreManager.AddScorePoint(-50);
        }

    }
}
