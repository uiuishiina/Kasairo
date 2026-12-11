using Assets.Scripts.StaticObject;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Shower : CheckClothingObject
    {
        private ShowerStatus ShowerStatus;
        public ShowerStatus SetShowerStatus => ShowerStatus;
        private ShowerAction ShowerAction;
        public ShowerAction SetShowerAction => ShowerAction;
        private ShowerParticle ShowerParticle;
        public ShowerParticle SetShowerParticle => ShowerParticle;
        private void Awake()
        {
            ShowerStatus = GetComponent<ShowerStatus>();
            ShowerAction = GetComponent<ShowerAction>();
            ShowerParticle = GetComponent<ShowerParticle>();
        }

        public void ChangeParticleColor()
        {
            ShowerAction.ChangeParticleColor(ShowerStatus.GetShowerColor);
        }
    }
}