using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Apple : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        Destroy(gameObject);
        Debug.Log("Manzanita");
        GameManager.Instance.AddManzanita();
    }
}
