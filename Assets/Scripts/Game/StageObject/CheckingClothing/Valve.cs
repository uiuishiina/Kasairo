using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.StageObject;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Game.StageObject.CheckingClothing
{
    public class Valve : IStageObject
    {
        //  バルブによって役割を変えるために
        private enum ValveType
        {
            ColorChange,    
            OnOff,
            Both
        }

        [SerializeField] private ValveType valveType = ValveType.ColorChange;
        [SerializeField] private List<Shower> showers;

        /// <summary>
        /// リストに入っているシャワーすべてにValveTypeに因った関数を呼ぶ
        /// </summary>
        /// <param name="myclothe">使わない</param>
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

