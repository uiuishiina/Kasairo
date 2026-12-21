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
        private StaticColorManager colorManager;

        const float timeSpan = 0.01f;

        CancellationTokenSource cancelTaken = new();

        public ClothesModel(ClothData clothes)
        {
            init(clothes);
        }

        public ClothesModel(ColorState paintedColor = ColorState.None, ClothingType clothingType = ClothingType.None)
        {
            init(new ClothData(paintedColor, clothingType));
        }

        private void init(ClothData clothes)
        {
            _clothes = clothes;

            colorManager = StaticColorManager.Instance_;
        }
    }
}
