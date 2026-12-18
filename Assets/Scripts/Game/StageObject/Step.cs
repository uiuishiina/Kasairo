using UnityEngine;

namespace Assets.Scripts.Game.StageObject
{
    /// <summary>
    /// 段差のクラス
    /// </summary>
    public class Step : IStageObject
    {
        const float YOffSet = 1.0f;
        /// <summary>
        /// 対象物のcollierの頂点を取得する関数
        /// </summary>
        /// <returns>対象物のcollierの頂点</returns>
        public Vector3 GetVaultTarget()
        {
            Collider mycol = GetComponent<Collider>();

            float topY = mycol.bounds.max.y;

            return new Vector3(transform.position.x, topY + YOffSet, transform.position.z);
        }
    }
}

