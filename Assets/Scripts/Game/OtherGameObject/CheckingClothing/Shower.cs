using Assets.Scripts.StaticObject;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    public class Shower : CheckClothingObject
    {
        private ShowerStatus _showerStatus;
        public ShowerStatus ShowerStatus => _showerStatus;
        private void Awake()
        {
            _showerStatus = GetComponent<ShowerStatus>();
        }
    }
}