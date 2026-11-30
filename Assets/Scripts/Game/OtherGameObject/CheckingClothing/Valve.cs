using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Valve : OtherObject
    {
        [SerializeField] private UnityEvent func = null;
        public override void ObjectAction(OwnedClothing myclothe)
        {
            func.Invoke();
        }

    }
}

