using Assets.Scripts.Game.GameColor;
using UnityEngine;

namespace Assets.Scripts.Game.StageObject.CheckingClothing.PutableClothing.Mashine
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
            //クールタイム中かを判定する
            if (IsCool()) return;

            //上書きする前のObjectAction処理を実行させる
            base.ObjectAction(ownedClothing);

            //機械オブジェクト側が衣類を持っているかどうかを判定する
            if (Model == null) return;

            //マテリアルの色をNoneにする
            Model.PaintClear();
        }
    }
}