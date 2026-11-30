using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// インタラクト用データ構造体
/// </summary>
[System.Serializable]
public struct WorldToUIData
{
    [Header("対象オブジェクト")] public Transform TargetObject;
    [Header("対象RectTransform")] public RectTransform TargetRectTransform;
    [Header("オフセット")] public float OffSet;
}

namespace Assets.Scripts.Game.GameUI.Interact
{
    /// <summary>
    /// インタラクトパーツ
    /// </summary>
    public class Interact : MonoBehaviour
    {
        [SerializeField] Transform Player;

        [SerializeField] float Distance;//オブジェクト同士の距離

        [SerializeField] GameObject TouchText;

        private void Start()
        {
            TouchText.SetActive(false);
        }

        private void Update()
        {
            IsTouch();
        }

        /// <summary>
        /// 仕掛けに触れるかどうか
        /// </summary>
        public bool IsTouch()
        {
            float distance = Vector3.Distance(Player.transform.position, TargetList[0].TargetObject.transform.position);

            if (distance < Distance)
            {
                UpdateUIPosition();
                TouchText.SetActive(true);
                Debug.Log("触れます");
            }
            else
            {
                TouchText.SetActive(false);
            }
            return true;
        }
        /// <summary>
        /// タンスから取れた服の表示
        /// </summary>
        public void GetClothing()
        {

        }

        /// <summary>
        /// 机に置かれている服の種類
        /// </summary>
        public void DeskClothes()
        {

        }

        [SerializeField, Header("メインカメラ")] private Camera MainCamera;
        [SerializeField, Header("Canvas")] private Canvas TargetCanvas;
        [SerializeField] private List<WorldToUIData> TargetList = new();

        RectTransform CanvasRectTransform;

        Camera UICamera;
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
        /// <summary>
        /// 座標変換関数
        /// </summary>
        public void UpdateUIPosition()
        {
            foreach (var target in TargetList)
            {
                if (target.TargetObject == null || target.TargetRectTransform == null) continue;

                //ゲームオブジェクトのワールド座標を取得し、オフセットを加える
                Vector3 worldPosition = target.TargetObject.position + Vector3.up * target.OffSet;

                //ゲームオブジェクトのワールド座標をスクリーン座標に変換
                Vector3 screenPosition = MainCamera.WorldToScreenPoint(worldPosition);

                //スクリーン座標がカメラの前にあるかどうかを確認し、UIの表示・非表示を切り替える
                if (screenPosition.z <= 0)
                {
                    target.TargetRectTransform.gameObject.SetActive(false);
                    continue;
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
}



