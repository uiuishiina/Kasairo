using UnityEngine;
using Assets.Scripts.Game.GameSystem;
using Assets.Scripts.Game.GameColor;

namespace Assets.Scripts.Game.StageObject.CheckingClothing
{
    /// <summary>
    /// 納品をするクラス
    /// </summary>
    public class Delivery : CheckClothingObject
    {
        /// <summary>
        /// 納品をする関数
        /// </summary>
        /// <param name="ownedClothing"></param>
        public override void ObjectAction(OwnedClothing ownedClothing)
        {
            if (!Check(ownedClothing)) return;//playerが衣類を持っていなかったらここで終わり

            OrderManager.Instance.Submission(ownedClothing.OwnedClothes);

            ownedClothing.RemoveClothing();
        }
    }
}