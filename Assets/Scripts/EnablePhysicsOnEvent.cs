using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnablePhysics : MonoBehaviour
{

    [SerializeField] private Rigidbody rb;

    void Start()
    {
        UIButtonHandler.OnUIStartButtonClicked += StartPhysicsOnButtonClicked;
        rb.isKinematic = true;
    }

    private void StartPhysicsOnButtonClicked()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    void OnDestroy()
    {
        UIButtonHandler.OnUIStartButtonClicked -= StartPhysicsOnButtonClicked;
    }

}
