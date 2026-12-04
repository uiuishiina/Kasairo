using Assets.Scripts.StaticObject;
using Assets.Utility.Time;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing
{
    /// <summary>
    /// シャワーのクラス
    /// </summary>
    public class Shower : CheckClothingObject
    {
        [SerializeField] float DebuffTime = 0;//playerの移動速度が下がる時間

        public float Debuff => DebuffTime;

        ShowerStatus ShowerStatus;

        ParticleSystem _particleSystem;

        void Start()
        {
            _particleSystem = GetComponentInChildren<ParticleSystem>();

            var renderer = _particleSystem.GetComponent<ParticleSystemRenderer>();

            Material material = renderer.material;
            material.color = StaticColorManager.Instance_.ColorSettings[(ColorState)ShowerStatus.CurrentColor];
        }
        void OnTriggerStay(Collider other)
        {
            if (DebuffTime >= 5)
            {
                DebuffTime = 5;
            }
            else
            {
                DebuffTime += GameTime.FixedDeltaTime;
            }
        }

        void OnTriggerExit(Collider other)
        {
            DebuffTime = 0;
        }
    }
}