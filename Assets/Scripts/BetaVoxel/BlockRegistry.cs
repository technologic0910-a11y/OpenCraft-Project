using UnityEngine;
using System.Collections.Generic;

public enum BlockType : byte {
    Air, Grass, Dirt, Stone, Cobblestone, MossyCobblestone, StoneBricks,
    OakLog, OakLeaves, OakPlanks, Sand, Water, Glass, GlassPane, IronBars,
    FenceGate, Melon, Torch, Chest, Gravel, CoalOre, IronOre, Snow, Cactus,
    Vine, StoneBrickSlab, StoneBrickStairs
}

public static class BlockRegistry {
    public static readonly BlockType[] CreativeBlocks = {
        BlockType.Grass, BlockType.Dirt, BlockType.Stone, BlockType.Cobblestone,
        BlockType.MossyCobblestone, BlockType.StoneBricks, BlockType.OakLog,
        BlockType.OakLeaves, BlockType.OakPlanks, BlockType.Sand, BlockType.Glass,
        BlockType.GlassPane, BlockType.IronBars, BlockType.FenceGate, BlockType.Melon,
        BlockType.Torch, BlockType.Chest, BlockType.StoneBrickSlab, BlockType.StoneBrickStairs
    };

    public static bool IsSolid(BlockType b) {
        return b != BlockType.Air && b != BlockType.Water && b != BlockType.Vine &&
               b != BlockType.Torch && b != BlockType.GlassPane && b != BlockType.IronBars;
    }
    public static bool IsTransparent(BlockType b) {
        return b == BlockType.Water || b == BlockType.Glass || b == BlockType.GlassPane ||
               b == BlockType.IronBars || b == BlockType.OakLeaves || b == BlockType.Vine;
    }
    public static bool IsOpaqueForCulling(BlockType b) {
        return b != BlockType.Air && b != BlockType.Water && b != BlockType.Glass &&
               b != BlockType.GlassPane && b != BlockType.IronBars && b != BlockType.OakLeaves &&
               b != BlockType.Vine;
    }

    // Classic 16x16 terrain-atlas tile coordinates. Coordinates are (column,row)
    // from the top-left of the supplied 256x256 image.
    public static Vector2Int AtlasTile(BlockType b, int face) {
        switch (b) {
            case BlockType.Grass: return face == 4 ? new Vector2Int(0,0) : new Vector2Int(3,0);
            case BlockType.Stone: return new Vector2Int(1,0);
            case BlockType.Dirt: return new Vector2Int(2,0);
            case BlockType.OakLog: return (face == 4 || face == 5) ? new Vector2Int(5,1) : new Vector2Int(4,1);
            case BlockType.OakLeaves: return new Vector2Int(5,0);
            case BlockType.OakPlanks: return new Vector2Int(4,0);
            case BlockType.Sand: return new Vector2Int(2,1);
            case BlockType.Gravel: return new Vector2Int(3,1);
            case BlockType.CoalOre: return new Vector2Int(7,1);
            case BlockType.IronOre: return new Vector2Int(6,1);
            case BlockType.Cobblestone: return new Vector2Int(0,1);
            case BlockType.MossyCobblestone: return new Vector2Int(4,2);
            case BlockType.StoneBricks: case BlockType.StoneBrickSlab: case BlockType.StoneBrickStairs:
                return new Vector2Int(6,3);
            case BlockType.Glass: case BlockType.GlassPane: return new Vector2Int(1,3);
            case BlockType.Water: return new Vector2Int(15,14);
            case BlockType.Torch: return new Vector2Int(0,5);
            case BlockType.Chest: return new Vector2Int(8,2);
            case BlockType.Melon: return new Vector2Int(9,8);
            case BlockType.Cactus: return new Vector2Int(6,4);
            case BlockType.Vine: return new Vector2Int(15,4);
            case BlockType.Snow: return new Vector2Int(2,4);
            case BlockType.IronBars: return new Vector2Int(8,5);
            case BlockType.FenceGate: return new Vector2Int(4,0);
            default: return new Vector2Int(1,0);
        }
    }

    public static Color ColorFor(BlockType b) {
        switch (b) {
            case BlockType.Grass: return new Color(.36f,.62f,.22f);
            case BlockType.Dirt: return new Color(.42f,.29f,.16f);
            case BlockType.Stone: return new Color(.48f,.48f,.48f);
            case BlockType.Cobblestone: return new Color(.38f,.38f,.38f);
            case BlockType.MossyCobblestone: return new Color(.30f,.42f,.27f);
            case BlockType.StoneBricks: case BlockType.StoneBrickSlab: case BlockType.StoneBrickStairs: return new Color(.52f,.52f,.50f);
            case BlockType.OakLog: return new Color(.43f,.29f,.13f);
            case BlockType.OakLeaves: return new Color(.22f,.48f,.18f);
            case BlockType.OakPlanks: return new Color(.66f,.48f,.25f);
            case BlockType.Sand: return new Color(.83f,.77f,.54f);
            case BlockType.Water: return new Color(.18f,.36f,.75f,.68f);
            case BlockType.Glass: return new Color(.75f,.88f,.91f,.35f);
            case BlockType.GlassPane: return new Color(.70f,.85f,.90f,.55f);
            case BlockType.IronBars: return new Color(.55f,.57f,.59f);
            case BlockType.FenceGate: return new Color(.50f,.32f,.14f);
            case BlockType.Melon: return new Color(.26f,.58f,.20f);
            case BlockType.Torch: return new Color(1f,.68f,.18f);
            case BlockType.Chest: return new Color(.53f,.31f,.12f);
            case BlockType.Gravel: return new Color(.48f,.46f,.43f);
            case BlockType.CoalOre: return new Color(.22f,.22f,.22f);
            case BlockType.IronOre: return new Color(.67f,.48f,.37f);
            case BlockType.Snow: return new Color(.91f,.94f,.97f);
            case BlockType.Cactus: return new Color(.20f,.48f,.22f);
            case BlockType.Vine: return new Color(.20f,.40f,.16f);
            default: return Color.magenta;
        }
    }
}
