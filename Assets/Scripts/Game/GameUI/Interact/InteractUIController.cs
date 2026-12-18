using Assets.Scripts.Game.GameUI.Interact;
using Assets.Scripts.Game.OtherGameObject;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Game.GameUI.Interact
{
    /// <summary>
    /// 表示位置の計算
    /// </summary>
    public class InteractUIController : MonoBehaviour
    {
        [Header("管理クラス")]
        [SerializeField]
        private InteractManager Manager;

        [Header("UI表示情報")]
        [SerializeField]
        private List<InteractData> UIDataList;

        [Header("UI")]
        [SerializeField]
        private GameObject InteractPanel;

        [SerializeField]
        private Text TargetNameText;

        [SerializeField]
        private Text MessageText;

        [Header("Canvas")]
        [SerializeField]
        private Canvas TargetCanvas;

        [Header("メインカメラ")]
        [SerializeField]
        private Camera MainCamera;

        [Header("表示位置オフセット")]
        [SerializeField]
        private Vector2 Offset;

        [SerializeField] private Transform Player;

        private RectTransform CanvasRectTransform;//スクリーン座標をローカル座標へ
        private RectTransform PanelRectTransform;//実際のUIの表示位置

        private Camera UICamera;

        // UI情報検索用
        private Dictionary<InteractType, InteractData> UIDataDictionary;

        // 現在の対象
        private OtherObject CurrentTarget;


        private void Awake()
        {
            Initialize();
        }


        private void OnEnable()
        {
            if (Manager != null) Manager.OnTargetChanged += UpdateInteractUI;
        }


        private void OnDisable()
        {
            if (Manager != null) Manager.OnTargetChanged -= UpdateInteractUI;
        }


        private void LateUpdate()
        {
            UpdateUIPosition();
        }


        /// <summary>
        /// 初期化
        /// </summary>
        private void Initialize()
        {
            if (Manager == null || TargetCanvas == null || InteractPanel == null || MainCamera == null)
            {
                Debug.LogError("InteractUIControllerの参照が設定されていません。", this);
                return;
            }

            // Dictionary初期化
            UIDataDictionary = new Dictionary<InteractType, InteractData>();

            foreach (InteractData data in UIDataList)
            {
                if (data == null) continue;

                if (UIDataDictionary.ContainsKey(data.Type))
                {
                    Debug.LogWarning($"UI情報が重複しています: {data.Type}", this);
                    continue;
                }

                UIDataDictionary.Add(data.Type, data);
            }

            // RectTransform取得
            CanvasRectTransform = TargetCanvas.GetComponent<RectTransform>();

            PanelRectTransform = InteractPanel.GetComponent<RectTransform>();

            // CanvasのRenderModeに応じてカメラ取得
            UICamera = TargetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : TargetCanvas.worldCamera;

            InteractPanel.SetActive(false);
        }


        /// <summary>
        /// UIの表示内容の更新
        /// </summary>
        private void UpdateInteractUI(OtherObject target)
        {
            CurrentTarget = target;

            // 対象が存在しない場合
            if (CurrentTarget == null)
            {
                InteractPanel.SetActive(false);
                return;
            }

            // 対象の種類を取得
            InteractType type = Manager.GetInteractType(CurrentTarget);

            // UI情報を検索
            if (!UIDataDictionary.TryGetValue(type, out InteractData data))
            {
                InteractPanel.SetActive(false);
                return;
            }

            // UI更新
            TargetNameText.text = data.Name;
            MessageText.text = data.Message;

            InteractPanel.SetActive(true);
        }


        /// <summary>
        /// UIの表示位置更新
        /// </summary>
        private void UpdateUIPosition()
        {
            if (!InteractPanel.activeSelf) return;

            // ワールド座標取得
            Vector3 worldPosition = Player.transform.position + Vector3.up * Offset.y + Vector3.right * Offset.x;

            // スクリーン座標に変換
            Vector3 screenPosition = MainCamera.WorldToScreenPoint(worldPosition);

            // カメラの後ろにある場合
            if (screenPosition.z <= 0)
            {
                InteractPanel.SetActive(false);
            }

            // カメラの前にある場合
            InteractPanel.SetActive(true);

            // Canvasのローカル座標に変換
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                CanvasRectTransform,
                screenPosition,
                UICamera,
                out Vector2 localPosition))
            {
                PanelRectTransform.anchoredPosition = localPosition;
            }
        }
    }
}
