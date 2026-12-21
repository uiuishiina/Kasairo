using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Game.GameColor.Clothes;
using Assets.Scripts.Game.GameColor;

namespace Assets.Scripts.Game.GameUI.Order
{
    /// <summary>
    /// オーダーを参照・表示するクラス
    /// </summary>
    public class OrderUi : MonoBehaviour
    {
        //服の種類  
        private const string Type_None = "_TYPE_NONE";
        private const string Type_Hoodie = "_TYPE_HOODIE";
        private const string Type_Shirt = "_TYPE_SHIRT";
        private const string Type_Skirt = "_TYPE_SKIRT";
        private const string Type_Pants = "_TYPE_PANTS";
        private const string Type_Glovers = "_TYPE_GLOVERS";

        //服の色
        private const string Color_White = "_COLOR_WHITE";
        private const string Color_Red = "_COLOR_RED";
        private const string Color_Blue = "_COLOR_BLUE";
        private const string Color_Purple = "_COLOR_PURPLE";
        private const string Color_Yellow = "_COLOR_YELLOW";
        private const string Color_Orange = "_COLOR_ORANGE";
        private const string Color_Green = "_COLOR_GREEN";
        private const string Color_Black = "_COLOR_BLACK";



        private Transform ViewBox　= null;

        private Queue<Image> StandByImage = new ();
        private List<Image> UsingImage = new ();


        private void Start()
        {
            ViewBox = GetComponent<ScrollRect>().content;
            for (int i = 0; i < ViewBox.childCount; i++)
            {
                var child = ViewBox.GetChild(i);
                StandByImage.Enqueue(child.GetComponent<Image>());
                child.gameObject.SetActive(false);
            }

            GameUiManager.Instance_.OrderManager.AddOrderEvent += AddOrderImage;
            GameUiManager.Instance_.OrderManager.RemoveOrderEvent += RemoveOrderImage;
        }

        private void OnDestroy()
        {
            if(GameUiManager.Instance_ != null)
            {
                GameUiManager.Instance_.OrderManager.AddOrderEvent -= AddOrderImage;
                GameUiManager.Instance_.OrderManager.RemoveOrderEvent -= RemoveOrderImage;
            }
        }

        /// <summary>
        /// オーダー画像の渡す・表示
        /// </summary>
        /// <param name="orderNumber">表示したいマテリアル</param>
        public void AddOrderImage(GameColor.Clothes.ClothData clothes)
        {
            var useImage = StandByImage.Dequeue();

            DisableKeyword(useImage.material);
            EnableKeyword(useImage.material, clothes);

            useImage.transform.SetAsLastSibling();

            useImage.gameObject.SetActive(true);

            UsingImage.Add(useImage);
        }

        /// <summary>
        /// オーダー画像の外す(届けようが、時間が来ようがここを使用)
        /// </summary>
        /// <param name="orderNumber">オーダー番号(0～)</param>
        public void RemoveOrderImage(int orderNumber)
        {
            if (orderNumber < 0 || orderNumber >= ViewBox.childCount)
                Debug.LogError($"{gameObject.name} で配列外の申請を受けた", this);

            //表示されていなければ飛ばす
            if (!UsingImage[orderNumber].gameObject.activeSelf)
            {
                return;
            }

            UsingImage[orderNumber].gameObject.SetActive(false);

            StandByImage.Enqueue(UsingImage[orderNumber]);
            UsingImage.Remove(UsingImage[orderNumber]);

        }

        //マテリアルの　服の種類・色のリセット
        private void DisableKeyword(Material material)
        {
            //属例のリセット
            material.DisableKeyword(Type_None);
            material.DisableKeyword(Type_Hoodie);
            material.DisableKeyword(Type_Shirt);
            material.DisableKeyword(Type_Skirt);
            material.DisableKeyword(Type_Pants);
            material.DisableKeyword(Type_Glovers);
            //色の設定
            material.DisableKeyword(Color_White);
            material.DisableKeyword(Color_Red);
            material.DisableKeyword(Color_Blue);
            material.DisableKeyword(Color_Purple);
            material.DisableKeyword(Color_Yellow);
            material.DisableKeyword(Color_Orange);
            material.DisableKeyword(Color_Green);
            material.DisableKeyword(Color_Black);
        }

        //マテリアルの　服の種類・色のセット
        private void EnableKeyword(Material material, GameColor.Clothes.ClothData clothes)
        {
            //種類の設定
            switch(clothes.CurrentClothingType) {
                case ClothingType.Hoodie: material.EnableKeyword(Type_Hoodie); break;
                case ClothingType.Shirt: material.EnableKeyword(Type_Shirt); break;
                case ClothingType.Skirt: material.EnableKeyword(Type_Skirt); break;
                case ClothingType.Pants: material.EnableKeyword(Type_Pants); break;
                case ClothingType.Gloves: material.EnableKeyword(Type_Glovers); break;
                default: Debug.LogError("服の種類の定義が増えている");break;
            }
            //色の設定
            switch (clothes.PaintedColor) {
                case ColorState.None: material.EnableKeyword(Color_White); break;
                case ColorState.Red: material.EnableKeyword(Color_Red); break;
                case ColorState.Blue: material.EnableKeyword(Color_Blue); break;
                case ColorState.Purple: material.EnableKeyword(Color_Purple); break;
                case ColorState.Yellow: material.EnableKeyword(Color_Yellow); break;
                case ColorState.Orange: material.EnableKeyword(Color_Orange); break;
                case ColorState.Green: material.EnableKeyword(Color_Green); break;
                case ColorState.Black: material.EnableKeyword(Color_Black); break;
                default: Debug.LogError("色の定義が増えている"); break;
            }
        }
    }
}
