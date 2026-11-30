using UnityEngine;

public class ShowerStatus : MonoBehaviour
{ 
    // シャワーの色
    [SerializeField] private PrimaryColorState showerColor;

    //  シャワーのオン、オフ
    [SerializeField] private bool isShower = false;
    
    /// <summary>
    /// 読み取り専用のプロパティ
    /// </summary>
    public PrimaryColorState CurrentColor => showerColor;

    /// <summary>
    /// 読み取り専用のプロパティ
    /// </summary>
    public bool IsShower => isShower;

    /// <summary>
    /// シャワーの色を変える関数
    /// </summary>
    /// <param name="col">基本色のstateが入る</param>
    public void ChangeShowerColor(PrimaryColorState col)
    {
        if (col is PrimaryColorState.Red or 
            PrimaryColorState.Blue or 
            PrimaryColorState.Yellow) showerColor = col;
    }

    /// <summary>
    /// シャワーのオン、オフ切り替えの関数
    /// </summary>
    public void ToggleShower()
    {
        isShower = !isShower;
    }
}
