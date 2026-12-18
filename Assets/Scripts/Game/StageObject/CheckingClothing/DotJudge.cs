using Assets.Scripts.Game.StageObject;
using UnityEngine;

namespace Assets.Scripts.Game.StageObject.CheckingClothing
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

            //objがnullならここで終わり
            if (obj == null) return null;

            //objのクラスを取得する
            var OtherObj = obj.GetComponent<IStageObject>();

            //OtherObjがnullならここで終わり
            if (OtherObj == null) return null;

            //前方を取る必要があるかどうか
            bool isMust = OtherObj.IsMustFront;

            //なければそのまま取得したobjectを返す
            if (!isMust) return obj;

            //向き合っているかを判定する
            bool dot = DotFront(fromtransform, obj.transform.position);
            //
            if (!dot) return null;

            return obj;
        }
        /// <summary>
        /// 機械オブジェクトとプレイヤーが向き合っているかを返す関数
        /// </summary>
        /// <param name="from">オブジェクトの向き</param>
        /// <param name="to">対象のオブジェクトの座標</param>
        /// <returns>向き合っているかどうか(向き合っているならtrue)</returns>
        static bool DotFront(Transform from,Vector3 to)
        {
            Vector3 pos = -(from.position - to).normalized;
            
            float dot = Vector3.Dot(from.transform.forward, pos);

            bool front = dot > Front;

            return front;
        }
        /// <summary>
        /// プレイヤーの前方にあるゲームオブジェクトを取得する
        /// </summary>
        /// <param name="from">光線の開始地点</param>
        /// <param name="judgerange">光線を出す長さ</param>
        /// <returns>光線が当たったオブジェクト</returns>
        static GameObject Get(Transform from,float judgerange)
        {
            //光線を出す座標と方向を決める
            Ray ray = new Ray(from.position, from.forward);

            //当たった情報を持ってくる
            RaycastHit hit;

            //当たらなければnullを返す
            if (!Physics.Raycast(ray, out hit, judgerange)) return null;

            return hit.collider.gameObject;
        }
    }
}