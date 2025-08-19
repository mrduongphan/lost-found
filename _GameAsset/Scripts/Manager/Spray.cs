using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spray : MonoBehaviour
{
    [SerializeField] GameObject spray;
    [SerializeField] ParticleSystem particleSystem;
    Vector3 _positionSpray;
    void Start()
    {
        _positionSpray = spray.transform.position;
    }
    void OnTriggerEnter(Collider collision)
    {
        Customer customer = collision.gameObject.GetComponent<Customer>();
        if (customer == null) return;
        customer.IsSprayed = true;
    }

    public void StartSpray()
    {
        this.gameObject.SetActive(true);
        spray.transform.rotation = Quaternion.Euler(270,0,0);
        particleSystem.Play();
    }

    public void EndSpray()
    {
        this.gameObject.SetActive(false);
        spray.transform.rotation = Quaternion.Euler(180,0, 0);
        particleSystem.Stop();
        spray.transform.position = _positionSpray;
    }
}
