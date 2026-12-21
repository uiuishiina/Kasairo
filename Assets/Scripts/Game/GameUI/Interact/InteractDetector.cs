using Assets.Scripts.Game.StageObject;
using Assets.Scripts.Game.StageObject.CheckingClothing;
using UnityEngine;



namespace Assets.Scripts.Game.GameUI.Interact
{
    /// <summary>
    /// プレイヤーの前にあるオブジェクト表示用
    /// </summary>
    public class InteractDetector : MonoBehaviour
    {
        [SerializeField, Header("プレイヤーの判定位置")] private Transform PlayerBody;
        [Header("判定距離")] private const float Range = 5.0f;

        public IStageObject Detect()
        {
            if (PlayerBody == null) return null;

            GameObject obj = DotJudge.GetObj(PlayerBody, Range);

            if (obj == null) return null;

            return obj.GetComponentInParent<IStageObject>();
        }
    }
}



