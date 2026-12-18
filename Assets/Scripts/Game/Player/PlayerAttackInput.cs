using UnityEngine;
using UnityEngine.InputSystem;
using Assets.Scripts.Game.StageObject;
using Assets.Scripts.Game.StageObject.CheckingClothing;
using Assets.Scripts.Game.GameColor;

/// <summary>
/// playerがミシンなどのオブジェクトに触れたときの処理だけがあるクラス
/// </summary>
public class PlayerAttackInput 
{
    readonly Transform PlayerBody;

    readonly float PlayerRange;

    readonly OwnedClothing OwnedClothing;
    /// <summary>
    /// この関数内で、PlayerAttackInput内のAttackActionにInputAction内のPlayerの中にあるAttackというActionが代入され、引数に入れたBodyがPlayerAttackInput内のP_Bodyに代入される
    /// </summary>
    /// <param name="body">Playerの体として定義しているもの</param>
    public PlayerAttackInput(Transform body,float range,OwnedClothing myclothe)
    {
        PlayerBody = body;

        PlayerRange = range;

        OwnedClothing = myclothe;
    }
    /// <summary>
    /// InputAction内のAttackに登録してあるキーを押すことによってAttack関数が処理される
    /// </summary>
    /// <param name="cont">登録したキーの入力値</param>
    public void Attack(InputAction.CallbackContext cont)
    {
        var obj = DotJudge.GetObj(PlayerBody,PlayerRange);

        if (obj==null) return;

        var otherobj = obj.GetComponent<IStageObject>();

        if (otherobj == null) return;

        otherobj.ObjectAction(OwnedClothing);
    }
}
