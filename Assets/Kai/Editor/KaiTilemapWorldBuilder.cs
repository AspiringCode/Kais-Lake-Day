using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace LakeSafe.Kai.Editor
{
    public static class KaiTilemapWorldBuilder
    {
        private static readonly string[] TileNames =
        {
            "Ground", "Path", "Water", "Tree", "Rock", "LowDecoration"
        };

        public static void EnsureTileAssets()
        {
            EnsureFolder("Assets/Kai/Art", "Environment");
            EnsureFolder("Assets/Kai/Art/Environment", "Tiles");
            EnsurePathTextureImport();

            foreach (var tileName in TileNames)
            {
                EnsureTile(tileName);
            }
        }

        public static void Build(Transform world, Rect bounds)
        {
            var gridObject = new GameObject("Grid", typeof(Grid));
            gridObject.transform.SetParent(world, false);

            var ground = CreateLayer(gridObject.transform, "Ground", 0);
            var path = CreateLayer(gridObject.transform, "Path", 1);
            var water = CreateLayer(gridObject.transform, "Water", 2);
            var lowDecoration = CreateLayer(gridObject.transform, "Low Decoration", 3);
            var highDecoration = CreateLayer(gridObject.transform, "High Decoration", 10);
            highDecoration.GetComponent<TilemapRenderer>().mode = TilemapRenderer.Mode.Individual;

            var groundTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("Ground"));
            var pathTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("Path"));
            var waterTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("Water"));
            var treeTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("Tree"));
            var rockTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("Rock"));
            var lowDecorationTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("LowDecoration"));

            Fill(
                ground,
                new RectInt(
                    Mathf.RoundToInt(bounds.xMin),
                    Mathf.RoundToInt(bounds.yMin),
                    Mathf.RoundToInt(bounds.width),
                    Mathf.RoundToInt(bounds.height)),
                groundTile);
            Fill(water, new RectInt(14, -14, 8, 28), waterTile);

            PaintPath(path, new Vector2Int(-18, -7), new Vector2Int(-13, 6), 1, pathTile);
            PaintPath(path, new Vector2Int(-13, 6), new Vector2Int(0, -4), 1, pathTile);
            PaintPath(path, new Vector2Int(0, -4), new Vector2Int(11, 5), 1, pathTile);
            PaintPath(path, new Vector2Int(11, 5), new Vector2Int(13, 2), 1, pathTile);

            foreach (var position in new[]
                     {
                         new Vector2Int(-19, 9),
                         new Vector2Int(-18, -2),
                         new Vector2Int(-5, 10),
                         new Vector2Int(5, -10)
                     })
            {
                highDecoration.SetTile(new Vector3Int(position.x, position.y, 0), treeTile);
            }

            foreach (var position in new[]
                     {
                         new Vector2Int(-8, -10),
                         new Vector2Int(5, 8)
                     })
            {
                highDecoration.SetTile(new Vector3Int(position.x, position.y, 0), rockTile);
            }

            foreach (var position in new[]
                     {
                         new Vector2Int(-20, -11),
                         new Vector2Int(-16, 11),
                         new Vector2Int(-10, 9),
                         new Vector2Int(-3, 11),
                         new Vector2Int(3, -12),
                         new Vector2Int(9, 10),
                         new Vector2Int(12, -10)
                     })
            {
                lowDecoration.SetTile(new Vector3Int(position.x, position.y, 0), lowDecorationTile);
            }

            ground.CompressBounds();
            path.CompressBounds();
            water.CompressBounds();
            lowDecoration.CompressBounds();
            highDecoration.CompressBounds();
        }

        private static Tile EnsureTile(string name)
        {
            var sprite = name == "Path"
                ? AssetDatabase.LoadAllAssetsAtPath(KaiWorldArtPaths.PathTexture)
                    .OfType<Sprite>()
                    .SingleOrDefault(candidate => candidate.name == "LakePath")
                : AssetDatabase.LoadAllAssetsAtPath(KaiWorldArtPaths.EnvironmentTexture)
                    .OfType<Sprite>()
                    .SingleOrDefault(candidate => candidate.name == name);
            if (sprite == null)
            {
                throw new InvalidDataException($"Missing environment sprite slice: {name}");
            }

            var path = KaiWorldArtPaths.Tile(name);
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, path);
            }

            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        private static void EnsurePathTextureImport()
        {
            AssetDatabase.ImportAsset(KaiWorldArtPaths.PathTexture, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(KaiWorldArtPaths.PathTexture) as TextureImporter;
            if (importer == null)
                throw new InvalidDataException($"Missing path texture importer: {KaiWorldArtPaths.PathTexture}");

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 61f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.spritesheet = new[]
            {
                new SpriteMetaData
                {
                    name = "LakePath",
                    rect = new Rect(0f, 0f, 61f, 61f),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                }
            };
            importer.SaveAndReimport();
        }

        private static Tilemap CreateLayer(Transform grid, string name, int sortingOrder)
        {
            var layer = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            layer.transform.SetParent(grid, false);
            layer.GetComponent<TilemapRenderer>().sortingOrder = sortingOrder;
            return layer.GetComponent<Tilemap>();
        }

        private static void Fill(Tilemap map, RectInt area, TileBase tile)
        {
            foreach (var position in area.allPositionsWithin)
            {
                map.SetTile(new Vector3Int(position.x, position.y, 0), tile);
            }
        }

        private static void PaintPath(
            Tilemap map,
            Vector2Int from,
            Vector2Int to,
            int radius,
            TileBase tile)
        {
            var steps = Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y));
            for (var step = 0; step <= steps; step++)
            {
                var point = Vector2.Lerp(from, to, step / (float)steps);
                Fill(
                    map,
                    new RectInt(
                        Mathf.RoundToInt(point.x) - radius,
                        Mathf.RoundToInt(point.y) - radius,
                        radius * 2 + 1,
                        radius * 2 + 1),
                    tile);
            }
        }

        private static void EnsureFolder(string parent, string name)
        {
            var path = $"{parent}/{name}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}
