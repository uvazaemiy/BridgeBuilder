using System;
using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int _damage;
    [SerializeField] private Transform bulletSpawn;

    private int _damageAgression;

    private void OnEnable()
    {
        EventBus.OnHealthChange += Agression;
        _damageAgression = _damage * 2;
    }
    
    private void OnDisable()
    {
        EventBus.OnHealthChange -= Agression;
    }

    private void Agression(float value)
    {
        if (value <= 50 && _damage != _damageAgression)
            _damage = _damageAgression;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerHealth>().TakeDamage(_damage);
        }
    }

        /*GameObject bullet = new GameObject();

        List<GameObject> allBullets = new List<GameObject>();

        for (int i = 0; i < 3000; i++)
        {
            GameObject newBullet = Instantiate(bullet, bulletSpawn.position, Quaternion.identity);
            allBullets.Add(newBullet);
        }

        allBullets[0].GetComponent<Rigidbody>().isKinematic = true;
        allBullets[0].SetActive(false);





        DisableBullet(allBullets[0]);
    }

    private void DisableBullet(GameObject bullet)
    {
        bullet.GetComponent<Rigidbody>().isKinematic = true;
        bullet.SetActive(false);

        bullet.transform.position =  bulletSpawn.position;
    }

    private void EnableBullet(GameObject bullet)
    {
        bullet.GetComponent<Rigidbody>().isKinematic = false;
        bullet.SetActive(true);

        bullet.GetComponent<Rigidbody>().AddForce(Vector3.forward * 10);
    }*/
        
        
}