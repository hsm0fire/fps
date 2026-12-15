using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSway : MonoBehaviour
{

    [SerializeField] private float smooth;
    [SerializeField] private float swayMutiplier;

    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * swayMutiplier;
        float mouseY = Input.GetAxisRaw("Mouse Y") * swayMutiplier;

        Quaternion rotationX = Quaternion.AngleAxis(-mouseY, Vector3.right);
        Quaternion rotationY = Quaternion.AngleAxis(mouseX, Vector3.up);

        Quaternion targetRotation = rotationX * rotationY;

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smooth * Time.deltaTime);
    }
}
