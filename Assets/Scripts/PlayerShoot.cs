using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public Transform weaponTransform;
    private Vector3 mousePosition;
    public Vector3 aimDirection;
    private float aimAngle;
    private SpriteRenderer playerSpite;

    [Header ("Shooting Components")]
    private bool shot;
    [SerializeField] private GameObject laser;
    [SerializeField] private Transform shootTransform;

    [Header("Audio Components")]
    [SerializeField] private GameAudio gameAudio;

    [Header("Input Components")]
    [SerializeField] private PlayerInput playerInput;
    private InputAction shootAction;
    
    private void Awake()
    {
        weaponTransform = GameObject.Find("Weapon Parent").GetComponent<Transform>();
        playerSpite = GetComponent<SpriteRenderer>();
        shootTransform = GameObject.Find("Shoot").GetComponent<Transform>();
        shootAction = playerInput.actions.FindAction("Shoot");
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    //private void OnEnable()
    //{
    //    if (playerInput.currentActionMap == playerInput.actions.FindActionMap("General"))
    //    {
    //        playerInput.actions.FindAction("Shoot").performed += Shoot;
    //        playerInput.actions.FindAction("Shoot").canceled += Shoot;
    //    }
    //}

    //private void OnDisable()
    //{
    //    if (playerInput.currentActionMap == playerInput.actions.FindActionMap("General"))
    //    {
    //        playerInput.actions.FindAction("Shoot").performed -= Shoot;
    //        playerInput.actions.FindAction("Shoot").canceled -= Shoot;
    //    }

    //}

    public void AimLogic()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        aimDirection = mousePosition - this.transform.position;

        aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

        //weaponTransform.rotation = Quaternion.Euler(0f, 0f, aimAngle);

        if (aimDirection.x > 0f)
        {
            weaponTransform.rotation = Quaternion.Euler(0f, 0f, aimAngle);
            playerSpite.flipX = false;
        }
        else if (aimDirection.x < 0f)
        {
            weaponTransform.rotation = Quaternion.Euler(180f, 0f, -aimAngle);
            playerSpite.flipX = true;
        }
    }

    /*
    public void Shoot(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            shot = true;
            Instantiate(laser, shootTransform.position, shootTransform.rotation);
            gameAudio.PistolSFX();
            Debug.Log($"Aim Direction: {aimDirection}");
        }
        else
        {
            shot = false;
        }

    }
    */

    public void Shoot(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            shot = true;
            GameObject newProjectile = Instantiate(laser, shootTransform.position, shootTransform.rotation);
            newProjectile.GetComponent<Projectile>().Initialize(aimDirection.normalized);
            gameAudio.PistolSFX();
            Debug.Log($"Aim Direction: {aimDirection}");
        }
        else
        {
            shot = false;
        }

    }

    public void ShootLogic()
    {
        if (shot)
        {
            //Instantiate(laser, shootTransform.position, shootTransform.rotation);
        }
    }

    // Update is called once per frame
    void Update()
    {
        AimLogic();
        //ShootLogic();
        //Debug.Log($"Mouse Pisition: {mousePosition}. Aim Position: {aimDirection}");
    }
}
