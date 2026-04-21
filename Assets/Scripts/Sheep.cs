using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sheep : MonoBehaviour
{

    public float runSpeed;            
    public float gotHayDestroyDelay;   
    public float dropDestroyDelay;
    public GameObject hitParticlesPrefab; 
    public float heartOffset;
    public GameObject heartPrefab;  

    private bool hitByHay;              
    private Collider myCollider;      
    private Rigidbody myRigidbody;     
    private SheepSpawner sheepSpawner;
 

    void Start()
    {

        myCollider = GetComponent<Collider>();
        myRigidbody = GetComponent<Rigidbody>();

    }

    void Update()
    {
        transform.Translate(Vector3.forward * runSpeed * Time.deltaTime);
    }

    public void SetSpawner(SheepSpawner spawner)
    {
        sheepSpawner = spawner;
    }

    private void HitByHay()
    {
        sheepSpawner.RemoveSheepFromList(gameObject); 
        hitByHay = true;       
        runSpeed = 0;         
        Destroy(gameObject, gotHayDestroyDelay);
        Instantiate(hitParticlesPrefab, transform.position, Quaternion.identity);
        Instantiate(heartPrefab, transform.position + new Vector3(0, heartOffset, 0), Quaternion.identity);
        TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
        tweenScale.targetScale = 0;
        tweenScale.timeToReachTarget = gotHayDestroyDelay;
        SoundManager.Instance.PlaySheepHitClip();
        GameStateManager.Instance.SavedSheep();
    }

    private void Drop()
    {
        sheepSpawner.RemoveSheepFromList(gameObject); 
        myRigidbody.isKinematic = false;  
        myCollider.isTrigger = false;     
        Destroy(gameObject, dropDestroyDelay);
        SoundManager.Instance.PlaySheepDroppedClip();
        GameStateManager.Instance.DroppedSheep();

    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Hay") && !hitByHay)
        {
            Destroy(other.gameObject); 
            HitByHay();           
        }
        else if (other.CompareTag("DropSheep"))
        {
            Drop();
        }
    }
}