using Assets.Scripts.Game.GameColor.Clothes;
using Assets.Scripts.Utility.StaticObjects;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using Color = UnityEngine.Color;


namespace Assets.Scripts.Game.GameColor
{
    public class ClothesModel
    {
        /// <summary>
        /// シャワーの色を服に塗るためのクラス
        /// </summary>
        public ClothData _clothes;

        private Material _material;

        public Material Marerial => _material;
        private StaticColorManager colorManager;

        const float timeSpan = 0.01f;

        CancellationTokenSource cancelTaken = new();

        public ClothesModel(Material material, ClothData clothes)
        {
            init(material, clothes);
        }

        public ClothesModel(Material material, ColorState paintedColor = ColorState.None, ClothingType clothingType = ClothingType.None)
        {
            init(material, new ClothData(paintedColor, clothingType));
        }

        private void init(Material material, ClothData clothes)
        {
            _clothes = clothes;
            _material = new Material(material);

            colorManager = StaticColorManager.Instance_;
            _material.SetColor("_BaseColor", colorManager.ColorSettings[_clothes.PaintedColor]);
        }

        ~ClothesModel()
        {
            _material = null;
        }

        /// <summary>
        /// シャワーの色を引数として持ってきて現在の服の色と混ぜて更新する
        /// </summary>
        /// <param name="color">シャワーの色が入る</param>
        public void PaintColor(PrimaryColorState color)
        {
            //  色が違うなら呼び出し
            if (!ColorJudge.JudgeColor(_clothes.PaintedColor, color))
            {
                cancelTaken.Cancel();
                cancelTaken = new CancellationTokenSource();

                _clothes.PaintColorClothes(color);
                _material.SetColor("_PaintColor", colorManager.ColorSettings[_clothes.PaintedColor]);

                ChengeColorTask(
                    "_PaintAmount",
                        colorManager.ColorSettings[_clothes.PaintedColor],
                        ((Color Color) =>
                        {
                            _material.SetColor("_BaseColor", Color);
                        })
                ).Forget();
            }
            else
            {
                Debug.Log("同色");
            }
        }

        /// <summary>
        /// 色をリセットする関数
        /// </summary>
        public void PaintClear()
        {

            if (!ColorJudge.JudgeColor(_clothes.PaintedColor, ColorState.None))
            {
                cancelTaken.Cancel();
                cancelTaken = new CancellationTokenSource();

                _clothes.ClearColor();
                _material.SetColor("_BaseColor", Color.white);

                ChengeColorTask(
                    "_ClearAmount",
                    Color.white,
                    ((Color Color) =>
                    {
                        _material.SetColor("_BaseColor", Color.white);
                        _material.SetColor("_PaintColor", Color.white);
                        _material.SetFloat("_PaintAmount", 0);
                        _material.SetFloat("_ClearAmount", 0);
                    })
                ).Forget();
            }
        }


        async UniTask ChengeColorTask(string name, Color color, UnityAction<Color> unityEvent)
        {
            float amount = 0.0f;
            while (amount < 1)
            {
                amount += timeSpan;
                _material.SetFloat(name, amount);
                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(timeSpan), cancellationToken: cancelTaken.Token);
                }
                catch
                {
                    break;
                }
            }
            unityEvent?.Invoke(color);
        }
    }
}
