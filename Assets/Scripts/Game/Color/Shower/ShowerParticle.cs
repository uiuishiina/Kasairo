using Assets.Scripts.StaticObject;
using UnityEngine;

public class ShowerParticle : MonoBehaviour
{
    private Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower Shower;
    private ParticleSystem ParticleSystem;
    private ParticleSystemRenderer ParticleSystemRenderer;
    private ParticleSystem.CollisionModule CollisionModule;

    private const int LayerMaskCheck = 0;
    private void Awake()
    {
        ParticleSystem = GetComponentInChildren<ParticleSystem>();
        if(ParticleSystem == null)
        {
            Debug.LogError("particlesystem is null!!");
        }
        CollisionModule = ParticleSystem.collision;
        ParticleSystemRenderer = GetComponent<ParticleSystemRenderer>();
        Shower = GetComponent<Assets.Scripts.Game.OtherGameObject.CheckingClothing.Shower>();
    }

    /// <summary>
    /// 色をParticleに反映する
    /// </summary>
    /// <param name="color">反映する色</param>
    public void ChangeParticleColor(PrimaryColorState color)
    {
        Material material = ParticleSystemRenderer.material;
        material.color = StaticColorManager.Instance_.ColorSettings[(ColorState) color];
    }

    /// <summary>
    /// Particleを止める
    /// </summary>
    public void StopParticle()
    {
        ParticleSystem.Stop();
    }

    /// <summary>
    /// Paticleを再生
    /// </summary>
    public void StartParticle()
    {
        ParticleSystem.Play();
    }
    /// <summary>
    /// パーティクルシステムのCollisionの欄のCollidesWithに特定のLayerMaskがなければ登録する
    /// </summary>
    /// <param name="layernum">LayerMaskの数値</param>
    public void SubscriptionLayerMask(int layernum)
    {
        //ここでmaskにcollidesWithに登録している特定のLayerMaskの数値を&演算で入れる
        int mask = CollisionModule.collidesWith.value & (1 << layernum);

        //すでに登録されていればmaskに特定のLayerMaskの数値が入るのでここで処理が終わる
        if (mask != LayerMaskCheck) return;

        //なければ特定のLayerMaskを_collisionModule.collidesWithに登録する
        CollisionModule.collidesWith += 1 << layernum;
    }
    /// <summary>
    /// パーティクルシステムのCollisionの欄のCollidesWithに特定のLayerMaskがあれば解除する
    /// </summary>
    /// <param name="layernum">LayerMaskの数値</param>
    public void RemoveLayerMask(int layernum)
    {
        //ここでmaskにcollidesWithに登録している特定のLayerMaskの数値を&演算で入れる
        int mask = CollisionModule.collidesWith.value & (1 << layernum);

        //すでに解除されていればmaskに0が入るのでここで処理が終わる
        if (mask == LayerMaskCheck) return;

        //あれば_collisionModule.collidesWithから特定のLayerMaskを解除する
        CollisionModule.collidesWith &= ~(1 << layernum);
    }
}
