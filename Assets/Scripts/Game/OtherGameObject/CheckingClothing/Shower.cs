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
        ShowerStatus ShowerStatus;

        ParticleSystem _particleSystem;

        void Start()
        {
            _particleSystem = GetComponentInChildren<ParticleSystem>();

            var renderer = _particleSystem.GetComponent<ParticleSystemRenderer>();

            Material material = renderer.material;
            material.color = StaticColorManager.Instance_.ColorSettings[(ColorState)ShowerStatus.CurrentColor];
        }
    }
}