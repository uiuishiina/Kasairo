using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using Assets.Utility.Time;
using UnityEngine;
using UnityEngine.SearchService;
[RequireComponent(typeof(OwnedClothing), typeof(Umbrella), typeof(PlayerMoveInput))]
public class PlayerBody : MonoBehaviour
{
    [SerializeField] float DebuffTime = 0;//player‚ÌˆÚ“®‘¬“x‚ª‰º‚ª‚éŽžŠÔ

    [SerializeField] float ShowerLifeTime = 2;

    [SerializeField] int LayerMaskNum = 3;

    OwnedClothing Clothing = null;

    public OwnedClothing OwnedClothing => Clothing;

    Umbrella Umbrella = null;

    PlayerMoveInput MoveInput = null;

    bool Init = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init = true;
        Clothing = GetComponent<OwnedClothing>();
        if(Clothing == null)
        {
            Init = false;
            Debug.LogError("ˆß—Þ‚ÉŠÖ‚·‚éscript‚ª‚È‚¢");
        }

        Umbrella = GetComponent<Umbrella>();
        if(Umbrella == null)
        {
            Init = false;
            Debug.LogError("ŽP‚ª‚È‚¢");
        }

        MoveInput = GetComponent<PlayerMoveInput>();
        if (MoveInput == null)
        {
            Init = false;
            Debug.LogError("MoveInput‚ª‚È‚¢");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        if (!Init || Umbrella.IsUmbrella)
        {
            particle.SubscriptionLayerMask(LayerMaskNum);
            return;
        }

        MoveInput.EnterWaterDebuff();

        if(Clothing.Model != null)
        {
            if (other.gameObject.TryGetComponent(out ShowerStatus shower))
            {
                PrimaryColorState color = shower.CurrentColor;

                if (color == PrimaryColorState.None)
                {
                    Clothing.ClearShower();
                }
                else
                {
                    Clothing.ShowerEnter(color);
                }
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        if (!Init || Umbrella.IsUmbrella)
        {
            particle.SubscriptionLayerMask(LayerMaskNum);
            return;
        }

        particle.RemoveLayerMask(LayerMaskNum);

        if (DebuffTime >= 5)
        {
            DebuffTime = 5;
        }
        else
        {
            DebuffTime += GameTime.FixedDeltaTime;
        }
    }

    void OnTriggerExit(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        particle.RemoveLayerMask(LayerMaskNum);

        int time = Mathf.RoundToInt(DebuffTime) * 2;

        MoveInput.ExitWaterDebuff(time);

        DebuffTime = 0;
    }
}
