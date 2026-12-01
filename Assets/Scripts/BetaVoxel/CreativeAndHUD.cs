using UnityEngine;
using UnityEngine.UI;

public class CreativeAndHUD : MonoBehaviour {
    public PlayerController player;
    public HungerAndCombat stats;
    public VoxelWorld world;
    public Text statusText;
    public bool creative;
    int selected;
    public void ToggleCreativeFromTouch() { creative=!creative; }
    void Update() {
        if(Input.GetKeyDown(KeyCode.C)) {
            creative=!creative;
            if(player!=null) player.enabled=true;
        }
        if(Input.GetKeyDown(KeyCode.Tab)) selected=(selected+1)%BlockRegistry.CreativeBlocks.Length;
        if(creative && Input.GetMouseButtonDown(0) && world!=null && Camera.main!=null) {
            RaycastHit hit;
            if(Physics.Raycast(Camera.main.transform.position,Camera.main.transform.forward,out hit,6f))
                world.SetBlock(hit.point+hit.normal*.05f,BlockRegistry.CreativeBlocks[selected]);
        }
        if(statusText!=null) {
            string hearts=stats==null?"":("HP "+stats.health+"/20   ");
            string food=stats==null?"":("Food "+stats.hunger+"/20   ");
            statusText.text=(creative?"CREATIVE":"SURVIVAL")+"   "+hearts+food+
                (creative?"Block: "+BlockRegistry.CreativeBlocks[selected]+" (Tab)":"C: Creative | E: Eat");
        }
    }
}
