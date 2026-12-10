using Assets.Scripts.StaticObject;
using UnityEngine;

public class ShowerParticle : MonoBehaviour
{
    private Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower _shower;
    private ParticleSystemRenderer _particleSystemRenderer;
    private ParticleSystem.CollisionModule _collisionModule;

    private const int LayerMaskCheck = 0;
    private void Awake()
    {
        var particlesystem = GetComponentInChildren<ParticleSystem>();
        if(particlesystem==null)
        {
            Debug.LogError("particlesystem is null!!");
        }
        _collisionModule = particlesystem.collision;
        _particleSystemRenderer = GetComponent<ParticleSystemRenderer>();
        _shower = GetComponent<Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower>();
    }

    public void ChangeParticleColor()
    {
        Material material = _particleSystemRenderer.material;
        material.color = StaticColorManager.Instance_.ColorSettings[(ColorState)_shower.ShowerStatus.CurrentColor];
    }
    /// <summary>
    /// パーティクルシステムのCollisionの欄のCollidesWithに特定のLayerMaskがなければ登録する
    /// </summary>
    /// <param name="layernum">LayerMaskの数値</param>
    public void SubscriptionLayerMask(int layernum)
    {
        //ここでmaskにcollidesWithに登録している特定のLayerMaskの数値を&演算で入れる
        int mask = _collisionModule.collidesWith.value & (1 << layernum);

        //すでに登録されていればmaskに特定のLayerMaskの数値が入るのでここで処理が終わる
        if (mask != LayerMaskCheck) return;

        //なければ特定のLayerMaskを_collisionModule.collidesWithに登録する
        _collisionModule.collidesWith += 1 << layernum;
    }
    /// <summary>
    /// パーティクルシステムのCollisionの欄のCollidesWithに特定のLayerMaskがあれば解除する
    /// </summary>
    /// <param name="layernum">LayerMaskの数値</param>
    public void RemoveLayerMask(int layernum)
    {
        //ここでmaskにcollidesWithに登録している特定のLayerMaskの数値を&演算で入れる
        int mask = _collisionModule.collidesWith.value & (1 << layernum);

        //すでに解除されていればmaskに0が入るのでここで処理が終わる
        if (mask == LayerMaskCheck) return;

        //あれば_collisionModule.collidesWithから特定のLayerMaskを解除する
        _collisionModule.collidesWith &= ~(1 << layernum);
    }
}
