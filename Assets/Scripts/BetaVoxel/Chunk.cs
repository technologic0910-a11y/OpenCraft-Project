using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class Chunk : MonoBehaviour {
    public const int SIZE = 16;
    public const int HEIGHT = 96;
    public Vector2Int Coord;
    VoxelWorld world;
    BlockType[,,] blocks = new BlockType[SIZE,HEIGHT,SIZE];
    MeshFilter filter;
    MeshRenderer meshRenderer;
    MeshCollider meshCollider;

    public void Initialize(VoxelWorld owner, Vector2Int coord) {
        world = owner; Coord = coord;
        filter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        meshCollider = GetComponent<MeshCollider>();
        transform.position = new Vector3(coord.x*SIZE, 0, coord.y*SIZE);
        GenerateBlocks();
        RebuildMesh();
    }
    public BlockType GetLocal(int x,int y,int z) {
        if (x<0||x>=SIZE||z<0||z>=SIZE||y<0||y>=HEIGHT) return BlockType.Air;
        return blocks[x,y,z];
    }
    public void SetLocal(int x,int y,int z,BlockType b) {
        if (x<0||x>=SIZE||z<0||z>=SIZE||y<0||y>=HEIGHT) return;
        blocks[x,y,z]=b; RebuildMesh();
    }
    void GenerateBlocks() {
        for (int x=0;x<SIZE;x++) for(int z=0;z<SIZE;z++) {
            int wx=Coord.x*SIZE+x, wz=Coord.y*SIZE+z;
            int h=world.GetTerrainHeight(wx,wz);
            bool desert=world.IsDesert(wx,wz), swamp=world.IsSwamp(wx,wz);
            for(int y=0;y<HEIGHT;y++) {
                if(y>h) {
                    if(y<=world.WaterLevel && (desert || !swamp)) blocks[x,y,z]=BlockType.Water;
                    continue;
                }
                if(y==h) blocks[x,y,z]=desert?BlockType.Sand:BlockType.Grass;
                else if(y>h-4) blocks[x,y,z]=desert?BlockType.Sand:BlockType.Dirt;
                else {
                    float cave=world.CaveNoise(wx,y,wz);
                    blocks[x,y,z]=(cave>.79f && y<h-5)?BlockType.Air:BlockType.Stone;
                }
            }
            if(h>world.WaterLevel+1 && !desert && world.TreeNoise(wx,wz)>.82f && x>2&&x<SIZE-3&&z>2&&z<SIZE-3)
                MakeTree(x,h+1,z,swamp);
        }
        // Simple ravine cuts, deterministic per chunk.
        if(Mathf.Abs(Mathf.PerlinNoise(Coord.x*.17f+12,Coord.y*.17f+9)-.5f)<.055f) {
            int rx=SIZE/2;
            for(int z=0;z<SIZE;z++) for(int y=8;y<HEIGHT-8;y++)
                if(Mathf.Abs(xDistance(rx,z)-1.2f)<2.0f && y<world.GetTerrainHeight(Coord.x*SIZE+rx,Coord.y*SIZE+z)-3)
                    blocks[rx,y,z]=BlockType.Air;
        }
    }
    float xDistance(int center,int z){ return center + Mathf.Sin(z*.28f)*3f; }
    void MakeTree(int x,int y,int z,bool swamp) {
        int trunk=swamp?4:5;
        for(int i=0;i<trunk && y+i<HEIGHT;i++) blocks[x,y+i,z]=BlockType.OakLog;
        for(int yy=y+trunk-2; yy<=y+trunk+1; yy++)
            for(int xx=x-2;xx<=x+2;xx++) for(int zz=z-2;zz<=z+2;zz++)
                if(xx>=0&&xx<SIZE&&zz>=0&&zz<SIZE&&yy<HEIGHT &&
                   Mathf.Abs(xx-x)+Mathf.Abs(zz-z)+(yy==y+trunk+1?2:0)<5 &&
                   blocks[xx,yy,zz]==BlockType.Air) blocks[xx,yy,zz]=swamp?BlockType.Vine:BlockType.OakLeaves;
    }
    public void RebuildMesh() {
        if(filter==null) filter=GetComponent<MeshFilter>();
        if(meshRenderer==null) meshRenderer=GetComponent<MeshRenderer>();
        if(meshCollider==null) meshCollider=GetComponent<MeshCollider>();
        List<Vector3> verts=new List<Vector3>(); List<int> tris=new List<int>();
        List<Vector2> uvs=new List<Vector2>(); List<Color> colors=new List<Color>();
        List<Vector3> waterVerts=new List<Vector3>(); List<int> waterTris=new List<int>(); List<Vector2> waterUvs=new List<Vector2>();
        Vector3[,] face = new Vector3[6,4] {
            {new Vector3(0,0,0),new Vector3(0,1,0),new Vector3(1,1,0),new Vector3(1,0,0)},
            {new Vector3(1,0,1),new Vector3(1,1,1),new Vector3(0,1,1),new Vector3(0,0,1)},
            {new Vector3(0,0,1),new Vector3(0,1,1),new Vector3(0,1,0),new Vector3(0,0,0)},
            {new Vector3(1,0,0),new Vector3(1,1,0),new Vector3(1,1,1),new Vector3(1,0,1)},
            {new Vector3(0,1,0),new Vector3(0,1,1),new Vector3(1,1,1),new Vector3(1,1,0)},
            {new Vector3(0,0,1),new Vector3(0,0,0),new Vector3(1,0,0),new Vector3(1,0,1)}
        };
        Vector3[] dirs={Vector3.back,Vector3.forward,Vector3.left,Vector3.right,Vector3.up,Vector3.down};
        for(int x=0;x<SIZE;x++) for(int y=0;y<HEIGHT;y++) for(int z=0;z<SIZE;z++) {
            BlockType b=blocks[x,y,z]; if(b==BlockType.Air) continue;
            bool isWater=b==BlockType.Water;
            for(int f=0;f<6;f++) {
                int nx=x+(int)dirs[f].x, ny=y+(int)dirs[f].y, nz=z+(int)dirs[f].z;
                BlockType neighbor=GetLocal(nx,ny,nz);
                if(neighbor!=BlockType.Air && (isWater || BlockRegistry.IsOpaqueForCulling(neighbor))) continue;
                List<Vector3> v=isWater?waterVerts:verts;
                List<int> tr=isWater?waterTris:tris;
                List<Vector2> uv=isWater?waterUvs:uvs;
                int start=v.Count;
                Vector2Int tile = BlockRegistry.AtlasTile(b, f);
                float atlasSize = 16f;
                float pad = 0.5f / 256f;
                float u0 = tile.x / atlasSize + pad, u1 = (tile.x + 1) / atlasSize - pad;
                float vTop = 1f - tile.y / atlasSize - pad, vBottom = 1f - (tile.y + 1) / atlasSize + pad;
                Vector2[] tileUV = { new Vector2(u0,vBottom), new Vector2(u0,vTop), new Vector2(u1,vTop), new Vector2(u1,vBottom) };
                for(int k=0;k<4;k++) { v.Add(new Vector3(x,y,z)+face[f,k]); uv.Add(tileUV[k]); }
                tr.Add(start);tr.Add(start+1);tr.Add(start+2);tr.Add(start);tr.Add(start+2);tr.Add(start+3);
            }
        }
        Mesh mesh=new Mesh(); mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts); mesh.SetTriangles(tris,0); mesh.SetUVs(0,uvs); mesh.RecalculateNormals();
        filter.sharedMesh=mesh; meshCollider.sharedMesh=null; meshCollider.sharedMesh=mesh;
        meshRenderer.sharedMaterial=ProceduralAssets.OpaqueMaterial;
        // Water is rendered as a lightweight child mesh.
        Transform old=transform.Find("WaterMesh"); if(old!=null) Destroy(old.gameObject);
        if(waterVerts.Count>0) {
            GameObject go=new GameObject("WaterMesh"); go.transform.SetParent(transform,false);
            Mesh wm=new Mesh(); wm.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            wm.SetVertices(waterVerts);wm.SetTriangles(waterTris,0);wm.SetUVs(0,waterUvs);wm.RecalculateNormals();
            go.AddComponent<MeshFilter>().sharedMesh=wm;
            go.AddComponent<MeshRenderer>().sharedMaterial=ProceduralAssets.WaterMaterial;
        }
    }
}
