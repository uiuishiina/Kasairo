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
        [SerializeField] private List<Shower> showers;


        public override void ObjectAction(OwnedClothing myclothe)
        {
            foreach (Shower shower in showers)
            {
                if (shower == null) continue;
                switch (valveType)
                {
                    case ValveType.ColorChange: shower.ChangeColor(); break;
                    case ValveType.OnOff: shower.ToggleShower(); break;
                    case ValveType.Both: shower.ChangeColor(); shower.ToggleShower(); break;
                }
            }
        }

    }
}

