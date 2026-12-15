using UnityEngine;

public class WeaponClippingFix : MonoBehaviour
{
    public Transform weaponHolder;
    public float checkDistance = 1f;
    public float pushBackAmount = 0.5f;
    public float smoothSpeed = 10f;

    private Vector3 originalPos;

    void Start()
    {
        originalPos = weaponHolder.localPosition;
    }

    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        Vector3 targetPos = originalPos;

        if (Physics.Raycast(ray, out hit, checkDistance))
        {
            float distance = hit.distance;
            float push = (checkDistance - distance) / checkDistance;

            targetPos = originalPos - new Vector3(0, 0, push * pushBackAmount);
        }

        weaponHolder.localPosition = Vector3.Lerp(
            weaponHolder.localPosition,
            targetPos,
            Time.deltaTime * smoothSpeed
        );
    }
}