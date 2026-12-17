using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    [RequireComponent(typeof(ShowerParticle),typeof(ShowerStatus))]
    public class Shower : MonoBehaviour
    {
        private ShowerStatus ShowerStatus;
        private ShowerParticle ShowerParticle;        
        private void Awake()
        {
            ShowerStatus = GetComponent<ShowerStatus>();
            ShowerParticle = GetComponent<ShowerParticle>();
        }

        private void Start()
        {
            ShowerParticle.ChangeParticleColor(ShowerStatus.CurrentColor);
        }

        /// <summary>
        /// シャワーの色を外から変える用の関数
        /// </summary>
        public void ChangeColor()
        {
            if (ShowerStatus.CurrentColor == ShowerStatus.GetCycleColorList[0])
            {
                ShowerStatus.SetShowerColor(ShowerStatus.GetCycleColorList[1]);
                ShowerParticle.ChangeParticleColor(ShowerStatus.GetCycleColorList[1]);
            }
            else if (ShowerStatus.CurrentColor == ShowerStatus.GetCycleColorList[1])
            {
                ShowerStatus.SetShowerColor(ShowerStatus.GetCycleColorList[2]);
                ShowerParticle.ChangeParticleColor(ShowerStatus.GetCycleColorList[2]);
            }
            else if (ShowerStatus.CurrentColor == ShowerStatus.GetCycleColorList[2])
            {
                ShowerStatus.SetShowerColor(ShowerStatus.GetCycleColorList[0]);
                ShowerParticle.ChangeParticleColor(ShowerStatus.GetCycleColorList[0]);
            }
        }

        /// <summary>
        /// シャワーのオンオフを外から切り替える用の関数
        /// </summary>
        public void ToggleShower()
        {
            ShowerStatus.ToggleShower();
            if (ShowerStatus.GetIsShower)
            {
                ShowerParticle.StartParticle();
            }
            else
            {
                ShowerParticle.StopParticle();
            }
        }
    }
}