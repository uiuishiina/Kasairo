using Assets.Scripts.Game.GameUI;
using Assets.Scripts.Game.GameUI.Result;
using Assets.Scripts.Utility.StaticObjects;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace Assets.Scripts.Game.GameSystem
{
    /// <summary>
    /// ゲームのメインサイクルを管理する
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] bool Display;

        [SerializeField, Tooltip("開店準備時間的な")] private int PreparationTime = 2;
        [SerializeField, Tooltip("営業時間")] private int BusinessHoursTime = 120;

        //開店準備のカウントダウントークン
        private CancellationTokenSource PreparationToken;
        //開店中のカウントダウントークン
        private CancellationTokenSource CurrentlyOpenToken;


        private void Awake()
        {

            if (Instance != null && Instance != this)
            {
                Destroy(Instance);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            Result.Instance.gameObject.SetActive(false);
            GameUiManager.Instance_.Initialization(BusinessHoursTime);
        }

        private void OnDisable()
        {
            PreparationToken = DelateToken(PreparationToken);
            CurrentlyOpenToken = DelateToken(CurrentlyOpenToken);
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        /// <summary>
        /// ゲームの開始  信号を受けて開始
        /// </summary>
        public async UniTask PreparationbeginsAsync()
        {
            GameUiManager.Instance_.Initialization(BusinessHoursTime); 

            //中途リアルなど　一枚挟むが進ませない
            await UniTask.WaitWhile(() => Display);

            StaticInputManager.Instance_.ChangeActionMap(MapName.Player);

            //開始前の準備
            PreparationToken = new CancellationTokenSource();
            await TimerAsync(PreparationTime, PreparationToken.Token);
            PreparationToken.Dispose();
            PreparationToken = null;

            //開始
            //オーダーの追加処理を始める
            OrderManager.Instance.GameTrigger();
            CurrentlyOpenToken = new CancellationTokenSource();
            await TimerAsync(BusinessHoursTime, CurrentlyOpenToken.Token, true);
            CurrentlyOpenToken.Dispose();
            CurrentlyOpenToken = null;
            //オーダーの追加処理を止める
            OrderManager.Instance.StopOrder();

            //リザルトの表示

            StaticInputManager.Instance_.ChangeActionMap(MapName.UI);

            Result.Instance.gameObject.SetActive(true);
            Result.Instance.ShowResult();//リザルトの表示
        }

        /// <summary>
        /// 開店準備期間
        /// </summary>
        async UniTask TimerAsync(int time, CancellationToken token, bool start = false)
        {
            for (int i = 0; i < time; i++)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: token);

                if (start)
                {
                    GameUiManager.Instance_.TimerManager.UpdateTimer();
                }
            }
        }


        /// <summary>
        /// トークンの削除
        /// </summary>
        /// <param name="token">トークン</param>
        private CancellationTokenSource DelateToken(CancellationTokenSource token)
        {
            if (token != null)
            {
                token.Cancel();
                token.Dispose();
            }
            return null;
        }


        public void ReStart()
        {
            //リザルトの表示
            Start();

            //その他、リセットをする
            IEnumerable<IReset> resets = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IReset>();
            foreach(IReset reset in resets)
            {
                reset.IReset();
            }
        }
    }
}