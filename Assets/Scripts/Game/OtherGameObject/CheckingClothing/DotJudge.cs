using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject
{
    /// <summary>
    /// 内積を取るために使うinterface
    /// </summary>
    public static class DotJudge
    {
        //前方にいるかどうかの基準値
        static float Front = 0.0f;
        /// <summary>
        /// 基準とする物と対象物を入れると基準とするものから見てどの方向にいるかが返ってくる関数
        /// </summary>
        /// <param name="targetpos">対象物の座標</param>
        /// <param name="fromtransform">基準とする物の座標</param>
        /// <returns>どの方向にいるか</returns>
        public static GameObject GetObj(Transform fromtransform, float judgerange)
        {
            //持ってきた情報をobjに入れる
            GameObject obj = Get(fromtransform, judgerange);

            if (obj == null) return null;

            var OtherObj = obj.GetComponent<OtherObject>();

            if (OtherObj == null) return null;

            bool isMust = OtherObj.IsMustFront;

            if (!isMust) return obj;

            bool dot = DotFront(fromtransform, obj.transform.position);

            if (obj.TryGetComponent<OtherObject>(out var Other) && dot)
            {
                return Other.gameObject;
            }
            return null;
        }

        static bool DotFront(Transform from,Vector3 to)
        {
            Vector3 pos = (from.position - to).normalized;

            
            float dot = Vector3.Dot(from.transform.forward, pos);

            bool front = dot > Front;

            return front;
        }

        static GameObject Get(Transform from,float judgerange)
        {
            //光線を出す座標と方向を決める
            Ray ray = new Ray(from.position, from.forward);

            //当たった情報を持ってくる
            RaycastHit hit;

            if (!Physics.Raycast(ray, out hit, judgerange)) return null;

            GameObject obj = hit.collider.gameObject;

            return obj;
        }
    }
}