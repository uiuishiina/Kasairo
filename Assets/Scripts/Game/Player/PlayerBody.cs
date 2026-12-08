using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using Assets.Utility.Time;
using UnityEngine;
[RequireComponent(typeof(OwnedClothing), typeof(Umbrella), typeof(PlayerMoveInput))]
public class PlayerBody : MonoBehaviour
{
    [SerializeField] float DebuffTime = 0;//player‚ÌˆÚ“®‘¬“x‚ª‰º‚ª‚éŽžŠÔ

    [SerializeField] float ShowerLifeTime = 2;

    OwnedClothing OwnedClothing = null;

    Umbrella Umbrella = null;

    PlayerMoveInput MoveInput = null;

    bool init = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        init = true;
        OwnedClothing = GetComponent<OwnedClothing>();
        if(OwnedClothing == null)
        {
            init = false;
            Debug.LogError("ˆß—Þ‚ÉŠÖ‚·‚éscript‚ª‚È‚¢");
        }

        Umbrella = GetComponent<Umbrella>();
        if(Umbrella == null)
        {
            init = false;
            Debug.LogError("ŽP‚ª‚È‚¢");
        }

        MoveInput = GetComponent<PlayerMoveInput>();
        if (MoveInput == null)
        {
            init = false;
            Debug.LogError("MoveInput‚ª‚È‚¢");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!init||Umbrella.IsUmbrella) return;

        MoveInput.EnterWaterDebuff();

        if(OwnedClothing.Model != null)
        {
            if (other.gameObject.TryGetComponent(out ShowerStatus shower))
            {
                PrimaryColorState color = shower.CurrentColor;

                if (color == PrimaryColorState.None)
                {
                    OwnedClothing.ClearShower();
                }
                else
                {
                    OwnedClothing.ShowerEnter(color);
                }
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        ShowerParticle particle = other.GetComponent<ShowerParticle>();

        particle.ChangeParticleStartLifeTime(ShowerLifeTime);

        if (!init || Umbrella.IsUmbrella) return;

        particle.ResetParticleStartLifeTime();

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

        particle.ResetParticleStartLifeTime();

        int time = Mathf.RoundToInt(DebuffTime) * 2;

        MoveInput.ExitWaterDebuff(time);

        DebuffTime = 0;
    }
}
