using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour {
    public float walkSpeed=5f, sprintSpeed=8f, jumpHeight=1.2f, gravity=22f, mouseSensitivity=2f;
    public Transform cameraPivot;
    public VoxelWorld world;
    CharacterController controller;
    float pitch, verticalVelocity;
    float lastW=-10f, lastSpace=-10f;
    bool flying;
    Vector2 mobileMove; bool mobileJump, mobileSprint;
    void Start() {
        controller=GetComponent<CharacterController>();
        if(cameraPivot==null && Camera.main!=null) cameraPivot=Camera.main.transform;
        Cursor.lockState=CursorLockMode.Locked;
    }
    void Update() {
        if(Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState=CursorLockMode.None;
        if(Cursor.lockState==CursorLockMode.Locked) {
            float mx=Input.GetAxis("Mouse X")*mouseSensitivity;
            float my=Input.GetAxis("Mouse Y")*mouseSensitivity;
            transform.Rotate(Vector3.up*mx);
            pitch=Mathf.Clamp(pitch-my,-88,88);
            if(cameraPivot!=null) cameraPivot.localRotation=Quaternion.Euler(pitch,0,0);
        }
        if(Input.GetKeyDown(KeyCode.W)) {
            if(Time.time-lastW<.32f) sprintSpeed=Mathf.Max(sprintSpeed,8f);
            lastW=Time.time;
        }
        if(Input.GetKeyDown(KeyCode.Space) || mobileJump) {
            if(Time.time-lastSpace < .32f) flying=!flying;
            lastSpace=Time.time;
            if(flying) verticalVelocity=0;
            else if(controller.isGrounded) verticalVelocity=Mathf.Sqrt(jumpHeight*2f*gravity);
        }
        if(Input.GetKeyDown(KeyCode.F)) flying=!flying;
        float h=Input.GetAxisRaw("Horizontal") + mobileMove.x, v=Input.GetAxisRaw("Vertical") + mobileMove.y;
        Vector3 move=(transform.right*h+transform.forward*v).normalized;
        bool sprint=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)||mobileSprint;
        float speed=sprint?sprintSpeed:walkSpeed;
        if(flying) {
            if(Input.GetKey(KeyCode.Space)) move+=Vector3.up;
            if(Input.GetKey(KeyCode.LeftControl)) move+=Vector3.down;
            controller.Move(move*speed*Time.deltaTime);
        } else {
            bool inWater=world!=null && world.GetBlock(transform.position+Vector3.down*.2f)==BlockType.Water;
            verticalVelocity-=gravity*(inWater?.28f:1f)*Time.deltaTime;
            if(inWater && Input.GetKey(KeyCode.Space)) verticalVelocity=3f;
            Vector3 velocity=move*speed;
            velocity.y=verticalVelocity;
            controller.Move(velocity*Time.deltaTime);
            if(controller.isGrounded && verticalVelocity<0) verticalVelocity=-2f;
        }
    }
    public void SetMobileInput(Vector2 move, bool jump, bool sprint) { mobileMove=move; mobileJump=jump; mobileSprint=sprint; }
    public void AddMobileLook(Vector2 delta) {
        transform.Rotate(Vector3.up * delta.x * mouseSensitivity * .12f);
        pitch=Mathf.Clamp(pitch-delta.y*mouseSensitivity*.12f,-88,88);
        if(cameraPivot!=null) cameraPivot.localRotation=Quaternion.Euler(pitch,0,0);
    }
    public void MobileBreakBlock() {
        if(world==null || cameraPivot==null) return;
        if(Physics.Raycast(cameraPivot.position,cameraPivot.forward,out RaycastHit hit,5f))
            world.SetBlock(hit.point-hit.normal*.05f,BlockType.Air);
    }
    public void MobilePlaceBlock() {
        if(world==null || cameraPivot==null) return;
        if(Physics.Raycast(cameraPivot.position,cameraPivot.forward,out RaycastHit hit,5f))
            world.SetBlock(hit.point+hit.normal*.05f,BlockRegistry.CreativeBlocks[0]);
    }
}

