using System.Collections;
using UnityEngine;

public class HandgunReload : MonoBehaviour
{
    [SerializeField] GameObject handgun;
    bool canReload = false;
    float reloadStartTime = 0f;
    float bufferExpiration = 0.2f;
    float lastInputTime = 0f;
    bool reloadRequested = false;

    void Update()
    {
        if (GlobalAmmo.handgunAmmoCount < 10)
        {
            canReload = true;
        }

        if (Input.GetKeyDown("r") && canReload)
        {
            reloadRequested = true;
            lastInputTime = Time.time;
        }

        if (reloadRequested && Time.time - lastInputTime > bufferExpiration)
        {
            reloadRequested = false;
        }

        if (reloadRequested && canReload && !HandgunFire.isReloading && !HandgunFire.isFiring)
        {
            reloadRequested = false;
            StartCoroutine(ReloadGun());
        }
    }

    IEnumerator ReloadGun()
    {
        HandgunFire.isReloading = true;
        HandgunFire.canFire = false;
        handgun.GetComponent<Animator>().Play("HandgunReload");
        reloadStartTime = Time.time;

        yield return new WaitForSeconds(2.75f);

        handgun.GetComponent<Animator>().Play("New State");
        GlobalAmmo.handgunAmmoCount = 10;
        HandgunFire.isReloading = false;
        HandgunFire.canFire = true;
        canReload = false;
    }
}
