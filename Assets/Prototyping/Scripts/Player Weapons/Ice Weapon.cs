using System.Collections;
using UnityEngine;

public class IceWeapon : Weapon
{
    [Header("Ice Weapon Properties")]
    public float fireRate;
    public float rechargeTime;
    public float maxChargeDamage;
    public float maxChargeScaleMulti;
    public float maxChargeAmmoPerShot;
    public float maxChargeBloomMulti;

    [Header("Platform Spawning")]
    public float minAbilityHoldTime;
    public float maxDistanceToSpawnPlatform;
    [Tooltip("The multiplier into the player's horizontal velocity to slow them down when spawning a platform beneath them.")]
    public float speedReduction;
    public LayerMask spawnableLayers;

    private IcePlatform icePlatform;
    private Coroutine shootRoutine;
    private Coroutine rechargeRoutine;
    private Coroutine holdUtilityRoutine;
    private float shootCD;
    private float chargeTimer;
    private Projectile mountedProjectile;
    private bool isPressingUtility;
    private bool isHoldingUtility;

    [Header("Animator")]
    private string side;
    private Animator weaponSide;
    private Animator coreSide;
    private Animator arms;

    public override void EquipWeapon(PlayerMovement p)
    {
        base.EquipWeapon(p);

        side = isRightWeapon ? "R" : "L";

        arms = weaponAnimators[(int)CharacterAnimators.Arms];
        
        if (isRightWeapon)
        {
            weaponSide = weaponAnimators[(int)CharacterAnimators.IceR];
            coreSide = weaponAnimators[(int)CharacterAnimators.CoreR];
        } else
        {
            weaponSide = weaponAnimators[(int)CharacterAnimators.IceL];
            coreSide = weaponAnimators[(int)CharacterAnimators.CoreL];
        }

        arms.SetBool($"IsShadow.{side}",false);
        arms.SetBool($"IsFire.{side}",false);

        weaponSide.SetTrigger("Equip");
        weaponSide.SetBool("IsIce", true);
        coreSide.SetTrigger("IsIce");
        arms.SetBool($"IsIce.{side}",true);
        arms.SetBool($"WeaponDestroy.{side}", false);
        arms.SetTrigger($"IW_Equip.{side}");    

        shootCD = 1f / fireRate;
        icePlatform = GetComponent<IcePlatform>();
        icePlatform.Setup(p);

        MountNewProjectile();
    }
    private void LateUpdate()
    {
        if (mountedProjectile != null) 
            if (!mountedProjectile.hasFired)
            {
                mountedProjectile.transform.position = projectileSpawnPoint.position;
                mountedProjectile.transform.rotation = projectileSpawnPoint.rotation;
            }
    }
    private IEnumerator Shoot()
    {

        while (isFiring)
        {
            // If statement prevents shooting while not in shootable state without ending the routine
            // This allows player to continue holding button to begin shooting when entering a shootable state
            if (PlayerCanShoot())
            {
                // Stop charging the projectile
                if (rechargeRoutine != null) 
                { 
                    StopCoroutine(rechargeRoutine);
                    rechargeRoutine = null;
                }

                weaponSide.SetTrigger("Shoot");
                arms.SetTrigger($"IW_Shoot.{side}");

                // Remove the parent of the projectile - we no longer need to carry it around
                mountedProjectile.transform.SetParent(null);

                // Get direction of shot, applying bloom
                Quaternion rotation = Quaternion.LookRotation(target - projectileSpawnPoint.position, Vector3.up);
                float spreadDeg = GetCurrentSpreadDegrees();
                rotation = GetSpreadRotation(spreadDeg) * rotation;

                // Aims the projectile and fires it off
                mountedProjectile.transform.rotation = rotation;
                mountedProjectile.ToggleFireOn(true);
                mountedProjectile.origin = transform.position;

                // Removes the projectile from the weapon's control
                mountedProjectile = null;

                // Adjust weapon bloom
                BloomOnShotFired(Mathf.Lerp(1.0f, maxChargeBloomMulti, (chargeTimer - shootCD) / (rechargeTime - shootCD)));

                // Adjust ammo based on charge of shot and check if there is enough to keep shooting
                currentAmmo -= Mathf.Lerp(ammoPerShot, maxChargeAmmoPerShot, (chargeTimer - shootCD) / (rechargeTime - shootCD));
                if (currentAmmo <= 0f)
                    isFiring = false;
                else
                    MountNewProjectile();

                yield return new WaitForSeconds(shootCD);
                yield return new WaitForFixedUpdate();
            }
        }

        shootRoutine = null;
    }
    private void MountNewProjectile()
    {
        // Instantiates the new projectile and makes it a child of the weapon
        GameObject shot = Instantiate(projectile, projectileSpawnPoint.transform.position, projectileSpawnPoint.transform.rotation);

        mountedProjectile = shot.GetComponent<Projectile>();
        // Stops the projectile from moving or acting on lifetime properties
        mountedProjectile.ToggleFireOn(false);

        // Begin charging the new projectile
        rechargeRoutine ??= StartCoroutine(Recharge());
    }
    private IEnumerator Recharge()
    {
        chargeTimer = 0f;
        Vector3 startingScale = mountedProjectile.transform.localScale;
        float startingDmg = mountedProjectile.damage;
        mountedProjectile.transform.localScale = Vector3.zero;

        while (chargeTimer < rechargeTime && mountedProjectile != null)
        {
            // Initiates a new projectile
            if (chargeTimer < shootCD)
            {
                // Grows the new projectile to starting size over the cooldown time between shots
                mountedProjectile.transform.localScale = Vector3.Lerp(Vector3.zero, startingScale, chargeTimer / shootCD);
            }
            // Charges the projectile while not firing
            else
            {
                // Calculates the interpolation time, minus the minimum cooldown time per shot at autofire
                float i = (chargeTimer - shootCD) / (rechargeTime - shootCD);

                // Adjusts scale based on charge time
                mountedProjectile.transform.localScale = Vector3.Lerp(startingScale, startingScale * maxChargeScaleMulti, i);

                // Adjusts damage based on charge time
                mountedProjectile.damage = Mathf.Lerp(startingDmg, maxChargeDamage, i);
            }
            chargeTimer += Time.deltaTime;
            yield return null;
        }
        // Projectile has fully charged
        mountedProjectile.transform.localScale = startingScale * maxChargeScaleMulti;
        mountedProjectile.damage = maxChargeDamage;

        rechargeRoutine = null;
    }
    private IEnumerator HeldUtility()
    {
        float timer = 0f;
        while (isPressingUtility && timer < minAbilityHoldTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        isHoldingUtility = true;

        while (isHoldingUtility)
        {
            Debug.DrawLine(projectileSpawnPoint.position, projectileSpawnPoint.position + projectileSpawnPoint.forward * maxDistanceToSpawnPlatform, Color.azure);
            yield return null;
        }
    }
    private void SummonIcePlatform()
    {
        Vector3 spawnpoint = playerMovement.transform.position + new Vector3(0f, -playerMovement.playerHeight, 0f);
        Vector3 upwards = Vector3.up;

        // Spawn the platform where the player is looking
        if (isHoldingUtility)
        {
            if (Physics.Raycast(projectileSpawnPoint.position, projectileSpawnPoint.forward, out RaycastHit hitInfo, maxDistanceToSpawnPlatform, spawnableLayers))
            {
                spawnpoint = hitInfo.point;
                upwards = hitInfo.normal;
                icePlatform.SpawnPlatform(spawnpoint, upwards);
            }
        }
        // Spawn the platform at the player's feet if there is ground close enough beneath them
        else if (Physics.Raycast(playerMovement.transform.position, Vector3.down, out RaycastHit hitInfo, playerMovement.playerHeight * 3f, spawnableLayers))
        {
            spawnpoint = hitInfo.point;
            upwards = Vector3.up;
            icePlatform.SpawnPlatform(spawnpoint, upwards);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * speedReduction, rb.linearVelocity.y, rb.linearVelocity.z * speedReduction);
        }
        // Spawn the floating version of the platform under the player
        else
        {
            icePlatform.SpawnPlatform(spawnpoint, upwards, true);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * speedReduction, rb.linearVelocity.y, rb.linearVelocity.z * speedReduction);
        }

        isPressingUtility = false;
        isHoldingUtility = false;

        if (holdUtilityRoutine != null)
        {
            StopCoroutine(holdUtilityRoutine);
            holdUtilityRoutine = null;
        }
    }
    private void OnDestroy()
    {
        if (mountedProjectile != null) Destroy(mountedProjectile.gameObject);
    }
    public override void PrimaryBegin()
    {
        if (currentAmmo > 0f && PlayerCanShoot())
            isFiring = true;

        shootRoutine ??= StartCoroutine(Shoot());
    }
    public override void PrimaryRelease()
    {
        isFiring = false;
    }
    public override void SecondaryBegin()
    {
        isPressingUtility = true;
        holdUtilityRoutine ??= StartCoroutine(HeldUtility());
    }
    public override void SecondaryRelease()
    {
        SummonIcePlatform();
        weaponSide.SetTrigger("Utility");
        arms.SetTrigger($"IW_Utility.{side}");
    }
}
