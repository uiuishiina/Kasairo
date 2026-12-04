using UnityEngine;

public class ShowerStatus : MonoBehaviour
{ 
    //  シャワーの色
    [SerializeField] private PrimaryColorState showerColor;

    //  シャワーのオン、オフ
    [SerializeField] private bool isShower = false;

    //  循環するシャワーの色のリスト（順番を決める用）
    [SerializeField] private PrimaryColorState[] cycleColorList = {PrimaryColorState.Red, PrimaryColorState.Blue, PrimaryColorState.Yellow};

    //  シャワーの色のリストを回すための変数
    private int count = 0;
    
    /// <summary>
    /// 読み取り専用のプロパティ
    /// </summary>
    public PrimaryColorState CurrentColor => showerColor;

    /// <summary>
    /// 読み取り専用のプロパティ
    /// </summary>
    public bool IsShower => isShower;

    /// <summary>
    /// シャワーのオン、オフ切り替えの関数
    /// </summary>
    public void ToggleShower()
    {
        isShower = !isShower;
    }

    /// <summary>
    /// シャワーの色を赤に
    /// </summary>
    public void ChangeShowerColoRed()
    {
        showerColor = PrimaryColorState.Red;
    }

    /// <summary>
    /// シャワーの色を青に
    /// </summary>
    public void ChangeShowerColorBlue()
    {
        showerColor = PrimaryColorState.Blue;
    }

    /// <summary>
    /// シャワーの色を黄に
    /// </summary>
    public void ChangeShowerColorYellow()
    {
        showerColor = PrimaryColorState.Yellow;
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
