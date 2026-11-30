using Assets.Scripts.StaticObject;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

namespace Assets.Scripts.Game.GameUI.Result
{
    /// <summary>
    /// リザルトパネルの制御
    /// </summary>
    public class Result : MonoBehaviour
    {
        /// <summary>
        /// ゲームUIマネージャー
        /// </summary>
        private GameUI.GameUiManager GameUiManager_;

        [SerializeField]Text ScoreText;//合計スコア表示用テキスト
        [SerializeField,Header("星のイラスト表示用")]Image[] RatingImage;//評価に応じた星
        [SerializeField, Header("星のイラスト")] Sprite ActiveStar;
        [SerializeField, Header("星のイラストのアウトライン")] Sprite InActiveStar;

        [SerializeField,Header("キャラクターのイメージ")]Sprite[] CharactorSprite;
        [SerializeField,Header("表示用イメージ")]Image CharactorImage;

        [SerializeField,Header("リザルト用キャラクター")]Image RatingCharactor;
        [SerializeField,Header("タイトルシーンへの遷移用ボタン")]Button TitleButton;//タイトルシーンへの遷移用
        [SerializeField, Header("ステージ選択シーンへの遷移用ボタン")] Button StageSelect;//ステージ選択シーンへの遷移

        [SerializeField,Header("タイトルシーンの名前")] string TitleSceneName;
        [SerializeField,Header("ステージ選択シーンの名前")] string StageSceneName;

        

        [Header("スコア区分")]
        [SerializeField, Tooltip("星1の区分")] int BadRating;
        [SerializeField, Tooltip("星2の区分")] int TureRating;
        [SerializeField, Tooltip("星3の区分")] int HappyRating;

        private void OnEnable()
        {
            TitleButton.onClick.AddListener(() => StaticSceneManager.Instance_.LoadScene(TitleSceneName));
            StageSelect.onClick.AddListener(() => StaticSceneManager.Instance_.LoadScene(StageSceneName));

            
            ShowResult();//スコアと評価の表示

        }

        private void OnDisable()
        {
            TitleButton.onClick.RemoveAllListeners();
            StageSelect.onClick.RemoveAllListeners();

        }
        [Range(0, 1000), SerializeField] int testscore;
        /// <summary>
        /// 表示する星の数を計算
        /// </summary>
        /// <returns>星の数を返す</returns>
        int CalculateStars()
        {
            //testscoreはプレイヤーの合計スコアに変更する
            if (testscore >= HappyRating)
            {
                return 3;
            }

            if (testscore >= TureRating)
            {
                return 2;
            }

            if (testscore >= BadRating)
            {
                return 1;
            }

            return 0;
        }

        
        //GameUiManager_.ScoreManager.GetScorePoint
        /// <summary>
        /// スコアと評価の表示
        /// </summary>
        void ShowResult()
        {
            //ScoreText.text = GameUiManager_.ScoreManager.GetScorePoint.ToString();

            ScoreText.text = testscore.ToString();

            int starCount = CalculateStars();

            switch (starCount)
            {
                case 3:
                    CharactorImage.sprite = CharactorSprite[2];
                    break;
                case 2:
                    CharactorImage.sprite = CharactorSprite[1];
                    break;
                case 1:
                    CharactorImage.sprite = CharactorSprite[0];
                    break;
                case 0:
                    CharactorImage.sprite = CharactorSprite[0];
                    break;
            }



            for (int i = 0; i < RatingImage.Length; i++)
            {
                RatingImage[i].sprite =
                    i < starCount ? ActiveStar : InActiveStar;

            }
        }
    }
}
