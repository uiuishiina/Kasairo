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
    /// シャワーのオン、オフ切り替えの関数
    /// </summary>
    public void Toggle()
    {
        IsShower = !IsShower;
        Shower.SetIsShower(IsShower);
    }


    /// <summary>
    /// シャワーの色を順番に変えていく関数
    /// </summary>
    public void NextColor()
    {
        int current = (int)Shower.SetShowerStatus.CurrentColor;

        int next = current << 1;

        if (next == 0 || next > (int)PrimaryColorState.Yellow)
        {
            next = (int)PrimaryColorState.Red;
        }

        Shower.ChangeColor((PrimaryColorState)next);
    }
}
