using Assets.Scripts.Game.OtherGameObject;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.ChestofDrawerType;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject;
using Assets.Scripts.Game.OtherGameObject.CheckingClothing.PutableClothingObject.Mashine;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
        //UIの表示位置計算用
        [SerializeField, Header("メインカメラ")] private Camera MainCamera;
        [SerializeField, Header("全体Canvas")] private Canvas TargetCanvas;
        RectTransform CanvasRectTransform;
        Camera UICamera;


        //プレイヤーの前にあるオブジェクト表示用
        [SerializeField, Header("プレイヤーの判定位置")] private Transform PlayerBody;
        [Header("判定距離")] private const float range = 5.0f;
        GameObject obj;
        OtherObject Otherobj = null;


        //表示するデータなど
        [SerializeField] private WorldToUIData TargetList;
        [SerializeField, Header("対象名を表示するUI Text")] private Text TargetNameText;


        private void Awake()
        {
            if (PlayerBody == null || TargetNameText == null || TargetCanvas == null)
            {
                Debug.LogError("InteractManagerのPlayerBody、TargetNameText、TargetCanvasを設定してください。", this);
                return;
            }

            CanvasRectTransform = TargetCanvas.GetComponent<RectTransform>();
            TargetNameText.text = string.Empty;

            //CanvasのRenderModeに応じてカメラを取得
            UICamera =
                TargetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : TargetCanvas.worldCamera;
        }

        private void FixedUpdate()
        {
            InteractableDetector();

        }
        /// <summary>
        /// ミシンや洗濯機に触れるかどうかを表示する関数
        /// </summary>
        void InteractableDetector()
        {
            obj = DotJudge.GetObj(PlayerBody, range);
            Otherobj = obj != null ? obj.GetComponent<OtherObject>() : null;
            TargetNameText.text = Otherobj != null ? obj.name : string.Empty;
            UpdateUIPosition(TargetList);
        }

        /// <summary>
        /// ミシンや洗濯機に触れてかのイベント
        /// </summary>
        public void OnEvent()
        {
            switch (Otherobj)
            {
                case ChestObject chestObject://タンス
                    // 服を取り出しましたなどのテキスト表示
                    break;
                case Delivery delivery://納品
                    // 何かの処理
                    break;
                case Desk desk://机にふれたとき
                    // 何かの処理
                    break;
                case WashingMachine washingMachine://洗濯機
                    // 10秒放置
                    break;
                case TrashBox trashBox://ゴミ箱
                    // 服を破棄した際の減点数を表示
                    break;
                case Valve valve://バルブ
                    // どのシャワーを触れているかをアウトライン表示
                    break;
                default:
                    Debug.LogWarning("Unknown OtherObject type: " + Otherobj.GetType().Name);
                    break;
            }
        }

        /// <summary>
        /// 座標変換関数
        /// </summary>
        void UpdateUIPosition(WorldToUIData target)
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



