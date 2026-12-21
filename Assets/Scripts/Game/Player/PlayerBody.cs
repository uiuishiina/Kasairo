using Assets.Scripts.Game.GameColor;
using Assets.Scripts.Game.GameColor.Shower;
using Assets.Scripts.Utility;
using UnityEngine;
[RequireComponent(typeof(OwnedClothing), typeof(Umbrella), typeof(PlayerMoveInput))]
public class PlayerBody : MonoBehaviour
{
    [SerializeField] float DebuffTime = 0;//playerの移動速度が下がる時間

    [SerializeField] int LayerMaskNum = 3;//PaticleSystemのColliderModuleに登録するLayerの番号

    const int MultipleNum = 2;//playerの移動速度が下がる時間に掛ける倍数

    const int LimitDebuffTime = 5;//playerの移動速度が下がる時間の上限

    OwnedClothing Clothing = null;//PlayerBodyとPlayerAttackInputで使うOwnedClothingクラス

    /// <summary>
    /// PlayerAttackInputが参照するプロパティ変数
    /// </summary>
    public OwnedClothing OwnedClothing => Clothing;

    Umbrella Umbrella = null;//傘の開閉をBodyで見るための変数

    PlayerMoveInput MoveInput = null;//移動速度が下がる処理をBodyでするための変数

    bool Init = false;//必要なクラスがすべて取得できているかどうかを判定する変数
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init = true;
        //処理するのに必要なクラスを取得する(どれか1つでも持っていなかったらInitがfalseになる)
        Clothing = GetComponent<OwnedClothing>();
        if(Clothing == null)
        {
            Init = false;
            Debug.LogError("衣類に関するscriptがない");
        }

        Umbrella = GetComponent<Umbrella>();
        if(Umbrella == null)
        {
            Init = false;
            Debug.LogError("傘がない");
        }

        MoveInput = GetComponent<PlayerMoveInput>();
        if (MoveInput == null)
        {
            Init = false;
            Debug.LogError("MoveInputがない");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        //傘が開いていたらPaticleSystemのColliderModuleにLayerを登録して処理を終わる
        if (!Init || Umbrella.IsUmbrella)
        {
            particle.SubscriptionLayerMask(LayerMaskNum);
            return;
        }

        MoveInput.EnterWaterDebuff();

        //playerが衣類のモデルを持っていたら色を変える
        if(Clothing.Model != null)
        {
            ShowerStatus shower = other.gameObject.GetComponent<ShowerStatus>();

            bool isshower = shower.GetIsShower;

            if (!isshower) return;

            PrimaryColorState color = shower.CurrentColor;

            if (color == PrimaryColorState.None)
            {
                //Noneなら白くする
                Clothing.ClearShower();
            }
            else
            {
                //Noneでなければシャワーの色を衣類に反映させる
                Clothing.ShowerEnter(color);
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        ShowerStatus shower = other.gameObject.GetComponent<ShowerStatus>();

        bool isshower = shower.GetIsShower;

        if (!isshower) return;

        //シャワーを浴びている最中に傘を開いたら、PaticleSystemのColliderModuleにLayerを登録して処理を終わる
        if (!Init || Umbrella.IsUmbrella)
        {
            particle.SubscriptionLayerMask(LayerMaskNum);
            return;
        }

        //傘が閉じていたら、Layerを削除する
        particle.RemoveLayerMask(LayerMaskNum);

        PrimaryColorState color = shower.CurrentColor;

        if (color == PrimaryColorState.None)
        {
            //Noneなら白くする
            Clothing.ClearShower();
        }
        else
        {
            //Noneでなければシャワーの色を衣類に反映させる
            Clothing.ShowerEnter(color);
        }

        //移動速度が下がる時間が上限を上回らないようにする
        if (DebuffTime >= LimitDebuffTime)
        {
            DebuffTime = LimitDebuffTime;
        }
        else
        {
            DebuffTime += GameTime.FixedDeltaTime;
        }
    }

    void OnTriggerExit(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        ShowerStatus shower = other.gameObject.GetComponent<ShowerStatus>();

        bool isshower = shower.GetIsShower;

        if (!isshower) return;

        //シャワーから出たら、、Layerを削除する
        particle.RemoveLayerMask(LayerMaskNum);

        int time = Mathf.RoundToInt(DebuffTime) * MultipleNum;

        //移動速度に指定した倍数を掛けた数をMoveInput側の関数に渡す
        MoveInput.ExitWaterDebuff(time);

        //シャワーを浴びた時間をリセットする
        DebuffTime = 0;
    }
}
