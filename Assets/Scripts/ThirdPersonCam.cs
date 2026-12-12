using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class ThirdPersonCam : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform player;
    public Transform playerObj;
    public Rigidbody rb;
    public float rotationSpeed;

    private void OnEnable()
    {
        PlayerInputReader.Instance.LookHoldStarted += LockCursor;
        PlayerInputReader.Instance.LookHoldCanceled += UnlockCursor;
    }


    private void Start()
    {
        UnlockCursor();
    }
    private void UnlockCursor()
    {
       Cursor.lockState = CursorLockMode.None;
       Cursor.visible = true;
    }

    private void LockCursor()
    {
       Cursor.lockState = CursorLockMode.Locked;
       Cursor.visible = false;
    }
    private void Update(){
        //rotate orientation
        Vector3 viewDir = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);
        orientation.forward = viewDir.normalized;

        //rotate player object
        Vector2 move = PlayerInputReader.Instance.Move;
        Vector3 inputDir = orientation.forward * move.y + orientation.right * move.x;

        if(inputDir != Vector3.zero) playerObj.forward = Vector3.Slerp(playerObj.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
    }

}
