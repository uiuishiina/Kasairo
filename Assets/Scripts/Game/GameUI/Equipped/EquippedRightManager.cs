using Assets.Scripts.Game.GameColor.Clothes;
using System;
using System.Diagnostics;

namespace Assets.Scripts.Game.GameUI.Equipped.Right
{
    /// <summary>
    /// 右側の衣類表示
    /// </summary>
    public class EquippedRightManager
    {
        /// <summary>
        /// 所持衣類イベント
        /// </summary>
        public Action<ClothData> ChangeEvent;

        /// <summary>
        /// 所持衣類表示を変える
        /// </summary>
        /// <param name="clothes">変更後の服 nullなら非表示</param>
        public void ChangeClothes(ClothData clothes = null)
        {
            ChangeEvent?.Invoke(clothes);
        }
    }
}

