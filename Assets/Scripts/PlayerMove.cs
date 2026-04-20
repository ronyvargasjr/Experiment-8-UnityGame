using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D playerRb;
    private SpriteRenderer playerSprite;
    private Animator playerAnimator;
    private PlayerShoot playerAim;

    public Vector2 moveVector;
    [SerializeField] private float moveSpeed;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private InputActionAsset controls;


    private InputAction moveAction;
    // Start is called before the first frame update

    private void Awake()
    {
        moveAction = playerInput.actions.FindAction("Move");
    }
    void Start()
    {
        //playerInput = new PlayerInput();
        playerRb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        playerAnimator = GetComponent<Animator>();
        playerAim = GetComponent<PlayerShoot>();
    }
    //private void OnEnable()
    //{
    //    moveAction.performed += OnMove;
    //    //moveAction.canceled += OnMove;
    //}

    //private void OnDisable()
    //{
    //    moveAction.performed -= OnMove;
    //    //moveAction.canceled -= OnMove;
    //}
    public void Move(InputAction.CallbackContext ctx)
    {
        moveVector = ctx.ReadValue<Vector2>();

    }

    public void MoveLogic()
    {
        playerRb.velocity = new Vector2(moveVector.x, moveVector.y).normalized * moveSpeed;
    }

    public void AnimationLogic()
    {
        if (moveVector == Vector2.zero)
        {
            playerAnimator.Play("player_Idle");
        }
        else if (moveVector != Vector2.zero)
        {
            playerAnimator.Play("player_Move");
        }
    }

    // Update is called once per frame
    void Update()
    {
        MoveLogic();
        AnimationLogic();

        //if (actionMapManager.)

        //foreach (var map in playerInput.actions.actionMaps)
        //{
        //    Debug.Log($"{map.name} is {(map.enabled ? "ENABLED" : "DISABLED")}");
        //}
    }
}
