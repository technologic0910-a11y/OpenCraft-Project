using UnityEngine;

public static class ProceduralAssets {
    static Material opaque, transparent, water;
    static Texture2D atlas;
    public static Material OpaqueMaterial {
        get { if (opaque == null) opaque = MakeMaterial(false, false); return opaque; }
    }
    public static Material TransparentMaterial {
        get { if (transparent == null) transparent = MakeMaterial(true, false); return transparent; }
    }
    public static Material WaterMaterial {
        get { if (water == null) water = MakeMaterial(true, true); return water; }
    }

    static Material MakeMaterial(bool alpha, bool isWater) {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Legacy Shaders/Diffuse");
        Material m = new Material(shader);
        m.name = isWater ? "Beta Atlas Water" : (alpha ? "Beta Atlas Transparent" : "Beta Terrain Atlas");
        if (atlas == null) {
            atlas = Resources.Load<Texture2D>("BetaTerrainAtlas");
            if (atlas != null) { atlas.filterMode = FilterMode.Point; atlas.wrapMode = TextureWrapMode.Clamp; }
        }
        if (atlas != null && m.HasProperty("_MainTex")) m.mainTexture = atlas;
        if (m.HasProperty("_Color")) m.color = Color.white;
        if (alpha && m.HasProperty("_Mode")) {
            m.SetFloat("_Mode", 3);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = 3000;
        }
        return m;
    }

    public static Texture2D MakePixelTexture(BlockType type, int size = 16) {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Repeat;
        Color baseColor = BlockRegistry.ColorFor(type);
        Random.State old = Random.state;
        Random.InitState((int)type * 7919 + 31);
        for (int y=0; y<size; y++) for (int x=0; x<size; x++) {
            float n = Random.Range(.86f, 1.14f);
            Color c = baseColor * n;
            if (type == BlockType.Grass && y > size-4) c = BlockRegistry.ColorFor(BlockType.Dirt) * n;
            if (type == BlockType.OakLog && x > 2 && x < size-3) c *= .78f;
            if (type == BlockType.StoneBricks && (y%8==0 || x%8==0)) c *= .78f;
            t.SetPixel(x,y,c);
        }
        Random.state = old;
        t.Apply();
        return t;
    }

    public static AudioClip MakeTone(string clipName, float frequency, float duration) {
        int rate = 22050;
        int count = Mathf.Max(1, (int)(rate * duration));
        float[] data = new float[count];
        for (int i=0; i<count; i++) {
            float envelope = 1f - (float)i/count;
            data[i] = Mathf.Sin(2f*Mathf.PI*frequency*i/rate) * envelope * .18f;
        }
        AudioClip clip = AudioClip.Create(clipName, count, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
