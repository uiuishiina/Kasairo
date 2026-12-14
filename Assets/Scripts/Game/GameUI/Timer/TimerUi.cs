using UnityEngine;
using UnityEngine.UI;


namespace Assets.Scripts.Game.GameUI.Timer
{
    /// <summary>
    /// タイマーの表示クラス
    /// </summary>
    public class TimerUi : MonoBehaviour
    {
        [SerializeField]private Text TimeText = null;

        //  Buildで呼ばれていないためコメントアウト
        private void OnValidate()
        {
            TimeText = GetComponent<Text>();
        }

        private void Start()
        {
            GameUiManager.Instance_.TimerManager.TimerChangeEvent += UpdateText;
        }

        private void OnDestroy()
        {
            if(GameUiManager.Instance_  != null)
            {
                GameUiManager.Instance_.TimerManager.TimerChangeEvent -= UpdateText;
            }
        }
        /// <summary>
        /// タイマーのUI更新(イベント登録)
        /// </summary>
        /// <param name="timer"></param>
        private void UpdateText(int timer)
        {
            TimeText.text = (timer).ToString();
        }
    }
}


