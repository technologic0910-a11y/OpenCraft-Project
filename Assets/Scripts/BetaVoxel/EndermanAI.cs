using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
public class EndermanAI : MonoBehaviour {
    public float health=40, moveSpeed=2.6f, teleportRange=12f;
    public Transform target;
    public HungerAndCombat playerStats;
    float wanderTimer;
    Vector3 wanderTarget;
    Renderer bodyRenderer;
    void Start() {
        if(target==null && Camera.main!=null) target=Camera.main.transform;
        bodyRenderer=GetComponent<Renderer>();
        if(bodyRenderer!=null) bodyRenderer.material.color=new Color(.08f,.055f,.12f);
        GameObject eye=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eye.name="PurpleEyes"; eye.transform.SetParent(transform,false);
        eye.transform.localPosition=new Vector3(0,1.55f,.26f); eye.transform.localScale=new Vector3(.25f,.08f,.06f);
        eye.GetComponent<Renderer>().material.color=new Color(.65f,.15f,1f);
        Destroy(eye.GetComponent<Collider>());
    }
    void Update() {
        if(target==null) return;
        float d=Vector3.Distance(transform.position,target.position);
        if(d<13f) {
            Vector3 dir=(target.position-transform.position); dir.y=0;
            if(dir.sqrMagnitude>.1f) transform.rotation=Quaternion.LookRotation(dir);
            transform.position+=dir.normalized*moveSpeed*Time.deltaTime;
            if(d<5f && Random.value<.002f) Teleport();
        } else {
            wanderTimer-=Time.deltaTime;
            if(wanderTimer<=0) { wanderTarget=transform.position+new Vector3(Random.Range(-8,8),0,Random.Range(-8,8)); wanderTimer=3f; }
            transform.position=Vector3.MoveTowards(transform.position,wanderTarget,moveSpeed*.35f*Time.deltaTime);
        }
    }
    public void TakeDamage(float amount) {
        health-=amount;
        if(Random.value<.45f) Teleport();
        if(health<=0) {
            if(playerStats!=null) playerStats.OnMobKilled();
            Destroy(gameObject);
        }
    }
    void Teleport() {
        Vector3 p=transform.position+new Vector3(Random.Range(-teleportRange,teleportRange),0,Random.Range(-teleportRange,teleportRange));
        if(Physics.Raycast(p+Vector3.up*20,Vector3.down,out RaycastHit hit,40)) p.y=hit.point.y;
        transform.position=p;
        // Lightweight purple portal sparkle.
        GameObject fx=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fx.transform.position=p+Vector3.up; fx.transform.localScale=Vector3.one*.25f;
        fx.GetComponent<Renderer>().material.color=new Color(.6f,.1f,1f);
        Destroy(fx.GetComponent<Collider>()); Destroy(fx, .25f);
    }
}
