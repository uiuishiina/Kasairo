using Assets.Utility.Time;
using UnityEngine;

namespace Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject.Mashine
{
    /// <summary>
    /// OtherObjectを継承した、ミシンや洗濯機に共通した変数や関数をまとめたクラス
    /// </summary>
    public class MachineObject : PutableClothingObject
    {
        //機械を使ったときのクールタイム
        [SerializeField]
        protected float CoolTime = 10.0f;
        [SerializeField]
        protected float Time = 0;

        void Awake()
        {
            IsMustFront = true;
        }
        /// <summary>
        /// 機械のオブジェクトがクールタイム中かを判定する関数
        /// </summary>
        /// <returns>使えるかどうか(まだ使えないならtrue、もう使えるならfalse)</returns>
        protected bool iscool()
        {
            if (Time > 0)
            {
                return true;
            }

            Time = CoolTime;

            return false;
        }

        public override void ObjectAction(OwnedClothing ownedClothing)
        {
            if (iscool())
            {
                Debug.Log("まだ使えへんで");
                return;
            }
            
            if (HasClothes())
            {
                if (!Check(ownedClothing))
                {
                    GetCloth(ownedClothing);
                }
            }
            else
            {
                if (Check(ownedClothing))
                {
                    PutCloth(ownedClothing);
                }
            }
        }

        private void Update()
        {
            if (Time <= 0)
            {
                Time = 0;
            }
            else
            {
                Time -= GameTime.DeltaTime;
            }
        }
    }
}