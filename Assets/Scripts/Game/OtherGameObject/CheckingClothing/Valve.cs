using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Valve : OtherObject
    {
        [SerializeField] private List<Shower> showers;

        public override void ObjectAction(OwnedClothing myclothe)
        {
            for (int i = 0;  i < showers.Count; i++)
            {
                showers[i].Func();
            }
        }

    }
}

