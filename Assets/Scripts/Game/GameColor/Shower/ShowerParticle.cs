using Assets.Scripts.Utility.StaticObjects;
using UnityEngine;


namespace Assets.Scripts.Game.GameColor.Shower
{

    public class ShowerParticle : MonoBehaviour
    {
        private ParticleSystem ParticleSystem;
        private ParticleSystemRenderer ParticleSystemRenderer;
        private ParticleSystem.CollisionModule CollisionModule;
        private Material trailMaterial;

        private const int LayerMaskCheck = 0;
        private void Awake()
        {
            ParticleSystem = GetComponentInChildren<ParticleSystem>();
            if (ParticleSystem == null)
            {
                Debug.LogError("particlesystem is null!!");
                return;
            }
            CollisionModule = ParticleSystem.collision;

            ParticleSystemRenderer = GetComponentInChildren<ParticleSystemRenderer>();
            if (ParticleSystemRenderer == null)
            {
                Debug.LogError("ParticleSystemRenderer is null!!");
                return;
            }

            if (ParticleSystemRenderer.trailMaterial == null)
            {
                Debug.LogError("ParticleSystemRenderer.trailMaterial is null!!");
                return;
            }
            //  マテリアルのインスタンスをコピーして、このシャワー専用にする
            trailMaterial = new Material(ParticleSystemRenderer.trailMaterial);
            ParticleSystemRenderer.trailMaterial = trailMaterial;
        }

        private void OnDestroy()
        {
            //  インスタンスのコピーを破棄
            Destroy(trailMaterial);
        }

        /// <summary>
        /// 色をParticleに反映する
        /// </summary>
        /// <param name="color">反映する色</param>
        public void ChangeParticleColor(PrimaryColorState color)
        {
            if (trailMaterial == null) return;
            trailMaterial.color = StaticColorManager.Instance_.ColorSettings[(ColorState)color];
        }

        /// <summary>
        /// Particleの再生停止
        /// </summary>
        public void SwitchParticle(bool isShower)
        {
            if (isShower)
            {
                ParticleSystem.Play();
            }
            else
            {
                ParticleSystem.Stop();
            }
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
}