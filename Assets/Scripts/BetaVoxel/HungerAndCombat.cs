using UnityEngine;
using System.Collections;

public class HungerAndCombat : MonoBehaviour {
    public int health=20, hunger=20, experience;
    public float attackDamage=4f;
    public Camera playerCamera;
    public VoxelWorld world;
    public AudioSource audioSource;
    AudioClip eatClip, hitClip;
    float hungerTimer;
    bool eating, blocking;
    void Start() {
        eatClip=ProceduralAssets.MakeTone("Eat",420,.12f);
        hitClip=ProceduralAssets.MakeTone("Hit",110,.09f);
        if(playerCamera==null) playerCamera=Camera.main;
    }
    void Update() {
        hungerTimer+=Time.deltaTime;
        if(hungerTimer>18f) { hungerTimer=0; if(hunger>0) hunger--; }
        if(hunger>=18 && health<20 && Time.time%4f<Time.deltaTime) health++;
        blocking=Input.GetMouseButton(1);
        if(Input.GetKeyDown(KeyCode.Alpha1)) Eat(2);
        if(Input.GetKeyDown(KeyCode.Alpha2)) Eat(6);
        if(Input.GetMouseButtonDown(0) && !eating) Attack();
        if(Input.GetKeyDown(KeyCode.E)) StartCoroutine(EatAnimation());
    }
    public void Eat(int points) {
        if(eating || hunger>=20) return;
        hunger=Mathf.Min(20,hunger+points);
        if(audioSource!=null) audioSource.PlayOneShot(eatClip);
    }
    IEnumerator EatAnimation() {
        eating=true;
        if(audioSource!=null) audioSource.PlayOneShot(eatClip);
        yield return new WaitForSeconds(.8f);
        hunger=Mathf.Min(20,hunger+4);
        eating=false;
    }
    void Attack() {
        if(playerCamera==null) return;
        RaycastHit hit;
        if(Physics.Raycast(playerCamera.transform.position,playerCamera.transform.forward,out hit,3.2f)) {
            EndermanAI mob=hit.collider.GetComponentInParent<EndermanAI>();
            if(mob!=null) {
                float damage=attackDamage*(Random.value<.18f?1.5f:1f);
                if(blocking) damage*=.65f;
                mob.TakeDamage(damage);
                if(audioSource!=null) audioSource.PlayOneShot(hitClip);
            } else if(world!=null && Input.GetKey(KeyCode.LeftAlt)) {
                world.SetBlock(hit.point-hit.normal*.05f,BlockType.Air);
            }
        }
    }
    public void OnMobKilled() { experience+=3; }
    public void TakeDamage(int amount) { health=Mathf.Max(0,health-amount); }
}
