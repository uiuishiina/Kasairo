using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject.Mashine
{
    /// <summary>
    /// 洗濯機のクラス
    /// </summary>
    public class WashingMachine : MachineObject
    {
        /// <summary>
        /// playerが洗濯機に触れた瞬間に発動する、洗濯機側の仮想関数
        /// </summary>
        /// <param name="ownedClothing">playerの衣類</param>
        public override void ObjectAction(OwnedClothing ownedClothing)
        {
            if (iscool()) return;

            base.ObjectAction(ownedClothing);

            if (Model == null) return;

            Model.PaintClear();

            Debug.Log(Model._clothes.PaintedColor);
        }
    }
}