using Assets.Scripts.Game.GameColor.Clothes;
using System;

namespace Assets.Scripts.Game.GameUI.Order
{
    /// <summary>
    /// 注文を管理するクラス
    /// </summary>
    public class OrderManager
    {

        /// <summary>
        /// 表示内容を変える事を伝えるイベント
        /// </summary>
        public event Action<ClothData> AddOrderEvent = null;
        public event Action<int> RemoveOrderEvent = null;

        /// <summary>
        /// オーダーの初期化
        /// </summary>
        public void Initialization()
        {

        }

        /// <summary>
        /// UIにオーダーを追加申請
        /// </summary>
        /// <param name="material">表示したいマテリアル</param>
        public void AddOrder(ClothData clothes)
        {
            AddOrderEvent?.Invoke(clothes);
        }

        /// <summary>
        /// オーダーUIの削除イベント
        /// </summary>
        /// <param name="number"></param>
        public void RemoveOrder(int number)
        {
            RemoveOrderEvent?.Invoke(number);
        }
    }

}
