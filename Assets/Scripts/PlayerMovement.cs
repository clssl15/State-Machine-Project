using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float mouseSensitivity = 200f;

    [Header("References")]
    public Transform cameraTransform;
    public Animator playerAnimation;

    private float xRotation = 0f;
    private float mouseX, mouseY;

    void Update()
    {
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 moveDir = (transform.right * h) + (transform.forward * v);

        if (moveDir.magnitude > 1f) moveDir.Normalize();

        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // 애니메이션 처리 로직
        if (moveDir.magnitude >= 0.1f)
            playerAnimation.SetBool("isWalk", true);
        else
            playerAnimation.SetBool("isWalk", false);
    }

    void LateUpdate()
    {
        // 상하 회전 (카메라)
        //xRotation -= mouseY;
        //xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        //cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 좌우 회전 (몸통)
        //transform.Rotate(Vector3.up * mouseX);
    }
}
