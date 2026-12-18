using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Game.GameColor.Clothes;
using Assets.Scripts.Game.GameColor;

namespace Assets.Scripts.Game.GameUI.Equipped
{
    /// <summary>
    /// 所持している衣類の表示　右側
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class EquippedRightUI : MonoBehaviour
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


        [SerializeField] private RectTransform Trans;
        [SerializeField] private Image Image;

        [SerializeField] List<Transform> PlayerPos = new(2);

        [SerializeField] Camera Camera;

        //隠れる場所
        [SerializeField] Vector3 HidPosi = Vector3.zero;

        bool ClothesHold = false;

        bool NowOverlapping = false;

        private void OnValidate()
        {
            Trans = GetComponent<RectTransform>();
            Image = GetComponent<Image>();
            Camera = Camera.main;

            HidPosi = Trans.anchoredPosition;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if(PlayerPos.Count <= 0)
            {
                Debug.LogError("Playerを入れてください");
            } 

            EquippedUIManager.Instance.RightEquipped.ChangeEvent += ChangeClothes;
        }

        private void Update()
        {
            //Playerが割り当てられていない場合、飛ばす
            if (PlayerPos.Count <= 0) return;

            bool overlapping = false;

            foreach(Transform player in PlayerPos)
            {
                Vector3 screenPos = Camera.WorldToScreenPoint(player.position);

                overlapping |= RectTransformUtility.RectangleContainsScreenPoint(Trans, screenPos, Camera);

            }

            //Playerの位置が被ったらAlphaを低くする
            if(overlapping != NowOverlapping)
            {
                if (overlapping)    //隠れている
                {
                    var color = Image.color;
                    color.a = 0.3f;
                    Image.color = color;
                }
                else                //出てきた
                {
                    var color = Image.color;
                    color.a = 1.0f;
                    Image.color = color;
                }

                    NowOverlapping = overlapping;
            }
        }

        public void ChangeClothes(GameColor.Clothes.ClothData clothes = null)
        {
            if (clothes == null)         //次持つ服がない
            {
                NotOwning().Forget();
            }
            else if (!ClothesHold)      //現在未所持
            {
                ToHold(clothes).Forget();
            }
            else                        //下げて、上げて
            {
                Change(clothes).Forget();   //持ってるし、持ち変える
            }
        }

        /// <summary>
        /// イメージを下げるだけ
        /// </summary>
        async UniTask NotOwning()
        {
            float timer = 0;

            while (timer < 0.5f)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);

                timer += Time.deltaTime;

                float t = Mathf.Clamp01(timer / 0.5f);

                Trans.anchoredPosition = Vector3.Lerp(Vector3.zero, HidPosi, t);
            }

            Trans.anchoredPosition = HidPosi;
            ClothesHold = false;
        }
        /// <summary>
        /// イメージを上げるだけ
        /// </summary>
        /// <param name="clothes">持たせるイメージ</param>
        async UniTask ToHold(GameColor.Clothes.ClothData clothes)
        {
            float timer = 0;

            DisableKeyword(Image.material);
            EnableKeyword(Image.material, clothes);

            while (timer < 0.5f)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);

                timer += Time.deltaTime;

                float t = Mathf.Clamp01(timer / 0.5f);

                Trans.anchoredPosition = Vector3.Lerp(HidPosi, Vector3.zero, t);
            }

            Trans.anchoredPosition = Vector3.zero;
            ClothesHold = true;
        }
        /// <summary>
        /// イメージを下げて上げる
        /// </summary>
        /// <param name="clothes">持たせるイメージ</param>
        async UniTask Change(GameColor.Clothes.ClothData clothes)
        {
            await NotOwning();

            await UniTask.Yield();

            ToHold(clothes).Forget();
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
            switch (clothes.CurrentClothingType)
            {
                case ClothingType.Hoodie: material.EnableKeyword(Type_Hoodie); break;
                case ClothingType.Shirt: material.EnableKeyword(Type_Shirt); break;
                case ClothingType.Skirt: material.EnableKeyword(Type_Skirt); break;
                case ClothingType.Pants: material.EnableKeyword(Type_Pants); break;
                case ClothingType.Gloves: material.EnableKeyword(Type_Glovers); break;
                default: Debug.LogError("服の種類の定義が増えている"); break;
            }
            //色の設定
            switch (clothes.PaintedColor)
            {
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
