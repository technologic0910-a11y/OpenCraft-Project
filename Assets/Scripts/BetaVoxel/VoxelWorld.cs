using UnityEngine;
using System.Collections.Generic;

public class VoxelWorld : MonoBehaviour {
    public int renderDistance=3;
    public int seed=1831;
    public int WaterLevel=30;
    public Transform player;
    public GameObject chunkPrefab;
    Dictionary<Vector2Int,Chunk> chunks=new Dictionary<Vector2Int,Chunk>();
    public Light sun;
    float dayClock;
    void Start() {
        if(chunkPrefab==null) chunkPrefab=CreateChunkPrefab();
        GenerateAround(Vector2Int.zero);
        if(player!=null) player.position=new Vector3(8,GetTerrainHeight(8,8)+3,8);
    }
    void Update() {
        if(player!=null) {
            Vector2Int c=new Vector2Int(Mathf.FloorToInt(player.position.x/Chunk.SIZE),Mathf.FloorToInt(player.position.z/Chunk.SIZE));
            GenerateAround(c);
        }
        dayClock=(dayClock+Time.deltaTime/600f)%1f;
        if(sun!=null) {
            sun.transform.rotation=Quaternion.Euler(dayClock*360f-90f,35f,0);
            sun.intensity=Mathf.Lerp(.12f,1f,Mathf.Clamp01(Mathf.Sin(dayClock*Mathf.PI)));
        }
    }
    GameObject CreateChunkPrefab() {
        GameObject g=new GameObject("ChunkPrefab");
        g.AddComponent<MeshFilter>();g.AddComponent<MeshRenderer>();g.AddComponent<MeshCollider>();
        return g;
    }
    void GenerateAround(Vector2Int center) {
        for(int x=-renderDistance;x<=renderDistance;x++) for(int z=-renderDistance;z<=renderDistance;z++) {
            Vector2Int c=center+new Vector2Int(x,z);
            if(!chunks.ContainsKey(c)) {
                GameObject go=Instantiate(chunkPrefab,transform);
                go.name="Chunk_"+c.x+"_"+c.y;
                Chunk ch=go.GetComponent<Chunk>(); ch.Initialize(this,c); chunks.Add(c,ch);
            }
        }
    }
    public int GetTerrainHeight(int x,int z) {
        float broad=Mathf.PerlinNoise((x+seed)*.0018f,(z-seed)*.0018f);
        float detail=Mathf.PerlinNoise((x+seed)*.012f,(z+seed)*.012f);
        float hills=Mathf.PerlinNoise((x+seed)*.004f,(z+seed)*.004f);
        bool ocean=broad<.34f, mountain=hills>.69f && broad>.42f;
        if(ocean) return Mathf.Clamp(WaterLevel-5+(int)(detail*5),4,WaterLevel-1);
        int h=34+Mathf.RoundToInt((detail-.5f)*10);
        if(mountain) h+=Mathf.RoundToInt(Mathf.Pow((hills-.69f)*3f,1.3f)*37f);
        return Mathf.Clamp(h,8,HEIGHT_LIMIT-4);
    }
    const int HEIGHT_LIMIT=96;
    public bool IsDesert(int x,int z) { return Mathf.PerlinNoise((x+seed+700)*.0025f,(z+seed)*.0025f)>.69f; }
    public bool IsSwamp(int x,int z) { return Mathf.PerlinNoise((x+seed-900)*.003f,(z+seed+300)*.003f)>.72f; }
    public float CaveNoise(int x,int y,int z) {
        float a=Mathf.PerlinNoise((x+seed)*.075f+y*.013f,(z-seed)*.075f+y*.021f);
        return a;
    }
    public float TreeNoise(int x,int z) { return Mathf.PerlinNoise((x+seed+2000)*.08f,(z-seed)*.08f); }

    public BlockType GetBlock(Vector3 worldPos) {
        Vector3Int p=Vector3Int.FloorToInt(worldPos);
        Vector2Int c=new Vector2Int(Mathf.FloorToInt((float)p.x/Chunk.SIZE),Mathf.FloorToInt((float)p.z/Chunk.SIZE));
        Chunk ch;
        if(!chunks.TryGetValue(c,out ch)) return BlockType.Air;
        return ch.GetLocal(p.x-c.x*Chunk.SIZE,p.y,p.z-c.y*Chunk.SIZE);
    }
    public void SetBlock(Vector3 worldPos,BlockType block) {
        Vector3Int p=Vector3Int.FloorToInt(worldPos);
        Vector2Int c=new Vector2Int(Mathf.FloorToInt((float)p.x/Chunk.SIZE),Mathf.FloorToInt((float)p.z/Chunk.SIZE));
        Chunk ch;
        if(chunks.TryGetValue(c,out ch)) ch.SetLocal(p.x-c.x*Chunk.SIZE,p.y,p.z-c.y*Chunk.SIZE,block);
    }
}
