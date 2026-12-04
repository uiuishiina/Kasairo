using Assets.Scripts.StaticObject;
using UnityEngine;

public class ShowerParticle : MonoBehaviour
{
    private Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower _shower;
    private ParticleSystemRenderer _particleSystemRenderer;

    private void Awake()
    {
        _particleSystemRenderer = GetComponent<ParticleSystemRenderer>();
        _shower = GetComponent<Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower>();
    }

    public void ChangeParticleColor()
    {
        Material material = _particleSystemRenderer.material;
        material.color = StaticColorManager.Instance_.ColorSettings[(ColorState)_shower.ShowerStatus.CurrentColor];
    }
}
