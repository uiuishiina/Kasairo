using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using UnityEngine;

public class ShowerAction : MonoBehaviour
{
    private Shower Shower;

    private void Awake()
    {
        Shower = GetComponent<Shower>();
    }
    public void ChangeParticleColor(PrimaryColorState color)
    {
        Shower.SetShowerParticle.ChangeParticleColor(color);
    }

    /// <summary>
    /// シャワーのオン、オフ切り替えの関数
    /// </summary>
    public void ToggleShower()
    {
        Shower.SetShowerStatus.SetIsShower() = !isShower;
    }

    /// <summary>
    /// シャワーの色を赤に
    /// </summary>
    public void ChangeShowerColoRed()
    {
        Shower.SetShowerStatus.SetShowerColor(PrimaryColorState.Red);
    }

    /// <summary>
    /// シャワーの色を青に
    /// </summary>
    public void ChangeShowerColorBlue()
    {
        Shower.SetShowerStatus.SetShowerColor(PrimaryColorState.Blue);
    }

    /// <summary>
    /// シャワーの色を黄に
    /// </summary>
    public void ChangeShowerColorYellow()
    {
        Shower.SetShowerStatus.SetShowerColor(PrimaryColorState.Yellow);
    }

    /// <summary>
    /// シャワーの色を順番に変えていく関数
    /// </summary>
    public void CicleShowerColor()
    {
        count = count % cycleColorList.Length;
        showerColor = cycleColorList[count];
        count++;
    }
}
