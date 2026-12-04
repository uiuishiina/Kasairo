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
            OnValidate();
            GameUiManager.Instance_.TimerManager.TimerChangeEvent += UpdateText;
        }

        private void OnDisable()
        {
            GameUiManager.Instance_.TimerManager.TimerChangeEvent -= UpdateText;
        }
        /// <summary>
        /// タイマーのUI更新(イベント登録)
        /// </summary>
        /// <param name="timer"></param>
        private void UpdateText(float timer)
        {
            TimeText.text = ((int)timer).ToString();
        }
    }
}


