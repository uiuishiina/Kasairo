using Assets.Scripts.Game.Player;
using UnityEngine;

public class Umbrella : MonoBehaviour
{
    public bool IsUmbrella {  get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsUmbrella = false;
    }
    public void OnUmbrella()
    {
        IsUmbrella = !IsUmbrella;
        Debug.Log(IsUmbrella);
    }
}
