using UnityEngine;
using UnityEngine.InputSystem;
using System;
using Assets.Scripts.Utility.StaticObjects;

namespace Assets.Scripts.Game.Player
{
    /// <summary>
    /// Playerの入力処理と移動・回転処理が組まれていて、これを付けると自動的にRigidBodyがゲームオブジェクトに付く
    /// </summary>
    /// RequireComponentで必要なコンポーネントが付くようにしてある
    [RequireComponent(typeof(Collider), (typeof(Rigidbody)))]
    public class PlayerInputController : MonoBehaviour, IReset
    {
        [SerializeField] float PlayerRange = 5.0f;

        [Header("入力設定")]
        //入力値の取得  
        Vector2 InputVer;

        //InputAction
        private InputAction MoveAction;

        private InputAction AttackAction;

        private InputAction JumpAction;

        private InputAction UmbrellaAction;

        //-----Component取得-----
        PlayerAttackInput AttackInput;

        PlayerMoveInput MoveInput;

        Umbrella UmbrellaInput;

        [SerializeField, HideInInspector] Vector3 resetPos = Vector3.zero;

        private void OnValidate()
        {
            resetPos = transform.position;
        }

        private void Start()
        {
            //InputActionの取得
            AttackAction = StaticInputManager.Instance_.GetInputAction(
                         MapName.Player, "Attack");

            JumpAction = StaticInputManager.Instance_.GetInputAction(
                          MapName.Player, "Jump");

            MoveAction = StaticInputManager.Instance_.GetInputAction(
                          MapName.Player, "Move");

            UmbrellaAction = StaticInputManager.Instance_.GetInputAction(
                          MapName.Player, "Interact");

            var Cloth = GetComponent<PlayerBody>().OwnedClothing;
            if(Cloth==null)
            {
                Debug.LogError("Cloth is Null!!");
            }

            var Body = transform.Find("Body");

            // AttackInputのコンストラクタ
            AttackInput = new PlayerAttackInput(Body, PlayerRange, Cloth);

            MoveInput = GetComponent<PlayerMoveInput>();

            UmbrellaInput = GetComponent<Umbrella>();

            //InputSystemのAttackのキーを押している間の処理にAttackInput.Attack関数を登録する
            AttackAction.performed += OnCallAttack;

            //InputSystemのJumpのキーを押したときの処理にOnJumpイベントを登録する(こちらはMoveInput側でOnJumpに登録してもらった関数を登録している)
            //JumpAction.performed += _ => OnJump?.Invoke();
            JumpAction.performed += OnCallJumpAction;

            UmbrellaAction.started += Umbrella;
        }

        private void OnCallAttack(InputAction.CallbackContext cont)
        {
            AttackInput?.Attack(cont);
        }

        private void OnCallJumpAction(InputAction.CallbackContext cont)
        {
            MoveInput?.JumpInput.Jump();
        }

        void Umbrella(InputAction.CallbackContext cont)
        {
            UmbrellaInput?.OnUmbrella();
        }

        private void OnDestroy()
        {
            AttackAction.performed -= OnCallAttack;
            JumpAction.performed -= OnCallJumpAction;
            UmbrellaAction.started -= Umbrella;
        }

        void Update()
        {
            //移動入力取得
            if (MoveAction != null)
            {
                InputVer = MoveAction.ReadValue<Vector2>();
            }
        }

        void FixedUpdate()
        {
            MoveInput.Move(InputVer);
        }

        /// <summary>
        /// Playerの初期位置リセット用
        /// </summary>
        public void IReset()
        {
            transform.position = resetPos;
        }
    }
}
