using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 20f;
    private float horizontal;
    private float vertical;
    private float rotationSpeed = 100f;
    private float mouseHorizontal;
    private float mouseSensitivity = 200f;
    public GameManager gm;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        mouseHorizontal = Input.GetAxis("Mouse X");

        transform.Translate(Vector3.forward * vertical * speed * Time.deltaTime);
        transform.Rotate(Vector3.up * horizontal * rotationSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * mouseHorizontal * mouseSensitivity * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ghost"))
        {
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("Finish"))
        {
            Debug.Log("Game Over");
            gm.GameOver();
        }
        else if (other.gameObject.CompareTag("Win"))
        {
            Debug.Log("Win Game");
            gm.WinScreen();
        }
    }
}
