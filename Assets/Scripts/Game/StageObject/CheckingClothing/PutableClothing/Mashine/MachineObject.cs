using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Game.StageObject.CheckingClothing.PutableClothing.Mashine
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
        protected bool IsCool()
        {
            return Time > 0;
        }

        /// <summary>
        /// Playerが衣類を機械オブジェクトに入れた瞬間にクールタイム中にする
        /// </summary>
        protected void ApplyCoolTime()
        {
            //クールタイムを終えているならクールタイムを設ける
            if (!IsCool()) Time = CoolTime;
        }
        /// <summary>
        /// 機械オブジェクトの共通処理(playerが衣類を置いたり取ったりする)
        /// </summary>
        /// <param name="ownedClothing"></param>
        public override void ObjectAction(OwnedClothing ownedClothing)
        {
            //機械オブジェクト側が衣類を持っているかどうか
            if (HasClothes())
            {
                //playerが衣類を持っているかどうか(持っていないなら処理する)
                if (!Check(ownedClothing))
                {
                    //playerが機械オブジェクトから衣類を取る
                    GetCloth(ownedClothing);
                }
            }
            else
            {
                //playerが衣類を持っているかどうか(持っているなら処理する)
                if (Check(ownedClothing))
                {
                    //機械オブジェクトにクールタイムを設ける
                    ApplyCoolTime();
                    //playerが機械オブジェクトに衣類を置く
                    PutCloth(ownedClothing);
                }
            }
        }

        private void Update()
        {
            //クールタイムが0を下回らないようにする
            if (Time <= 0)
            {
                Time = 0;
            }
            else
            {
                Time -= GameTime.DeltaTime;
            }
        }

        public override void IReset()
        {
            base.IReset();

            Time = 0;
        }
    }
}