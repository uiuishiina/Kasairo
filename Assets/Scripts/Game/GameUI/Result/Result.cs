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
        /// リザルトのインスタンス
        /// </summary>
        public static Result Instance { get; private set; }

        [Header("スコア")]
        [SerializeField]Text ScoreText;

        [Header("評価")]
        [SerializeField,Tooltip("星のイラスト表示用")]Image[] RatingImage;//評価に応じた星
        [SerializeField, Tooltip("星のイラストデータ")] Sprite ActiveStar;
        [SerializeField, Tooltip("星のイラストのアウトラインデータ")] Sprite InActiveStar;

        [Header("キャラクター")]
        [SerializeField, Tooltip("キャラクターデータ")]Sprite[] CharactorSprite;
        [SerializeField, Tooltip("キャラクター表示用")]Image RatingCharactor;

        [Header("ボタン")]
        [SerializeField,Tooltip("タイトルシーンへの遷移用ボタン")]Button TitleButton;//タイトルシーンへの遷移用
        [SerializeField, Tooltip("ステージ選択シーンへの遷移用ボタン")] Button StageSelect;//ステージ選択シーンへの遷移

        [Header("シーン名")]
        [SerializeField,Tooltip("タイトルシーンの名前")] string TitleSceneName;
        [SerializeField,Tooltip("ステージ選択シーンの名前")] string StageSceneName;

        
        [Header("スコア区分")]
        [SerializeField, Tooltip("星1の区分")] int BadRating;
        [SerializeField, Tooltip("星2の区分")] int TureRating;
        [SerializeField, Tooltip("星3の区分")] int HappyRating;

        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            gameObject.SetActive(false);
        }


        private void OnEnable()
        {
            TitleButton.onClick.AddListener(() => StaticSceneManager.Instance_.LoadScene(TitleSceneName));
            StageSelect.onClick.AddListener(() => StaticSceneManager.Instance_.LoadScene(StageSceneName));

            
            ShowResult();//リザルトの表示

        }

        private void Start()
        {
            for (int i = 0; i < RatingImage.Length; i++)
            {
                RatingImage[i].sprite = InActiveStar;
                RatingImage[i].rectTransform.localScale = new Vector3(1f, 1f, 1f);
            }
        }

        private void OnDisable()
        {
            TitleButton.onClick.RemoveAllListeners();
            StageSelect.onClick.RemoveAllListeners();

        }

        /// <summary>
        /// 表示する星の数を計算
        /// </summary>
        /// <returns>星の数を返す</returns>
        int CalculateStars()
        {
            int score = GameUiManager.Instance_.ScoreManager.GetScorePoint;

            if (score >= HappyRating)
            {
                return 3;
            }

            if (score >= TureRating)
            {
                return 2;
            }

            if (score >= BadRating)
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
            //実際のスコア
            ScoreText.text = GameUiManager.Instance_.ScoreManager.GetScorePoint.ToString();
         
            int starCount = CalculateStars();

            //キャラクターの表示
            switch (starCount)
            {
                case 3:
                    RatingCharactor.sprite = CharactorSprite[2];
                    break;
                case 2:
                    RatingCharactor.sprite = CharactorSprite[1];
                    break;
                case 1:
                    RatingCharactor.sprite = CharactorSprite[0];
                    break;
                case 0:
                    RatingCharactor.sprite = CharactorSprite[0];
                    break;
            }
            //評価の星の表示
            for (int i = 0; i < RatingImage.Length; i++)
            {
                RatingImage[i].sprite =
                    i < starCount ? ActiveStar : InActiveStar;
                if(RatingImage[i].sprite == ActiveStar)
                {
                    RatingImage[i].rectTransform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                }
                else
                {
                    RatingImage[i].rectTransform.localScale = new Vector3(1f, 1f, 1f);
                }
            }
        }
    }
}
