using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject
{
    /// <summary>
    /// 洗濯機やシャワー、ミシン等の基底クラス
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class OtherObject : MonoBehaviour
    {
        public bool IsMustFront { get; protected set; } = false;
        public virtual void ObjectAction(OwnedClothing myclothe)
        {
            Debug.Log("何に触れた?");
        }

    }
}


