using UnityEngine;
using Unity.Netcode;

public class Gun : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;
    public GunVisual gunVisual;
    public WeaponData weaponData;
    public AmmoUI ammoUI;

    [Header("Weapon Type")]
    public bool isSniper;

    [Header("UI References")]
    public GameObject crosshair;

    [Header("Camera")]
    public Camera fpsCam;

    [Header("Effects & Sound")]
    public AudioSource gunSound;
    public AudioSource emptySound;
    public AudioSource reloadSound;
    float nextEmptySoundTime = 0f;
    public float emptySoundDelay = 0.5f;

    [Header("Visual Effects")]
    //public GameObject tracerPrefab;
    public Transform muzzleFlashPoint;
    public GameObject muzzleFlashPrefab;

    [Header("Hit Effects")]
    public GameObject fleshHitEffect;
    public GameObject headHitEffect;
    public GameObject generalHitEffect;

    public float bloodEffectLifetime = 2f;

    [Header("Aim Settings")]
    public GameObject scopeOverlay;
    public bool isAiming = false;
    public float aimSpeed = 10f;
    public float normalFOV = 60f;
    public float aimFOV = 40f;

    [Header("Aim Recoil Settings")]
    [Range(0.1f, 1f)]
    public float aimRecoilMultiplier = 0.5f;

    [Header("Gun Stats")]
    public float damage;
    public float range;
    public float fireRate;
    public float recoilAmount;
    private float nextTimeToFire = 0f;

    [Header("Firing Settings")]
    public bool isAutomatic; // فعل هذا الخيار للـ AK-47 فقط
    private float nextFireTime = 0f; // مؤقت داخلي

    [Header("Ammo")]
    public int currentAmmo;
    public int reserveAmmo;
    public float reloadTime = 1.5f;
    private bool isReloading = false;

    private Animator armsAnim;
    private static readonly int ReloadHash = Animator.StringToHash("Reload");

    private Coroutine scopeCoroutine;

    void Start()
    {
        armsAnim = GetComponentInChildren<Animator>();

        if (fpsCam == null) fpsCam = Camera.main;
        if (playerMovement == null) playerMovement = GetComponentInParent<PlayerMovement>();
        if (gunVisual == null) gunVisual = GetComponentInChildren<GunVisual>();
        if (ammoUI == null) ammoUI = Object.FindFirstObjectByType<AmmoUI>();
        

        if (weaponData != null)
        {
            damage = weaponData.damage;
            fireRate = weaponData.fireRate;
            range = weaponData.range;
            recoilAmount = weaponData.recoilAmount;
            currentAmmo = weaponData.magazineSize;
            reserveAmmo = weaponData.maxAmmo;
        }

        if (ammoUI != null)
        {
            ammoUI.SetWeaponIcon(weaponData.weaponIcon);
            UpdateAmmoUI();
        }

        if (crosshair == null)
        {
            // نبحث عن GameObject باسم "CrosshairImage"
            GameObject foundCrosshair = GameObject.Find("CrosshairImage");
            if (foundCrosshair != null)
            {
                crosshair = foundCrosshair;
            }
            else
            {
                Debug.LogWarning("Cann't find crosshair");
            }
        }

        if (scopeOverlay == null)
        {
            // نبحث عن الـ Canvas أولاً (تأكد أن اسمه Canvas في المشهد)
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                // نبحث عن SniperScope داخل الـ Canvas حتى لو كان مخفياً
                Transform scopeTransform = canvas.transform.Find("SniperScope");
                if (scopeTransform != null)
                    scopeOverlay = scopeTransform.gameObject;
            }
        }
    }

    void Update()
    {
        HandleAimInput();

        if (isReloading) return;

        // نظام الإطلاق الموحد
        if (isAutomatic)
        {
            // للإطلاق المستمر (الرشاش)
            if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + fireRate;
                Shoot();
            }
        }
        else
        {
            // للأسلحة العادية (مسدس، قناص)
            if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
            {
                // ملاحظة: يفضل استخدام نفس نظام الـ fireRate لتوحيد الحسابات
                nextTimeToFire = Time.time + 1f / fireRate;
                Shoot();
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            TryReload();
        }
    }

    void HandleAimInput()
    {
        if (Input.GetButtonDown("Fire2"))
        {
            isAiming = !isAiming;
            // إرسال الحالة لسكريبت الـ Visual
            if (gunVisual != null) gunVisual.isAiming = isAiming;
            // ✅ التعديل الجديد: إخفاء أو إظهار الـ Crosshair
            // إخفاء الـ Crosshair (لكل الأسلحة)
            if (crosshair != null) crosshair.SetActive(!isAiming);

            if (isSniper && scopeOverlay != null)
            {
                if (isAiming)
                {
                    // تأخير الظهور عند الدخول
                    Invoke("ToggleScope", 0.15f);
                }
                else
                {
                    // عند الخروج: نلغي الـ Invoke ونخفي السكوب فوراً
                    CancelInvoke("ToggleScope");
                    scopeOverlay.SetActive(false);

                    // إعادة إظهار الموديل فوراً
                    Transform modelTransform = gunVisual.transform.Find("Model");
                    if (modelTransform != null) modelTransform.gameObject.SetActive(true);
                }

            }
        }

        // تحديث FOV الكاميرا هنا (لأنها مرتبطة بالـ Camera وليس السلاح)
        float targetFOV = isAiming ? aimFOV : normalFOV;
        fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, targetFOV, Time.deltaTime * aimSpeed);
    }

    void ToggleScope()
    {
        if (scopeOverlay != null)
            scopeOverlay.SetActive(isAiming);

        // ✅ الحل: أخفِ الموديل فقط ليبقى السكريبت يعمل
        if (isSniper && gunVisual != null)
        {
            // نبحث عن الـ Model داخل السلاح (تأكد من الاسم في الـ Hierarchy)
            Transform modelTransform = gunVisual.transform.Find("Model");
            if (modelTransform != null)
            {
                modelTransform.gameObject.SetActive(!isAiming);
            }
        }
    }

    void OnDisable()
    {
        // 1. إخفاء صورة القناص فوراً
        if (isSniper && scopeOverlay != null)
        {
            scopeOverlay.SetActive(false);
        }

        // 2. إظهار الـ Crosshair العادي (للسلاح القادم)
        if (crosshair != null)
        {
            crosshair.SetActive(true);
        }

        // 3. إعادة الـ FOV لوضعه الطبيعي (حتى لا يبدأ السلاح القادم وهو مزوم)
        if (fpsCam != null)
        {
            fpsCam.fieldOfView = normalFOV;
        }

        // 4. تأكد أن الموديل يظهر مجدداً إذا كان مخفياً
        if (isSniper && gunVisual != null)
        {
            Transform modelTransform = gunVisual.transform.Find("Model");
            if (modelTransform != null) modelTransform.gameObject.SetActive(true);
        }

        // 5. إلغاء أي Invoke معلق (مثل ToggleScope) لتجنب الأخطاء
        CancelInvoke();

        // 6. تصفير حالة الايم
        isAiming = false;
    }

    void Shoot()
    {
        // 1. التحقق من الذخيرة
        if (currentAmmo <= 0)
        {
            PlayEmptySound();
            return;
        }

        currentAmmo--;
        UpdateAmmoUI();

        // 2. تشغيل صوت الإطلاق
        if (gunSound != null && gunSound.clip != null)
        {
            gunSound.PlayOneShot(gunSound.clip);
        }

        // 3. تشغيل الـ Muzzle Flash (وميض الفوهة)
        if (muzzleFlashPrefab != null && muzzleFlashPoint != null)
        {
            // نقوم بجعل الـ flash ابناً لـ muzzleFlashPoint مباشرة عند الإنشاء
            GameObject flash = Instantiate(muzzleFlashPrefab, muzzleFlashPoint);

            // تأكد أن موقعه محلياً هو صفر ليكون في نفس مكان النقطة بالضبط
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;

            Destroy(flash, 0.1f); // زدنا الوقت قليلاً ليظهر بوضوح
        }

        RaycastHit hit;
        // نقطة الهدف الافتراضية إذا لم تصب الرصاصة شيئاً
        Vector3 targetPoint = fpsCam.transform.position + fpsCam.transform.forward * range;

        // إطلاق الشعاع (Raycast) من مركز الكاميرا
        Ray ray = fpsCam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));

        if (Physics.Raycast(ray, out hit, range))
        {
            targetPoint = hit.point;

            // 4. تحديد تأثير الارتطام المناسب
bool isEnemyHit =
    hit.collider.CompareTag("Enemy") ||
    hit.collider.CompareTag("EnemyHead");

bool isHeadshot = hit.collider.CompareTag("EnemyHead");

GameObject effectToSpawn = generalHitEffect;

if (isEnemyHit)
{
    effectToSpawn = isHeadshot && headHitEffect != null
        ? headHitEffect
        : fleshHitEffect;
}

if (effectToSpawn != null)
{
    Vector3 spawnPos = hit.point + hit.normal * 0.02f;

    // اتجاه خروج الدم عكس اتجاه اصطدام الرصاصة
    Quaternion effectRotation = Quaternion.LookRotation(hit.normal);

    GameObject impact = Instantiate(
        effectToSpawn,
        spawnPos,
        effectRotation
    );

    Destroy(impact, bloodEffectLifetime);
}

            // 5. منطق الإصابة والـ Headshot
            EnemyHealth enemy = hit.transform.GetComponentInParent<EnemyHealth>();
if (enemy != null)
{
    bool head = hit.collider.CompareTag("EnemyHead");
    NetworkObject no = enemy.GetComponentInParent<NetworkObject>();
    if (no != null && PlayerNetwork.Local != null)
        PlayerNetwork.Local.DealDamage(no, damage, head);
}
            
        }

        // 6. تشغيل الـ Bullet Tracer (خط الرصاص)
        // if (tracerPrefab != null && muzzleFlashPoint != null)
        {
            //    GameObject tracer = Instantiate(tracerPrefab, muzzleFlashPoint.position, Quaternion.identity);
            //  Tracer tracerScript = tracer.GetComponent<Tracer>();
            //  if (tracerScript != null)
            {
                //      tracerScript.SetPositions(muzzleFlashPoint.position, targetPoint);
            }
        }

        // 7. حساب الارتداد (Recoil) والاهتزاز العادي
        float visualMult = isAiming ? aimRecoilMultiplier : 1f;
        if (gunVisual != null) gunVisual.PlayRecoil(visualMult);

        float finalRecoil = isAiming ? (recoilAmount * aimRecoilMultiplier) : recoilAmount;
        if (playerMovement != null)
        {
            playerMovement.AddRecoil(finalRecoil, Random.Range(-finalRecoil / 2f, finalRecoil / 2f));
        }

        

        // اهتزاز الكاميرا العادي عند كل طلقة
        // if (cameraShake != null) StartCoroutine(cameraShake.Shake(0.05f, 0.03f));
    }

    // Adds reserve ammo to the currently equipped weapon.
    public bool AddReserveAmmo(int amount)
    {
        if (amount <= 0 || weaponData == null)
            return false;

        reserveAmmo += amount;
        UpdateAmmoUI();
        return true;
    }

    void TryReload()
    {
        if (isReloading || reserveAmmo <= 0 || currentAmmo == weaponData.magazineSize) return;
        StartCoroutine(Reload());
    }

    System.Collections.IEnumerator Reload()
{
    isReloading = true;

    if (armsAnim != null)
    {
        armsAnim.SetTrigger(ReloadHash);
        if (reloadSound != null) reloadSound.Play();
        yield return new WaitForSeconds(reloadTime);
    }
    else
    {
        // نفس الكود القديم (نزول السلاح) لسلاح بلا يدين، مثل الشوتغن
        Vector3 startPos = gunVisual.transform.localPosition;
        Vector3 hidePos = startPos + new Vector3(0, -1f, 0);
        float elapsed = 0, duration = 0.3f;
        while (elapsed < duration)
        {
            gunVisual.transform.localPosition = Vector3.Lerp(startPos, hidePos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (reloadSound != null) reloadSound.Play();
        yield return new WaitForSeconds(Mathf.Max(0f, reloadTime - 0.6f));
        elapsed = 0;
        while (elapsed < duration)
        {
            gunVisual.transform.localPosition = Vector3.Lerp(hidePos, startPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        gunVisual.transform.localPosition = startPos;
    }

    int neededAmmo = weaponData.magazineSize - currentAmmo;
    if (reserveAmmo >= neededAmmo) { currentAmmo += neededAmmo; reserveAmmo -= neededAmmo; }
    else { currentAmmo += reserveAmmo; reserveAmmo = 0; }

    isReloading = false;
    UpdateAmmoUI();
}

    void PlayEmptySound()
    {
        if (emptySound != null && Time.time >= nextEmptySoundTime)
        {
            emptySound.Play();
            nextEmptySoundTime = Time.time + emptySoundDelay;
        }
    }

    void UpdateAmmoUI()
    {
        if (ammoUI == null)
            return;

        ammoUI.UpdateAmmo(currentAmmo, reserveAmmo);
        ammoUI.ammoText.color = currentAmmo <= 0 ? Color.red : Color.white;
    }
}