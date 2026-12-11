using Assets.Utility.Time;
using System;

namespace Assets.Scripts.Game.GameUI.Timer
{
    /// <summary>
    /// ゲームタイマーを管理
    /// </summary>
    public class TimerManager
    {
        private int Timer = 60;
        
        public event Action<int> TimerChangeEvent;
        /// <summary>
        /// タイマーの初期化
        /// </summary>
        /// <param name="timer">制限時間</param>
        public void Initialization(int timer)
        {
            Timer = timer;
            TimerChangeEvent?.Invoke(Timer);
        }
        /// <summary>
        /// タイマーの更新処理(GameManagerのFixedUpdateで呼びだす)
        /// </summary>
        public void UpdateTimer()
        {
            if (Timer > 0)
            {
                Timer--;
            }
            TimerChangeEvent?.Invoke(Timer);
        }

    }
}
