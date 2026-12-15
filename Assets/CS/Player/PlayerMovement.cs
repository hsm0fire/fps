using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform playerCamera;

    float xRotation = 0f;

    [Header("Gravity")]
    float gravity = -9.8f;
    Vector3 velocity;

    CharacterController controller;

    [Header("Recoil")]
    float recoilX = 0f;
    float recoilY = 0f;
    public float recoilReturnSpeed = 6f;

    [Header("Jumping")]
    public float jumpHeight = 2f;      // ارتفاع القفزة
    public Transform groundCheck;     // Object صغير نضعه عند قدم اللاعب
    public float jumpGravity = -19.62f;    // الجاذبية (جعلناها أقوى من الواقع ليكون السقوط أسرع وأمتع)
    public float groundDistance = 0.4f; // قطر دائرة التحقق من الأرض
    public LayerMask groundMask;      // الطبقة التي تمثل الأرض (Default غالباً)

    bool isGrounded;  // هل اللاعب على الأرض حالياً؟

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. التحقق من ملامسة الأرض
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        // 2. إذا كان على الأرض، نصفر السرعة العمودية (مع قيمة بسيطة للضغط للأسفل)
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        ApplyGravity();
        Move();
        Look();

        // 3.منطق القفز
    if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // معادلة الفيزياء للقفز: Velocity = sqrt(jumpHeight * -2 * gravity)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * jumpGravity);
        }

        // 4. تطبيق الجاذبية باستمرار
        velocity.y += jumpGravity * Time.deltaTime;

        // 5. تحريك اللاعب بناءً على السرعة العمودية
        // نستخدم controller.Move مرة أخرى للسرعة العمودية
        controller.Move(velocity * Time.deltaTime);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 🎯 حركة طبيعية
        xRotation -= mouseY;

        // 💥 إضافة الريكويل
        xRotation -= recoilX;

        // 🔒 تحديد زاوية الكاميرا
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // 🎥 تطبيق الدوران
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 🎯 دوران اللاعب + recoil أفقي
        transform.Rotate(Vector3.up * (mouseX + recoilY));

        // 🔥 رجوع الريكويل تدريجيًا
        recoilX = Mathf.Lerp(recoilX, 0f, Time.deltaTime * recoilReturnSpeed);
        recoilY = Mathf.Lerp(recoilY, 0f, Time.deltaTime * recoilReturnSpeed);
    }

    // 🎯 يستدعيه Gun
    public void AddRecoil(float x, float y)
    {
        recoilX += x;
        recoilY += y;
    }
}