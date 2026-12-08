using Assets.Scripts.StaticObject;
using UnityEngine;

public class ShowerParticle : MonoBehaviour
{
    private Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower _shower;
    private ParticleSystemRenderer _particleSystemRenderer;
    private ParticleSystem.MainModule _mainModule;

    private const float DefaultStartLifeTime = 0.8f;
    private void Awake()
    {
        var particlesystem = GetComponentInChildren<ParticleSystem>();
        if(particlesystem==null)
        {
            Debug.LogError("particlesystem is null!!");
        }
        _mainModule = particlesystem.main;
        _particleSystemRenderer = GetComponent<ParticleSystemRenderer>();
        _shower = GetComponent<Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower>();
    }

    public void ChangeParticleColor()
    {
        Material material = _particleSystemRenderer.material;
        material.color = StaticColorManager.Instance_.ColorSettings[(ColorState)_shower.ShowerStatus.CurrentColor];
    }

    public void ChangeParticleStartLifeTime(float startlifetime)
    {
        _mainModule.startLifetime = startlifetime;
    }

    public void ResetParticleStartLifeTime()
    {
        _mainModule.startLifetime = DefaultStartLifeTime;
    }
}
