using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// インタラクト用データ構造体
/// </summary>
[System.Serializable]
public struct WorldToUIData
{
    [Header("対象オブジェクト")] public Transform TargetObject;
    [Header("対象UI")] public RectTransform TargetRectTransform;
    [Header("オフセット")] public Vector2 OffSet;
}

namespace Assets.Scripts.Game.GameUI.Interact
{
    /// <summary>
    /// インタラクト実行クラス
    /// </summary>
    public class InteractManager : StaticObject.StaticObject<InteractManager>
    {
        [SerializeField, Header("メインカメラ")] private Camera MainCamera;
        [SerializeField, Header("全体Canvas")] private Canvas TargetCanvas;
        RectTransform CanvasRectTransform;

        Camera UICamera;

        [SerializeField] private List<WorldToUIData> TargetList = new();

        private void Awake()
        {
            //コンポーネントの取得
            CanvasRectTransform = TargetCanvas.GetComponent<RectTransform>();
            //CanvasのRenderModeに応じてカメラを取得
            UICamera =
                TargetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : TargetCanvas.worldCamera;
        }
        void Update()
        {
            //UIの座標を更新
            //foreach (var target in TargetList)
            //{
            //    UpdateUIPosition(target);
            //}
        }

        /// <summary>
        /// 座標変換関数
        /// </summary>
        public void UpdateUIPosition(WorldToUIData target)
        {
            if (target.TargetObject == null || target.TargetRectTransform == null) return;

            //ゲームオブジェクトのワールド座標を取得し、オフセットを加える
            Vector3 worldPosition = target.TargetObject.position + Vector3.up * target.OffSet.y + Vector3.right * target.OffSet.x;

            //ゲームオブジェクトのワールド座標をスクリーン座標に変換
            Vector3 screenPosition = MainCamera.WorldToScreenPoint(worldPosition);

            //スクリーン座標がカメラの前にあるかどうかを確認し、UIの表示・非表示を切り替える
            if (screenPosition.z <= 0)
            {
                target.TargetRectTransform.gameObject.SetActive(false);
            }
            target.TargetRectTransform.gameObject.SetActive(true);

            //スクリーン座標をCanvasのローカル座標に変換
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle
            (CanvasRectTransform, screenPosition, UICamera, out Vector2 localPosition))
            {
                //UIの位置を更新
                target.TargetRectTransform.anchoredPosition = localPosition;
            }
        }
    }
}



