using UnityEngine;

public class AutoStart : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void SpawnGame()
    {
        if (FindObjectOfType<VoxelWorld>() != null) return;

        // 1. Sun
        GameObject sunObj = new GameObject("Sun");
        Light sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // 2. World
        GameObject worldObj = new GameObject("World");
        VoxelWorld world = worldObj.AddComponent<VoxelWorld>();
        world.sun = sun;

        // 3. Player + Camera
        GameObject playerObj = new GameObject("Player");
        playerObj.transform.position = new Vector3(8f, 55f, 8f);
        CharacterController cc = playerObj.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.3f;

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.SetParent(playerObj.transform);
        camObj.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        camObj.AddComponent<Camera>();
        camObj.AddComponent<AudioListener>();

        // 4. Wire all scripts together
        PlayerController pc = playerObj.AddComponent<PlayerController>();
        pc.cameraPivot = camObj.transform;
        pc.world = world;

        HungerAndCombat hc = playerObj.AddComponent<HungerAndCombat>();
        hc.world = world;
        hc.audioSource = playerObj.AddComponent<AudioSource>();

        CreativeAndHUD hud = playerObj.AddComponent<CreativeAndHUD>();
        hud.stats = hc;
        hud.world = world;

        MobileTouchControls touch = playerObj.AddComponent<MobileTouchControls>();
        touch.player = pc;
        touch.combat = hc;
        touch.gameHUD = hud;

        world.player = playerObj.transform;
    }
}
