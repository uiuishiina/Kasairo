using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.GameColor.Clothes;
using UnityEngine;

namespace Assets.Scripts.Game.StageObject.CheckingClothing
{

    public class ChestObject : CheckClothingObject
    {
        [SerializeField] ColorState state_ = ColorState.None;
        [SerializeField] ClothingType type_ = ClothingType.None;
        public override void ObjectAction(OwnedClothing myclothe)
        {
            if(myclothe.HasOwnedClothes){
                return;
            }

            GameColor.Clothes.ClothData cloth = new GameColor.Clothes.ClothData(state_, type_);
            ClothesModel model = new ClothesModel(cloth);

            myclothe.AddClothing(model);
        }
    }
}