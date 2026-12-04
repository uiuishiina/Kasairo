using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using UnityEngine;
[RequireComponent(typeof(OwnedClothing), typeof(Umbrella), typeof(PlayerMoveInput))]
public class PlayerBody : MonoBehaviour
{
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

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.TryGetComponent<Shower>(out var shower))
        {
            int time = Mathf.RoundToInt(shower.Debuff) * 2;

            MoveInput.ExitWaterDebuff(time);
        }
    }
}
