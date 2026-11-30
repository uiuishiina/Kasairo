using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Valve : OtherObject
    {
        [SerializeField] private UnityEvent func = null;

        private void Start()
        {
            ObjectAction(null);
        }
        public override void ObjectAction(OwnedClothing myclothe)
        {
            func.Invoke();
        }

    }
}

