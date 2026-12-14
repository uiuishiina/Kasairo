using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Valve : OtherObject
    {

        private enum ValveType
        {
            ColorChange,    
            OnOff,
            Both
        }

        [SerializeField] private ValveType valveType = ValveType.ColorChange;
        [SerializeField] private List<ShowerAction> showers;


        public override void ObjectAction(OwnedClothing myclothe)
        {
            foreach (ShowerAction shower in showers)
            {
                if (shower == null) continue;
                switch (valveType)
                {
                    case ValveType.ColorChange: shower.NextColor(); break;
                    case ValveType.OnOff: shower.Toggle(); break;
                    case ValveType.Both: shower.NextColor(); shower.Toggle(); break;
                }
            }
        }

    }
}

