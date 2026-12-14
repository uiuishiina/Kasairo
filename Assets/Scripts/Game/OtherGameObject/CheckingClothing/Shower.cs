using Assets.Scripts.StaticObject;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Shower : CheckClothingObject
    {
        private ShowerStatus ShowerStatus;
        public ShowerStatus SetShowerStatus => ShowerStatus;

        private ShowerParticle ShowerParticle;
        public ShowerParticle SetShowerParticle => ShowerParticle;
        private void Awake()
        {
            ShowerStatus = GetComponent<ShowerStatus>();
            ShowerParticle = GetComponent<ShowerParticle>();
        }

        public void ChangeColor(PrimaryColorState color)
        {
            ShowerStatus.SetShowerColor(color);
            ShowerParticle.ChangeParticleColor(color);
        }

        public void SetIsShower(bool shower)
        {
            SetShowerStatus.SetIsShower(shower);
            if (shower)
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