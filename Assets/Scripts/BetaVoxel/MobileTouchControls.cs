using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Runtime touch HUD for Android. Add this component to the Player.
public class MobileTouchControls : MonoBehaviour {
    public PlayerController player;
    public HungerAndCombat combat;
    public CreativeAndHUD gameHUD;
    public float joystickRadius = 90f;
    Canvas canvas;
    RectTransform stickBase, stickKnob, lookArea;
    Vector2 moveInput;
    int moveFinger = -1, lookFinger = -1;
    Vector2 lookLast;
    bool jumpHeld, sprintHeld;

    void Start() {
        if (player == null) player = GetComponent<PlayerController>();
        if (combat == null) combat = GetComponent<HungerAndCombat>();
        if (gameHUD == null) gameHUD = GetComponent<CreativeAndHUD>();
        BuildUI();
    }
    void BuildUI() {
        GameObject c = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = c.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = c.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        MakePad("Joystick", new Vector2(.13f,.18f), out stickBase, out stickKnob);
        GameObject look = new GameObject("Look Area", typeof(RectTransform));
        look.transform.SetParent(canvas.transform,false); lookArea=look.GetComponent<RectTransform>();
        lookArea.anchorMin=new Vector2(.48f,0); lookArea.anchorMax=new Vector2(1,1);
        lookArea.offsetMin=Vector2.zero; lookArea.offsetMax=Vector2.zero;
        Button("JUMP",new Vector2(.88f,.22f),()=>jumpHeld=true,()=>jumpHeld=false);
        Button("SPRINT",new Vector2(.72f,.12f),()=>sprintHeld=true,()=>sprintHeld=false);
        Button("BREAK",new Vector2(.89f,.48f),()=>BreakBlock());
        Button("PLACE",new Vector2(.76f,.48f),()=>PlaceBlock());
        Button("EAT",new Vector2(.90f,.73f),()=>{if(combat!=null)combat.Eat(4);});
        Button("MODE",new Vector2(.12f,.83f),()=>{if(gameHUD!=null)gameHUD.SendMessage("ToggleCreativeFromTouch",SendMessageOptions.DontRequireReceiver);});
    }
    void MakePad(string name, Vector2 anchor, out RectTransform outer, out RectTransform knob) {
        GameObject a= new GameObject(name,typeof(RectTransform),typeof(Image));
        a.transform.SetParent(canvas.transform,false); outer=a.GetComponent<RectTransform>();
        outer.anchorMin=outer.anchorMax=anchor; outer.sizeDelta=new Vector2(joystickRadius*2,joystickRadius*2);
        a.GetComponent<Image>().color=new Color(1,1,1,.18f);
        GameObject b=new GameObject("Knob",typeof(RectTransform),typeof(Image)); b.transform.SetParent(a.transform,false);
        knob=b.GetComponent<RectTransform>(); knob.sizeDelta=new Vector2(70,70);
        b.GetComponent<Image>().color=new Color(1,1,1,.45f);
    }
    void Button(string label, Vector2 anchor, System.Action down, System.Action up=null) {
        GameObject g=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));
        g.transform.SetParent(canvas.transform,false);
        RectTransform r=g.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=anchor; r.sizeDelta=new Vector2(112,58);
        g.GetComponent<Image>().color=new Color(.12f,.12f,.12f,.58f);
        Button b=g.GetComponent<Button>();
        b.onClick.AddListener(()=>down());
        GameObject t=new GameObject("Label",typeof(RectTransform),typeof(Text));
        t.transform.SetParent(g.transform,false); RectTransform tr=t.GetComponent<RectTransform>();
        tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=tr.offsetMax=Vector2.zero;
        Text tx=t.GetComponent<Text>();tx.text=label;tx.alignment=TextAnchor.MiddleCenter;tx.color=Color.white;tx.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
    void Update() {
        if(player==null) return;
        player.SetMobileInput(moveInput, jumpHeld, sprintHeld);
        for(int i=0;i<Input.touchCount;i++) {
            Touch t=Input.GetTouch(i);
            if(t.position.x<Screen.width*.45f) {
                if(t.phase==TouchPhase.Began) moveFinger=t.fingerId;
                if(t.fingerId==moveFinger) {
                    Vector2 center=new Vector2(Screen.width*.13f,Screen.height*.18f);
                    moveInput=Vector2.ClampMagnitude((t.position-center)/joystickRadius,1);
                    stickKnob.anchoredPosition=moveInput*joystickRadius;
                    if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){moveInput=Vector2.zero;moveFinger=-1;stickKnob.anchoredPosition=Vector2.zero;}
                }
            } else {
                if(t.phase==TouchPhase.Began){lookFinger=t.fingerId;lookLast=t.position;}
                if(t.fingerId==lookFinger) {
                    if(t.phase==TouchPhase.Moved && player!=null) player.AddMobileLook(t.deltaPosition);
                    if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled) lookFinger=-1;
                }
            }
        }
    }
    void BreakBlock(){ if(player!=null) player.MobileBreakBlock(); }
    void PlaceBlock(){ if(player!=null) player.MobilePlaceBlock(); }
}
