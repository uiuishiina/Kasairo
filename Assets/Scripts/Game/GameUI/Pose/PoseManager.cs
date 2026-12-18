using Assets.Scripts.Utility.StaticObjects;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

namespace Assets.Scripts.Game.GameUI.Pose
{
    /// <summary>
    /// ポーズ画面の制御
    /// </summary>
    public class PoseManager : MonoBehaviour
    {
        [SerializeField, Header("ポーズ画面")] GameObject Pose;
        [SerializeField, Header("説明画面")] GameObject Exposition;

        [Header("ボタン")]
        [SerializeField, Tooltip("ポーズ画面を表示するボタン")]Button PoseTrueButton;
        [SerializeField, Tooltip("ポーズ画面を非表示にするボタン")]Button PoseFalseButton;
        [SerializeField, Tooltip("タイトルボタン")] Button TitleButton;
        [SerializeField, Tooltip("説明画面を表示するボタン")]Button ExpositionTrueButton;
        [SerializeField, Tooltip("説明画面を非表示にするボタン")]Button ExpositionFalseButton;

        [Header("シーン名")]
        [SerializeField] string TitleSceneName;
        [Header("テスト用")]
        [SerializeField] bool isPlaying;

        private void OnEnable()
        {
            PoseTrueButton.onClick.AddListener(PoseTrue);
            PoseFalseButton.onClick.AddListener(PoseFalse);
            TitleButton.onClick.AddListener(() => StaticSceneManager.Instance_.LoadScene(TitleSceneName));
            ExpositionTrueButton.onClick.AddListener(() => Exposition.SetActive(true));
            ExpositionFalseButton.onClick.AddListener(() => Exposition.SetActive(false));
        }
        private void OnDisable()
        {
            PoseTrueButton.onClick.RemoveAllListeners();
            PoseFalseButton.onClick.RemoveAllListeners();
            TitleButton.onClick.RemoveAllListeners();
            ExpositionTrueButton.onClick.RemoveAllListeners();
            ExpositionFalseButton.onClick.RemoveAllListeners();
        }

        void Start()
        {
            Pose.SetActive(false);
            Exposition.SetActive(false);
        }
        /// <summary>
        /// ポーズ画面の表示。タイムスケール、インプットアクションの切り替え
        /// </summary>
        void PoseTrue()
        {
            //リザルトやチュートリアル中に触れないようにするため
            if (isPlaying)
            {
                Pose.SetActive(true);
            }
            //ポーズ画面が表示されている場合、タイムスケールを0にして、インプットアクションをUIに切り替える
            if (Pose.activeSelf)
            {
                StaticTimeManager.Instance_.SetGameTimeScale(0);
                StaticInputManager.Instance_.ChangeActionMap(MapName.UI);
            }
        }
        /// <summary>
        /// ポーズ画面の非表示。タイムスケール、インプットアクションの切り替え
        /// </summary>
        void PoseFalse()
        {
            //リザルトやチュートリアル中に触れないようにするため
            if (isPlaying)
            {
                Pose.SetActive(false);
            }
            //ポーズ画面が非表示の場合、タイムスケールを1にして、インプットアクションをPlayerに切り替える
            if (!Pose.activeSelf)
            {
                StaticTimeManager.Instance_.SetGameTimeScale(1);

                StaticInputManager.Instance_.ChangeActionMap(MapName.Player);
            }
        }
    }

}




