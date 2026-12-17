using R3;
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