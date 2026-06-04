using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elevation_Exit : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] mountainBoundary;
    public int layerOrder;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Player"){
            foreach(Collider2D mountain in mountainColliders){
                mountain.enabled = true;
            }
            foreach(Collider2D boundary in mountainBoundary){
                boundary.enabled = false;
            }
            collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder = layerOrder; 
    

        }

    }
}
