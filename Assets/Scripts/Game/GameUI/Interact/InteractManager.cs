using Assets.Scripts.Game.OtherGameObject;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.ChestofDrawerType;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject.Mashine;
using System;
using UnityEngine;
/// <summary>
/// ステージにあるオブジェクトの種類取得用キー
/// </summary>
public enum InteractType
{
    None,
    Chest,
    Delivery,
    Desk,
    WashingMachine,
    TrashBox,
    Valve
}
/// <summary>
/// 画面に表示する内容
/// </summary>
[System.Serializable]
public class InteractData
{
    [Header("インタラクトの種類")] public InteractType Type;

    [Header("対象名")] public string Name;

    [Header("操作説明")] public string Message;
}


namespace Assets.Scripts.Game.GameUI.Interact
{
    /// <summary>
    /// インタラクト管理クラス
    /// </summary>
    public class InteractManager : MonoBehaviour
    {
        [Header("検出クラス")]
        [SerializeField]
        private InteractDetector Detector;

        // 現在の対象
        public OtherObject CurrentTarget { get; private set; }

        // 対象変更イベント
        public event Action<OtherObject> OnTargetChanged;


        private void Update()
        {
            DetectTarget();
        }


        /// <summary>
        /// 対象オブジェクトの検出しイベント登録
        /// </summary>
        private void DetectTarget()
        {
            if (Detector == null) return;

            OtherObject detected = Detector.Detect();

            // 対象が変わっていない場合
            if (CurrentTarget == detected) return;

            CurrentTarget = detected;

            // 対象変更を通知
            OnTargetChanged?.Invoke(CurrentTarget);
        }


        /// <summary>
        /// インタラクト対象の種類を取得
        /// </summary>
        public InteractType GetInteractType(OtherObject target)
        {
            if (target == null) return InteractType.None;

            return target switch
            {
                ChestObject => InteractType.Chest,
                Delivery => InteractType.Delivery,
                Desk => InteractType.Desk,
                WashingMachine => InteractType.WashingMachine,
                TrashBox => InteractType.TrashBox,
                Valve => InteractType.Valve,

                _ => InteractType.None
            };
        }
    }
}



