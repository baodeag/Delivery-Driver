using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Delivery : MonoBehaviour
{
    [SerializeField] Color32 hasPackageColor = new Color32 (1,1,1,1); //color when has package
    [SerializeField] Color32 noPackageColor = new Color32 (1,1,1,1); //color when no package

    bool hasPackage; //false
    [SerializeField] float delayDestroy = 1f; //delay before destroy
    SpriteRenderer spriteRenderer; //sprite renderer to change color
    private void Start()
    {
        Debug.Log(hasPackage);
        spriteRenderer = GetComponent<SpriteRenderer>(); //get sprite renderer component
    }
    void OnCollisionEnter2D(Collision2D collision) //if thing touch collider, then print "ouch"
    {
        Debug.Log("ouch");
    }
    void OnTriggerEnter2D(Collider2D collision) //if thing over it, do something
    {
        if(collision.tag == "Package" && !hasPackage)
        {
            Debug.Log("Package pick up");
            hasPackage = true;
            spriteRenderer.color = hasPackageColor; //change color to indicate package is picked up
            Destroy(collision.gameObject, delayDestroy); //destroy package after delay
        }
        if(collision.tag == "Customer" && hasPackage)
        {
            Debug.Log("Package delivered");
            spriteRenderer.color = noPackageColor; //change color to indicate package is delivered
            hasPackage = false;
        }
    }
}
