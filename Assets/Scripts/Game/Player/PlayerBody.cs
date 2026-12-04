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
            Debug.LogError("àﬂóﬁÇ…ä÷Ç∑ÇÈscriptÇ™Ç»Ç¢");
        }

        Umbrella = GetComponent<Umbrella>();
        if(Umbrella == null)
        {
            init = false;
            Debug.LogError("éPÇ™Ç»Ç¢");
        }

        MoveInput = GetComponent<PlayerMoveInput>();
        if (MoveInput == null)
        {
            init = false;
            Debug.LogError("MoveInputÇ™Ç»Ç¢");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!init||Umbrella.IsUmbrella) return;

        MoveInput.EnterWaterDebuff();
        Debug.Log("ë¨ìxí·â∫");

        if(OwnedClothing.Model != null)
        {
            Debug.Log("ïûModel èäéùçœÇ›");

            if (other.gameObject.TryGetComponent(out ShowerStatus shower))
            {
                PrimaryColorState color = shower.CurrentColor;

                if (color == PrimaryColorState.None)
                {
                    OwnedClothing.ClearShower();
                    Debug.Log("Clear Shower");
                }
                else
                {
                    OwnedClothing.ShowerEnter(color);
                    Debug.Log("Paint Shower");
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
