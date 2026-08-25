using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Players : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 moveInput;
    public float moveSpeed = 70f;
    [SerializeField] private List<GameObject> players = new List<GameObject>();

    // Update is called once per frame

    private void FixedUpdate()
    {
        if (players[0].GetComponent<Rigidbody>() != null || players[1].GetComponent<Rigidbody>() != null)
        {
            if (Input.GetKey("w") || Input.GetKey("s"))
            {
                if (players[0].transform.position.y < 55f || players[0].transform.position.y > -35f)
                {
                    moveInput = new Vector3(0, Input.GetAxis("Vertical"), 0);
                    players[0].GetComponent<Rigidbody>().MovePosition(players[0].GetComponent<Rigidbody>().position + moveInput * moveSpeed * Time.fixedDeltaTime);
                    if (players[0].transform.position.y < 55f || players[0].transform.position.y > -35f)
                    {
                        
                    }
                }
            }
            if (Input.GetKey("up") || Input.GetKey("down"))
            {
                moveInput = new Vector3(0, Input.GetAxis("Vertical"), 0);
                players[1].GetComponent<Rigidbody>().MovePosition(players[1].GetComponent<Rigidbody>().position + moveInput * moveSpeed * Time.fixedDeltaTime);
            }
        }
    }
    public void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag == "Wall" || collision.gameObject.tag == "Player")
        {
            players[0].GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        }
    }
}
