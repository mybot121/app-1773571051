
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public float damage = 20f;
    public float range = 100f;
    public Camera playerCamera;

    void Update()
    {
        if(Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        if(Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            Debug.Log("Hit: " + hit.transform.name);
        }
    }
}
