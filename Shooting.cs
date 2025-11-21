using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shooting : MonoBehaviour
{

    public GameObject bulletPrefab;
    public GameObject bulletPrefabTop;
    public Transform firepoint;
    public Transform firepointTop;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Fire(InputAction.CallbackContext context) {

    if (!context.performed)
        return;

    Shoot();
    shootUpwards();
    Debug.Log("Shooting");
    }

    void Shoot ()
    {
        GameObject b = Instantiate(bulletPrefab,firepoint.position,firepoint.rotation);
        b.GetComponent<BulletScript>().direction = firepoint.right;
    }

    void shootUpwards ()
    {
        GameObject c = Instantiate(bulletPrefabTop,firepointTop.position,firepointTop.rotation);
       
    }
}
