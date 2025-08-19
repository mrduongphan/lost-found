using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Smoke : MonoBehaviour
{
    private Customer customer;
    void Start()
    {
        customer = GetComponent<Customer>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Oder"))
        {
            Customer customer = other.GetComponent<Customer>();
            if (customer != null)
            {
                customer.IsReceived = true;
                Debug.Log("Customer nhận đồ qua Smoke → IsReceived = true");
                GameManager.Instance.thermometerValue++;
                GameManager.Instance.UpdateThermometer();
            }

        }
    }
}
