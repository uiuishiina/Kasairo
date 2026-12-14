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
    public void Color(PrimaryColorState num)
    {
        //switch (num)
        //{
        //    case 1:
        //        Shower.ChangeColor(PrimaryColorState.Blue);

        //        break;

        //    case 2:
        //        Shower.ChangeColor(PrimaryColorState.Yellow);
        //        break;

        //    case 4:
        //        Shower.ChangeColor(PrimaryColorState.Red);
        //        break;

        //    default:
        //        break;
        //}
    }
}
