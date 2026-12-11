using UnityEngine;

public class ShowerStatus : MonoBehaviour
{ 
    //  シャワーの色
    [SerializeField] private PrimaryColorState ShowerColor;

    //  シャワーのオン、オフ
    [SerializeField] private bool IsShower = false;

    //  循環するシャワーの色のリスト（順番を決める用）
    [SerializeField] private PrimaryColorState[] cycleColorList = {PrimaryColorState.Red, PrimaryColorState.Blue, PrimaryColorState.Yellow};

    //  シャワーの色のリストを回すための変数
    private int count = 0;
    
    /// <summary>
    /// 読み取り専用のプロパティ
    /// </summary>
    public PrimaryColorState GetShowerColor => ShowerColor;

    /// <summary>
    /// 読み取り専用のプロパティ
    /// </summary>
    public bool GetIsShower => IsShower;

    public void SetShowerColor(PrimaryColorState color)
    {
        ShowerColor = color;
    }

    public void SetIsShower(bool isShower)
    {
        IsShower = isShower;
    }
}
