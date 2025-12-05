using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    public float moveSpeed = 5f;
    public float rotateSpeed = 5f;
    public Camera activeCamera;
    public Transform lookAt;
    public Transform goTo;
    public Vector3 goToOffset = new();
    public Vector3 lookAtOffset = new();

    [Header("Pivots and LookAts")]
    public Transform CenterPivot;
    public Transform EnemyCenterLookAt;
    public Transform PlayerCenterLookAt;
    public Transform PlayerTurnPivot;
    public Transform PlayerTurnLookAt;
    public Transform EnemyTurnPivot;
    public Transform EnemyTurnLookAt;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (lookAt)
        {
            Vector3 direction = lookAt.position + lookAtOffset - activeCamera.transform.position;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            activeCamera.transform.rotation = Quaternion.Slerp(
                activeCamera.transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );
        }
        if (goTo)
        {
            Vector3 targetPosition = goTo.transform.position + goToOffset;

            activeCamera.transform.position = Vector3.Lerp(
                activeCamera.transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );
        }
    }

    public void SetPosition(
        Transform goTo,
        Transform lookAt,
        Vector3 goToOffset = new(),
        Vector3 lookAtOffset = new()
    )
    {
        this.goTo = goTo;
        this.lookAt = lookAt;
        this.goToOffset = goToOffset;
        this.lookAtOffset = lookAtOffset;
    }
}
