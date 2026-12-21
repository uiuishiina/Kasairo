using System;

namespace Assets.Scripts.Game.GameUI.Score
{
    /// <summary>
    /// スコアを管理するクラス
    /// </summary>
    public class ScoreManager
    {
        /// <summary>
        /// The current score.
        /// </summary>
       　private int ScorePoint = 0;

        /// <summary>
        /// 外部から合計スコアを取得する用
        /// </summary>
        public int GetScorePoint => ScorePoint;
        /// <summary>
        /// 表示内容を変える事を伝えるイベント
        /// </summary>
        public event Action<int> ScoreChangeEvent;


        /// <summary>
        /// スコアの初期化
        /// </summary>
        public void Initialization()
        {
            ScorePoint = 0;
            ScoreChangeEvent?.Invoke(ScorePoint);
        }

        /// <summary>
        /// スコアの加算
        /// </summary>
        /// <param name="point">加算する値</param>
        public void AddScorePoint(int point)
        {
            ScorePoint += point;

            if (ScorePoint < 0) ScorePoint = 0;

            ScoreChangeEvent?.Invoke(ScorePoint);
        }
    }
}