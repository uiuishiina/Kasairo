using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.GameColor.Clothes;
using UnityEngine;

namespace Assets.Scripts.Game.StageObject.CheckingClothing.PutableClothing.Mashine
{
    /// <summary>
    /// ミシンのクラス(このクラスはα版では実装しない)
    /// </summary>
    public class SewingMachine : MachineObject
    {
        private ColorState state_ = ColorState.None;
        [SerializeField] ClothingType type_ = ClothingType.None;
        [SerializeField] Material _material;
        public override void ObjectAction(OwnedClothing ownedClothing)
        {
            if (!ownedClothing.HasOwnedClothes)
            {
                return;
            }
            //クールタイム中かを判定する
            if (IsCool()) return;

            state_ = ownedClothing.OwnedClothes.PaintedColor;
            //上書きする前のObjectAction処理を実行させる
            //機械オブジェクト側が衣類を持っているかどうか
            if (HasClothes())
            {
                //playerが衣類を持っているかどうか(持っていないなら処理する)
                if (!Check(ownedClothing))
                {
                    GameColor.Clothes.ClothData cloth = new GameColor.Clothes.ClothData(state_, type_);
                    ClothesModel model = new ClothesModel(_material, cloth);
                    //playerが機械オブジェクトから衣類を取る
                    ownedClothing.AddClothing(model);
                }
            }
            else
            {
                //playerが衣類を持っているかどうか(持っているなら処理する)
                if (Check(ownedClothing))
                {
                    //機械オブジェクトにクールタイムを設ける
                    ApplyCoolTime();
                    //playerが機械オブジェクトに衣類を置く
                    PutCloth(ownedClothing);
                }
            }

            //機械オブジェクト側が衣類を持っているかどうかを判定する
            if (Model == null) return;

            //マテリアルの色をNoneにする
            Model.PaintClear();
        }
    }
}