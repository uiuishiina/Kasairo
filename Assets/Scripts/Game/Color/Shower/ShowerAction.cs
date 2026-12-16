using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using UnityEngine;

public class ShowerAction : MonoBehaviour
{
    private Shower Shower;
    private bool IsShower = false;

    private void Awake()
    {
        Shower = GetComponent<Shower>();
    }

    /// <summary>
    /// シャワーの色を順番に変えていく関数
    /// </summary>
    public void NextColor()
    {
        Shower.ChangeColor();
    }

    /// <summary>
    /// シャワーのオン、オフ切り替えの関数
    /// </summary>
    public void Toggle()
    {
        IsShower = !IsShower;
        Shower.SetIsShower(IsShower);
    }
}
