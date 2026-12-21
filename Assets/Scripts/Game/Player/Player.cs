using UnityEngine;
using Assets.Scripts.Game.Player;
using Assets.Scripts.Game.GameColor;
public class Player : MonoBehaviour
{
    PlayerInputController InputController;

    Umbrella Umbrella;

    OwnedClothing OwnedClothing;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InputController = GetComponent<PlayerInputController>();

        Umbrella = GetComponent<Umbrella>();

        OwnedClothing = GetComponent<OwnedClothing>();
    }
}
