using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPerson : MonoBehaviour
{
    public float movementSpeed;
    public CharacterController controller;
    public Transform centerPos;
    public Transform camera;
    public float jumpPower;
    public float mouseSensitivity;
    public Transform player; 
    float mouseY = 0;
    float mouseX = 0;
    // Start is called before the first frame update
    void Start(){
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        mouseX += Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Mathf.Clamp(mouseY + Input.GetAxis("Mouse Y") * mouseSensitivity, -85, 80);
        // centerPos.localRotation = Quaternion.Euler(mouseY, mouseX, 0);
        // centerPos.position = player.position;
        Vector3 cameraDirection = player.position - new Vector3(camera.position.x, player.position.y, camera.position.z);
        player.forward = cameraDirection.normalized;
        Vector3 lookOrientation = player.right * Input.GetAxisRaw ("Horizontal") + player.forward * Input.GetAxisRaw ("Vertical");

        if (lookOrientation != Vector3.zero){
            player.rotation = Quaternion.LookRotation(lookOrientation);
        }

        if (new Vector3(Input.GetAxisRaw ("Horizontal"), 0, Input.GetAxisRaw ("Vertical")).magnitude > 0){
            controller.Move(lookOrientation.normalized * Time.deltaTime * movementSpeed);
        }
        
    }

    
}
