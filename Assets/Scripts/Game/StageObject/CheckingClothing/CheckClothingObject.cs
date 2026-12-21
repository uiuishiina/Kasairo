using Assets.Scripts.Game.GameColor;

namespace Assets.Scripts.Game.StageObject.CheckingClothing
{
    /// <summary>
    /// OtherObjectを継承している、player側が衣類を持っているかどうか調べる必要があるクラスの親クラス
    /// </summary>
    public class CheckClothingObject : IStageObject
    {
        /// <summary>
        /// player側が衣類を持っているかどうかの確認(DeskとMashineObjectで関数の中身を変えたいので仮想関数にしている)
        /// </summary>
        /// <param name="ownedClothing">playerの衣類</param>
        /// <returns>持っているかどうか(持っていたらtrue、なかったらfalse)</returns>
        protected bool Check(OwnedClothing ownedClothing)
        {
            return ownedClothing.Model != null;
        }
    }
}