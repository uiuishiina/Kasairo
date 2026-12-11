using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

namespace Assets.Scripts.Game.GameUI.Interact
{
    /// <summary>
    /// 各仕掛けに触れるかどうかを表示するクラス
    /// </summary>
    public class InteractableDetector : MonoBehaviour
    {
        [SerializeField]private Text ObjectText;

        [SerializeField] private WorldToUIData DataList;

        [SerializeField]InteractManager interactManager;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void FixedUpdate()
        {
            interactManager.UpdateUIPosition(DataList);
        }
    }
}




