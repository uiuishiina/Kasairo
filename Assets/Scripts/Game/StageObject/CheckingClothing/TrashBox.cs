using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.GameUI;

namespace Assets.Scripts.Game.StageObject.CheckingClothing
{
    /// <summary>
    /// ゴミ箱のクラス
    /// </summary>
    public class TrashBox : CheckClothingObject
    {
        /// <summary>
        /// playerが衣類を持っていたら捨てる関数
        /// </summary>
        /// <param name="myclothe">playerの衣類</param>
        public override void ObjectAction(OwnedClothing myclothe)
        {
            if (!Check(myclothe)) return;//playerが衣類を持っていなかったらここで終わり

            GameUiManager.Instance_.ScoreManager.AddScorePoint(-100);

            myclothe.RemoveClothing();
        }
    }
}