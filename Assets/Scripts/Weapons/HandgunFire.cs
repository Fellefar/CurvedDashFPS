using System.Collections;
using UnityEngine;

public class HandgunFire : MonoBehaviour
{
    [SerializeField] AudioSource gunFire;

    [SerializeField] GameObject handgun;

    [SerializeField] GameObject extraCross;
    public static bool canFire = true;
    public static bool isReloading = false;
    public static bool isFiring = false;
    bool fireRequested = false;
    float bufferExpiration = 0.05f; //input buffer. So if you click 0,05 seconds before its ready to fire, it will fire when ready.
    float lastInputTime = 0f;

    float fireRate = 400f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            fireRequested = true;
            lastInputTime = Time.time;
        }

        if (canFire && Time.time - lastInputTime <= bufferExpiration && fireRequested && !isReloading)
        {
            canFire = false;
            fireRequested = false;
            lastInputTime = 0f;
            StartCoroutine(FiringGun());
        }
    }

    IEnumerator FiringGun()
    {
        isFiring = true;
        gunFire.Play();
        GlobalAmmo.handgunAmmoCount -= 1;
        handgun.GetComponent<Animator>().Play("HandgunFire");
        extraCross.GetComponent<Animator>().Play("Crosshair");
        yield return new WaitForSeconds(60f / fireRate);
        handgun.GetComponent<Animator>().Play("New State");
        extraCross.GetComponent<Animator>().Play("New State");
        canFire = true;
        if(GlobalAmmo.handgunAmmoCount == 0)
        {
            canFire = false;
        }
        isFiring = false;
    }
}
