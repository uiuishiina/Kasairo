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

        public PrimaryColorState CurrentColor => ShowerStatus.CurrentColor;

        ParticleSystem _particleSystem;

        void Start()
        {
            ShowerStatus = GetComponent<ShowerStatus>();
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
            int time = Mathf.RoundToInt(DebuffTime) * 2;

            if (other.gameObject.TryGetComponent<PlayerMoveInput>(out var player))
            {
                player.ExitWaterDebuff(time);
            }

            DebuffTime = 0;
        }
    }
}