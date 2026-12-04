using Assets.Scripts.StaticObject;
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


        [Header("テスト用")]
        [SerializeField] bool isPlaying;
        [SerializeField]Button TestTrue;
        [SerializeField]Button TestFalse;

        private void OnEnable()
        {
            TestTrue.onClick.AddListener(PoseTrue);
            TestFalse.onClick.AddListener(PoseFalse);
        }
        private void OnDisable()
        {
            TestTrue.onClick.RemoveAllListeners();
            TestFalse.onClick.RemoveAllListeners();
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




