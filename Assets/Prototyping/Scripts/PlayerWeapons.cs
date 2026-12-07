using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerWeapons : MonoBehaviour
{
    [Header("References")]
    public Camera playerCam;
    public LayerMask targetableLayers;
    public Transform rightHand;
    public Transform leftHand;
    public Weapon rightWeapon;
    public Weapon leftWeapon;
    public TextMeshProUGUI rightAbilityText;
    public TextMeshProUGUI leftAbilityText;
    public GameObject emptyHandPrefab;
    public Transform reticleParent;

    [Header("Animation Controllers")]
    public Animator characterAnimController;
    public Animator lManaCoreAnimController;
    public Animator rManaCoreAnimController;

    [Header("HUD Sliders")]
    public Slider rightAmmoSlider;    
    public Slider leftAmmoSlider;
    public Slider rightUtilitySlider;
    public Slider leftUtilitySlider;
    public Slider rightConsumeTimerSlider;
    public Slider leftConsumeTimerSlider;
    public GameObject utilityPipPrefab;
    public GameObject leftUtilityIcon;
    public GameObject rightUtilityIcon;

    private List<Image> rightUtilityPips;
    private List<Image> leftUtilityPips;

    [Header("HUD Ability Icons")]
    public Image RightAbility;
    public Image LeftAbility;
    public Image RightAbilityIcon;
    public Image LeftAbilityIcon;


    [Header("SFX")]
    public string coreCrushSFX;
    public string coreEquipSFX;


    [Header("Pickup Settings")]
    public float pickupRadius;
    public LayerMask whatIsPickupable;
    public TextMeshProUGUI pickupText;

    private List<ManaCorePickup> nearbyCores;
    private ManaCorePickup nearestCore;

    [Header("Weapon Control")]
    public float dashBuffer;
    //public float swapHoldTime;
    public float consumeHoldTime;

    public bool hasTwinWeapons { get; private set; }

    //[HideInInspector]
    public int rightAbilityCharges;
    //[HideInInspector]
    public int leftAbilityCharges;
    //[HideInInspector]
    public float bufferTimer;
    //[HideInInspector]
    //public float swapTimer;

    private bool isEquippingRight;
    private bool isEquippingLeft;
    private float consumeRightTimer;
    private float consumeLeftTimer;
    private PlayerMovement playerMovement;
    private PlayerHealth playerHealth;
    private Rigidbody rb;
    private CoreTypes rWeaponType;
    private CoreTypes lWeaponType;
    private Vector3 camTarget;
    private RaycastHit hit;
    private InputAction rightFireInput;
    private InputAction leftFireInput;
    private InputAction rightUtilityInput;
    private InputAction leftUtilityInput;
    private InputAction rEquipInput;
    private InputAction lEquipInput;
    private Coroutine rightConsumeRoutine;
    private Coroutine leftConsumeRoutine;

    [Header("Animator Controllers")]
    private WeaponAnimatorContainer playerViewRoot;
    [SerializeField]private Animator[] weaponAnimators;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();
        playerHealth = GetComponent<PlayerHealth>();

        EquipToHand(rightWeapon, true);
        EquipToHand(leftWeapon, false);
        FindAnimator(playerMovement);
    }

    private void OnEnable()
    {
        rightFireInput = InputSystem.actions.FindAction("Right Fire");
        leftFireInput = InputSystem.actions.FindAction("Left Fire");
        rightUtilityInput = InputSystem.actions.FindAction("Right Utility");
        leftUtilityInput = InputSystem.actions.FindAction("Left Utility");
        rEquipInput = InputSystem.actions.FindAction("Right Equip");
        lEquipInput = InputSystem.actions.FindAction("Left Equip");


        rightFireInput.performed += OnRightPrimaryStart;
        rightFireInput.canceled += OnRightPrimaryRelease;
        rightUtilityInput.performed += OnRightSecondaryStart;
        rightUtilityInput.canceled += OnRightSecondaryRelease;
        leftFireInput.performed += OnLeftPrimaryStart;
        leftFireInput.canceled += OnLeftPrimaryRelease;
        leftUtilityInput.performed += OnLeftSecondaryStart;
        leftUtilityInput.canceled += OnLeftSecondaryRelease;
        rEquipInput.performed += OnRightEquipStart;
        rEquipInput.canceled += OnRightEquipRelease;
        lEquipInput.performed += OnLeftEquipStart;
        lEquipInput.canceled += OnLeftEquipRelease;
    }
    private void OnDisable()
    {
        rightFireInput.performed -= OnRightPrimaryStart;
        rightFireInput.canceled -= OnRightPrimaryRelease;
        rightUtilityInput.performed -= OnRightSecondaryStart;
        rightUtilityInput.canceled -= OnRightSecondaryRelease;
        leftFireInput.performed -= OnLeftPrimaryStart;
        leftFireInput.canceled -= OnLeftPrimaryRelease;
        leftUtilityInput.performed -= OnLeftSecondaryStart;
        leftUtilityInput.canceled -= OnLeftSecondaryRelease;
        rEquipInput.performed -= OnRightEquipStart;
        rEquipInput.canceled -= OnRightEquipRelease;
        lEquipInput.performed -= OnLeftEquipStart;
        lEquipInput.canceled -= OnLeftEquipRelease;
    }
    private void FixedUpdate()
    {
        CheckForNearbyCores();

        // Gets the velocity of the player to add to the gun's firing
        rightWeapon.playerVelocity = rb.linearVelocity;
        leftWeapon.playerVelocity = rb.linearVelocity;

        // Determines target based on what camera is looking at
        Physics.Raycast(playerCam.transform.position, playerCam.transform.forward, out hit, 200f, targetableLayers);

        if (hit.point == Vector3.zero || hit.distance > 200f)
            hit.point = playerCam.transform.forward * 200f;

        camTarget = hit.point;
        rightWeapon.target = hit.point;
        leftWeapon.target = hit.point;
    }
    private void Update()
    {
        EquipOrConsume();
        ControlTimers();
        DisplayUIChanges();     

        // Draw rays from player guns for debugging direction
        Debug.DrawRay(rightWeapon.projectileSpawnPoint.position, (camTarget - rightWeapon.projectileSpawnPoint.position).normalized * 20f, Color.cyan);
        Debug.DrawRay(leftWeapon.projectileSpawnPoint.position, (camTarget - leftWeapon.projectileSpawnPoint.position).normalized * 20f, Color.cyan);

        Debug.DrawRay(playerCam.transform.position, playerCam.transform.forward * 100f, Color.coral);
    }
    private void ControlTimers()
    {
        // Run the right weapon's cooldown timer
        if (rightAbilityCharges < rightWeapon.displayedMaxCharges)
        {
            if (rightWeapon.Ability.cooldownTimer < rightWeapon.Ability.cooldown)
                rightWeapon.Ability.cooldownTimer += Time.deltaTime;
            else
            {
                GainAbilityCharge(true);
                // If there are still charges to restore, reset the timer
                if (rightAbilityCharges < rightWeapon.displayedMaxCharges)
                    rightWeapon.Ability.cooldownTimer = 0f;
            }
        }
        else
            rightWeapon.Ability.cooldownTimer = 0f;

        // Run the left weapon's cooldown timer
        if (leftAbilityCharges < leftWeapon.displayedMaxCharges)
        {
            if (leftWeapon.Ability.cooldownTimer < leftWeapon.Ability.cooldown)
                leftWeapon.Ability.cooldownTimer += Time.deltaTime;
            else
            {
                GainAbilityCharge(false);
                // If there are still charges to restore, reset the timer
                if (leftAbilityCharges < leftWeapon.displayedMaxCharges)
                    leftWeapon.Ability.cooldownTimer = 0f;
            }
        }
        else
            leftWeapon.Ability.cooldownTimer = 0f;

        // If both weapons are same, countdown buffer timer
        if (hasTwinWeapons)
        {
            if (bufferTimer > 0)
                bufferTimer -= Time.deltaTime;
        }
    }
    private void DisplayUIChanges()
    {
        rightAmmoSlider.value = rightWeapon.currentAmmo;
        rightUtilitySlider.value = rightWeapon.Ability.cooldownTimer / rightWeapon.Ability.cooldown + rightAbilityCharges;
        leftAmmoSlider.value = leftWeapon.currentAmmo;
        leftUtilitySlider.value = leftWeapon.Ability.cooldownTimer / leftWeapon.Ability.cooldown + leftAbilityCharges;
    }
    private void EquipOrConsume()
    {
        bool rightOutOfAmmo = rightWeapon.currentAmmo <= 0 && rightWeapon.coreType != CoreTypes.Empty;
        bool leftOutOfAmmo = leftWeapon.currentAmmo <= 0 && leftWeapon.coreType != CoreTypes.Empty;

        // Run the timers for the Right Equip Button Controls
        if (isEquippingRight)
        {
            // Right hand is empty and we are pressing input to equip
            if (rightWeapon.coreType == CoreTypes.Empty)
            {
                // There is a nearest core in range to pick up
                if (nearestCore != null)
                {
                    EquipNewWeapon(nearestCore.weaponPrefab, true);
                    nearestCore.PickThisUp();
                    isEquippingRight = false;
                }

            }
            // Right hand has a weapon and we are pressing input to consume
            else
            {
                ConsumeRightWeapon();
                weaponAnimators[(int)CharacterAnimators.WisperR].SetBool("Consumption", true);
                weaponAnimators[(int)CharacterAnimators.Arms].SetBool("FW_Consumption.R", true);
            }
        }
        // Consume the weapon still if out of ammo
        else if (rightOutOfAmmo)
        {
            ConsumeRightWeapon();
        }
        // The right input is no longer pressed
        else
        {
            rightConsumeTimerSlider.gameObject.SetActive(false);
            consumeRightTimer = 0f;          
            weaponAnimators[(int)CharacterAnimators.WisperR].SetBool("Consumption", false);
            weaponAnimators[(int)CharacterAnimators.Arms].SetBool("FW_Consumption.R", false);
            weaponAnimators[(int)CharacterAnimators.WisperR].SetTrigger("Consumption_Canceled");
            weaponAnimators[(int)CharacterAnimators.Arms].SetTrigger("FW_Cosumption_Canceled.R");
        }

        // Run the timers for the Left Equip Button Controls
        if (isEquippingLeft)
        {
            // Right hand is empty and we are pressing input to equip
            if (leftWeapon.coreType == CoreTypes.Empty)
            {
                // There is a nearest core in range to pick up
                if (nearestCore != null)
                {
                    EquipNewWeapon(nearestCore.weaponPrefab, false);
                    nearestCore.PickThisUp();
                    isEquippingLeft = false;
                }

            }
            // Right hand has a weapon and we are pressing input to consume
            else
            {
                ConsumeLeftWeapon();
                weaponAnimators[(int)CharacterAnimators.WisperL].SetBool("Consumption", true);
                weaponAnimators[(int)CharacterAnimators.Arms].SetBool("FW_Consumption.L", true);
            }
        }
        // Consume the weapon still if out of ammo
        else if (leftOutOfAmmo)
        {
            ConsumeLeftWeapon();
        }
        // The left input is no longer pressed
        else
        {
            leftConsumeTimerSlider.gameObject.SetActive(false);
            consumeLeftTimer = 0f;
            weaponAnimators[(int)CharacterAnimators.WisperL].SetBool("Consumption", false);
            weaponAnimators[(int)CharacterAnimators.Arms].SetBool("FW_Consumption.L", false);
            weaponAnimators[(int)CharacterAnimators.WisperL].SetTrigger("Consumption_Canceled");
            weaponAnimators[(int)CharacterAnimators.Arms].SetTrigger("FW_Cosumption_Canceled.L");
        }
    }
    private void ConsumeRightWeapon()
    {
        // Count up the consume timer
        if (consumeRightTimer < consumeHoldTime)
        {
            consumeRightTimer += Time.deltaTime;
            // Set the consume slider to be active
            rightConsumeTimerSlider.gameObject.SetActive(true);
            rightConsumeTimerSlider.value = consumeRightTimer;
        }
        // Consume the weapon
        else
        {
            // Plays SFX
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(coreCrushSFX);

            // Heals from the consumption and removes the existing weapon and reticle
            playerHealth.TakeHealing(rightWeapon.GetHealValue());
            Destroy(rightWeapon.reticle.gameObject);
            Destroy(rightWeapon.gameObject);

            // Equips the empty hand in its place
            EquipNewWeapon(emptyHandPrefab, true);

            // Remove the consume slider from screen
            rightConsumeTimerSlider.gameObject.SetActive(false);
            
            weaponAnimators[(int)CharacterAnimators.WisperR].SetTrigger("Consumed");

            // Reset the consume timer
            consumeRightTimer = 0f;
        }
    }
    private void ConsumeLeftWeapon()
    {
        // Count up the consume timer
        if (consumeLeftTimer < consumeHoldTime)
        {
            consumeLeftTimer += Time.deltaTime;
            // Set the consume slider to be active
            leftConsumeTimerSlider.gameObject.SetActive(true);
            leftConsumeTimerSlider.value = consumeLeftTimer;
        }
        // Consume the weapon
        else
        {
            // Plays SFX
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(coreCrushSFX);

            // Heals from the consumption and removes the existing weapon and reticle
            playerHealth.TakeHealing(leftWeapon.GetHealValue());
            Destroy(leftWeapon.reticle.gameObject);
            Destroy(leftWeapon.gameObject);

            // Equips the empty hand in its place
            EquipNewWeapon(emptyHandPrefab, false);

            // Remove the consume slider from screen
            leftConsumeTimerSlider.gameObject.SetActive(false);

            weaponAnimators[(int)CharacterAnimators.WisperL].SetTrigger("Consumed");

            // Reset the consume timer
            consumeLeftTimer = 0f;
        }
    }
    public void EquipToHand(Weapon weapon, bool toRightHand)
    {
        // Equips a selected weapon to the specified hand
        if (toRightHand)
        {
            // Get and set the weapon stats
            rightWeapon = weapon;
            rWeaponType = weapon.coreType;
            rightWeapon.isRightWeapon = true;
            rightAmmoSlider.maxValue = weapon.maxAmmo;
            rightAmmoSlider.value = weapon.currentAmmo;
            rightAmmoSlider.fillRect.GetComponent<Image>().color = weapon.uiColor;

            // Get and set ability stats
            rightWeapon.displayedMaxCharges = rightWeapon.maxAbilityCharges;
            rightAbilityCharges = rightWeapon.maxAbilityCharges;
            rightUtilitySlider.maxValue = rightWeapon.displayedMaxCharges;
            rightUtilitySlider.value = rightWeapon.displayedMaxCharges;
            rightUtilityIcon.GetComponent<Image>().color = weapon.uiColor;
            RightAbility.color = weapon.uiColor;

            // Utility Pips
            rightUtilityPips = new List<Image>();
            for (int i = 1; i < rightWeapon.displayedMaxCharges; i++)
            {
                GameObject pip = Instantiate(utilityPipPrefab, rightUtilityIcon.transform.parent.parent);
                Image pipImg = pip.GetComponent<Image>();
                pipImg.color = weapon.uiColor;
                rightUtilityPips.Add(pipImg);
            }
            float angleBetweenPips = 90f / (rightUtilityPips.Count + 1);
            for (int i = 0; i < rightUtilityPips.Count; i++)
            {
                float angle = angleBetweenPips * (i + 1);
                Vector3 pipDir = Quaternion.Euler(0f, 0f, -angle) * Vector3.left;
                rightUtilityPips[i].transform.localPosition = pipDir.normalized * (130f + (70f * angle / 90f));
            }
        }
        else
        {
            // Get and set the weapon stats
            leftWeapon = weapon;
            lWeaponType = weapon.coreType;
            leftWeapon.isRightWeapon = false;
            leftAmmoSlider.maxValue = weapon.maxAmmo;
            leftAmmoSlider.value = weapon.currentAmmo;
            leftAmmoSlider.fillRect.GetComponent<Image>().color= weapon.uiColor;

            // Get and set ability stats
            leftWeapon.displayedMaxCharges = leftWeapon.maxAbilityCharges;
            leftAbilityCharges = leftWeapon.maxAbilityCharges;
            LeftAbility.color = weapon.uiColor;
            leftUtilitySlider.maxValue = leftWeapon.displayedMaxCharges;
            leftUtilitySlider.value = leftWeapon.displayedMaxCharges;
            leftUtilityIcon.GetComponent<Image>().color = leftWeapon.uiColor;

            // Utility Pips
            leftUtilityPips = new List<Image>();
            for (int i = 1; i < leftWeapon.displayedMaxCharges; i++)
            {
                GameObject pip = Instantiate(utilityPipPrefab, leftUtilityIcon.transform.parent.parent);
                Image pipImg = pip.GetComponent<Image>();
                pipImg.color = weapon.uiColor;
                leftUtilityPips.Add(pipImg);
            }
            float angleBetweenPips = 90f / (leftUtilityPips.Count + 1);
            for (int i = 0; i < leftUtilityPips.Count; i++)
            {
                float angle = angleBetweenPips * (i + 1);
                Vector3 pipDir = Quaternion.Euler(0f, 0f, angle) * Vector3.right;
                RectTransform parentRect = leftUtilityIcon.GetComponent<RectTransform>();
                Vector3 parentOffset = new Vector3(parentRect.rect.width, parentRect.rect.height, 0f);
                leftUtilityPips[i].transform.localPosition = parentOffset + pipDir.normalized * 10f;
            }
        }
        weapon.InitiateReticle(reticleParent, toRightHand);

        // Initializes weapon with important references to player
        weapon.EquipWeapon(playerMovement);
    }
    public void GainAbilityCharge(bool usedRightWeapon)
    {
        if (hasTwinWeapons)
        {
            rightAbilityCharges++;
            leftAbilityCharges++;
        }
        else if (usedRightWeapon)
            rightAbilityCharges++;
        else
            leftAbilityCharges++;
    }
    public void UseAbilityCharge(bool usedRightWeapon)
    {
        if (hasTwinWeapons)
        {
            rightAbilityCharges--;
            leftAbilityCharges--;
        }
        else if (usedRightWeapon)
            rightAbilityCharges--;
        else
            leftAbilityCharges--;
    }
    /// <summary>
    /// Returns the amount of remaining ability charges for that hand's ability
    /// </summary>
    /// <param name="usedRightWeapon">Is this the right weapon?</param>
    /// <returns></returns>
    public int GetAbilityCharges(bool usedRightWeapon)
    {
        return usedRightWeapon ? rightAbilityCharges : leftAbilityCharges;
    }
    // Removed from old controls
    private void SwapWeapons()
    {

        Animator arms = weaponAnimators[(int)CharacterAnimators.Arms];
        Weapon tempRight = rightWeapon;
        Weapon tempLeft = leftWeapon;

        rightWeapon.transform.SetParent(leftHand);
        leftWeapon.transform.SetParent(rightHand);

        rightWeapon.transform.localPosition = Vector3.zero;
        leftWeapon.transform.localPosition = Vector3.zero;

        int tempRightCharges = rightAbilityCharges;
        int tempLeftCharges = leftAbilityCharges;
        rightAbilityCharges = tempLeftCharges;
        leftAbilityCharges = tempRightCharges;

        weaponAnimators[(int)CharacterAnimators.SwordL].SetBool("NotShadow", true);
        weaponAnimators[(int)CharacterAnimators.SwordR].SetBool("NotShadow", true);

        arms.SetBool("WeaponDestroy.L", true);
        arms.SetBool("WeaponDestroy.R", true);

        EquipToHand(tempRight, false);
        EquipToHand(tempLeft, true);

        rightWeapon.currentAmmo = tempLeft.currentAmmo;
        leftWeapon.currentAmmo = tempRight.currentAmmo;

        if (tempRight.isFiring && tempLeft.isFiring)
        {
            rightWeapon.PrimaryBegin();
            leftWeapon.PrimaryBegin();
        } 
        else if (tempRight.isFiring)
        {
            rightWeapon.PrimaryRelease();
            leftWeapon.PrimaryBegin();
        }
        else if (tempLeft.isFiring)
        {
            rightWeapon.PrimaryBegin();
            leftWeapon.PrimaryRelease();
        }
    }
    /// <summary>
    /// Instantiates the new weapon and sets its transform position, then equips it
    /// </summary>
    /// <param name="newWeapon">The prefab of the weapon to spawn</param>
    /// <param name="isRightWeapon">Is this going into right hand or left</param>
    private void EquipNewWeapon(GameObject newWeapon, bool isRightWeapon)
    {
        Transform hand;
        if (isRightWeapon)
        {
            hand = rightHand;
            // Removes the empty hand object
            Destroy(rightWeapon.gameObject);
            weaponAnimators[(int)CharacterAnimators.SwordR].SetTrigger("NotShadow");
            weaponAnimators[(int)CharacterAnimators.WisperR].SetBool("IsFire", false);
            weaponAnimators[(int)CharacterAnimators.Arms].SetBool("WeaponDestroy.R", true);
        }

        else
        {
            hand = leftHand;
            // Removes the empty hand object
            Destroy(leftWeapon.gameObject);
            weaponAnimators[(int)CharacterAnimators.SwordL].SetTrigger("NotShadow");
            weaponAnimators[(int)CharacterAnimators.WisperL].SetBool("IsFire", false);
            weaponAnimators[(int)CharacterAnimators.Arms].SetBool("WeaponDestroy.L", true);

        }
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(coreEquipSFX);
        // Creates the new weapon and then equips it to hand
        GameObject newObj = Instantiate(newWeapon, hand);
        Weapon weapon = newObj.GetComponent<Weapon>();
        EquipToHand(weapon, isRightWeapon);
        weapon.currentAmmo = weapon.maxAmmo;
        
    }
    private void CheckForNearbyCores()
    {
        // Collects an array of all nearby colliders with the pickupable layermask and stores them in a list
        Collider[] colliders = Physics.OverlapSphere(transform.position, pickupRadius, whatIsPickupable);
        nearbyCores = new List<ManaCorePickup>();
        foreach (Collider collider in colliders)
        {
            nearbyCores.Add(collider.gameObject.GetComponentInParent<ManaCorePickup>());
        }

        // Checks for which core in range is the closest
        foreach (ManaCorePickup c in nearbyCores)
        {
            if (nearestCore != null)
            {
                if (Vector3.Distance(transform.position, c.transform.position) < Vector3.Distance(transform.position, nearestCore.transform.position))
                    nearestCore = c;
            }
            else
                nearestCore = c;
        }

        // Ensures that if there are no cores in range, we are not storing a core that left range
        if (nearbyCores.Count < 1)
        {
            nearestCore = null;
            pickupText.text = "";
        }
        //Otherwise, display a prompt to pickup the item
        else
        {
            pickupText.text = "Hold 'E' or 'Q' to pickup " + nearestCore.element.ToString() + " weapon.";
        }
    }

    private void OnRightPrimaryStart(InputAction.CallbackContext context) => rightWeapon.PrimaryBegin();
    private void OnRightPrimaryRelease(InputAction.CallbackContext context) => rightWeapon.PrimaryRelease();
    private void OnRightSecondaryStart(InputAction.CallbackContext context) => rightWeapon.SecondaryBegin();
    private void OnRightSecondaryRelease(InputAction.CallbackContext context) => rightWeapon.SecondaryRelease();
    private void OnLeftPrimaryStart(InputAction.CallbackContext context) => leftWeapon.PrimaryBegin();
    private void OnLeftPrimaryRelease(InputAction.CallbackContext context) => leftWeapon.PrimaryRelease();
    private void OnLeftSecondaryStart(InputAction.CallbackContext context) => leftWeapon.SecondaryBegin();
    private void OnLeftSecondaryRelease(InputAction.CallbackContext context) => leftWeapon.SecondaryRelease();
    private void OnRightEquipStart(InputAction.CallbackContext context) => isEquippingRight = true;
    private void OnRightEquipRelease(InputAction.CallbackContext context) => isEquippingRight = false;
    private void OnLeftEquipStart(InputAction.CallbackContext context) => isEquippingLeft = true;
    private void OnLeftEquipRelease(InputAction.CallbackContext context) => isEquippingLeft = false;

    private void OnDrawGizmos()
    {
        if (nearestCore != null)
            Gizmos.color = Color.aquamarine;
        else
            Gizmos.color = Color.rebeccaPurple;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }

    protected void FindAnimator(PlayerMovement pm)
    {

        playerViewRoot = pm.transform.parent.GetComponentInChildren<WeaponAnimatorContainer>();

        if (playerViewRoot != null)
        {
            weaponAnimators = playerViewRoot.GetAnimators(); // get array of all animators assigned to the player root
            // use CharacterAnimators enum to get array indexes!!!
            return;
        }
        else
        {
            Debug.Log("View Root error");
            return;
        }
    }
}
