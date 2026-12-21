using UnityEngine;


namespace Assets.Scripts.Game.GameColor.Shower
{
    public class ShowerStatus : MonoBehaviour, IReset
    {
        //  シャワーの色
        [SerializeField] private PrimaryColorState ShowerColor = PrimaryColorState.Red;

        //  シャワーのオン、オフ
        [SerializeField] private bool IsShower = true;

        //  循環するシャワーの色のリスト（順番を決める用）
        [SerializeField] private PrimaryColorState[] CycleColorList = { PrimaryColorState.Red, PrimaryColorState.Blue, PrimaryColorState.Yellow };

        /// <summary>
        /// シャワーの色の読み取り専用プロパティ
        /// </summary>
        public PrimaryColorState CurrentColor => ShowerColor;

        /// <summary>
        /// シャワーのオンオフの読み取り専用プロパティ
        /// </summary>
        public bool GetIsShower => IsShower;

        /// <summary>
        /// シャワーの色の順番の読み取り専用プロパティ
        /// </summary>
        public PrimaryColorState[] GetCycleColorList => CycleColorList;

        //初期設定保持用
        private PrimaryColorState ResetColor;
        private bool ResetShower;

        private void Awake()
        {
            ResetColor = ShowerColor;
            ResetShower = IsShower;
        }

        void Start()
        {
            IReset();
        }

        /// <summary>
        /// シャワーのリセット用
        /// </summary>
        public void IReset()
        {
            ShowerColor = ResetColor;
            IsShower = ResetShower;
        }

        /// <summary>
        /// シャワーの色をShowerクラスから変える用の関数
        /// </summary>
        /// <param name="color"></param>
        public void SetShowerColor(PrimaryColorState color)
        {
            ShowerColor = color;
        }

        /// <summary>
        /// シャワーのオンオフをShowerクラスから切り替える関数
        /// </summary>
        public void ToggleShower()
        {
            IsShower = !IsShower;
        }
    }
}