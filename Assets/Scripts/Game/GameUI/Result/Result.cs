using Assets.Scripts.Utility;
using Assets.Scripts.Utility.StaticObjects;
using UnityEngine;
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
        [SerializeField,Tooltip("タイトルシーンへの遷移用ボタン")] Button TitleButton;//タイトルシーンへの遷移用
        [SerializeField, Tooltip("ステージ選択シーンへの遷移用ボタン")] Button RestartSelect;//ステージ選択シーンへの遷移

        [Header("シーン名")]
        [SerializeField,Tooltip("タイトルシーンの名前")] string TitleSceneName;
        [SerializeField,Tooltip("ステージ選択シーンの名前")] string StageSceneName;

        
        [Header("スコア区分")]
        [SerializeField, Tooltip("星1の区分")] int BadRating;
        [SerializeField, Tooltip("星2の区分")] int TureRating;
        [SerializeField, Tooltip("星3の区分")] int HappyRating;

        enum ResultFlag
        {
            Bad = 0,
            Normal,

            Good,
            Best
        }

        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            for (int i = 0; i < RatingImage.Length; i++)
            {
                RatingImage[i].sprite = InActiveStar;
                RatingImage[i].rectTransform.localScale = new Vector3(1f, 1f, 1f);
            }
        }


        private void OnEnable()
        {
            TitleButton.onClick.AddListener(() => SceneTransition.Instance_.Load(TitleSceneName));
            RestartSelect.onClick.AddListener(() => Restert());

        }

        private void OnDisable()
        {
            TitleButton.onClick.RemoveAllListeners();
            RestartSelect.onClick.RemoveAllListeners();
        }

        /// <summary>
        /// 表示する星の数を計算
        /// </summary>
        /// <returns>星の数を返す</returns>
        ResultFlag CalculateStars(int score)
        {
            
            if (score >= HappyRating)
            {
                return ResultFlag.Best;
            }

            if (score >= TureRating)
            {
                return ResultFlag.Good;
            }

            if (score >= BadRating)
            {
                return ResultFlag.Normal;
            }

            return ResultFlag.Bad;
        }

        
        //GameUiManager_.ScoreManager.GetScorePoint
        /// <summary>
        /// スコアと評価の表示
        /// </summary>
        public void ShowResult()
        {

            var score = GameUiManager.Instance_.ScoreManager.GetScorePoint;

            //実際のスコア
            ScoreText.text = score.ToString();

            ResultFlag flag = CalculateStars(score);

            //キャラクターの表示
            switch (flag)
            {
                case ResultFlag.Best:
                    RatingCharactor.sprite = CharactorSprite[2];
                    break;
                case ResultFlag.Good:
                    RatingCharactor.sprite = CharactorSprite[1];
                    break;
                default:
                    RatingCharactor.sprite = CharactorSprite[0];
                    break;
            }

            int count = (int)flag;

            //評価の星の表示
            for (int i = 0; i < RatingImage.Length; i++)
            {
                if(count >= 1)
                {
                    RatingImage[i].sprite = ActiveStar;
                    RatingImage[i].rectTransform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                    count--;
                }
                else
                {
                    RatingImage[i].sprite = InActiveStar;
                    RatingImage[i].rectTransform.localScale = new Vector3(1f, 1f, 1f);
                }
            }
        }
        
        /// <summary>
        /// ステージを再挑戦
        /// </summary>
        void Restert()
        {
            SceneTransition.Instance_.SimpleFade();
        }
    }
}
