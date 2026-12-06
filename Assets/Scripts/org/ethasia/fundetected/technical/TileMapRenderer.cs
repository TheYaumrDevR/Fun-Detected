using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical
{
    public class TileMapRenderer : MonoBehaviour, ITileMapRenderer
    {
        private const string TILESETS_RESOURCES_PATH = "Tilesets";

        private static TileMapRenderer instance;
        private static List<IInitializationObserver> initializationObservers;

        public Tilemap Ground;
        public Tilemap FoliageBack;
        public Tilemap FoliageFront;
        public Tilemap Terrain;
        public Tilemap FoliageOnGround;

        public static TileMapRenderer GetInstance()
        {
            return instance;
        }        

        public static void RegisterInitializationObserver(IInitializationObserver observer)
        {
            if (null == initializationObservers)
            {
                initializationObservers = new List<IInitializationObserver>();
            }

            initializationObservers.Add(observer);
        }

        void Awake()
        {
            instance = this;

            if (null != initializationObservers)
            {
                foreach (IInitializationObserver observer in initializationObservers)
                {
                    observer.NotifyInitializationCompleted();
                }
            }
        }  

        public void ClearAllTiles()
        {
            Ground.ClearAllTiles();
            FoliageBack.ClearAllTiles();
            FoliageFront.ClearAllTiles();
            Terrain.ClearAllTiles();
            FoliageOnGround.ClearAllTiles();
        }

        public void RenderGroundTileAtPosition(TileRenderContext tileRenderContext)
        {
            RenderTileAtPosition(Ground, tileRenderContext);
        }   

        public void RenderFoliageBackTileAtPosition(TileRenderContext tileRenderContext)
        {
            RenderTileAtPosition(FoliageBack, tileRenderContext);
        }

        public void RenderFoliageFrontTileAtPosition(TileRenderContext tileRenderContext)
        {
            RenderTileAtPosition(FoliageFront, tileRenderContext);           
        }   

        public void RenderTerrainTileAtPosition(TileRenderContext tileRenderContext)
        {
            RenderTileAtPosition(Terrain, tileRenderContext);
        }    

        public void RenderFoliageOnGroundTileAtPosition(TileRenderContext tileRenderContext)
        {
            RenderTileAtPosition(FoliageOnGround, tileRenderContext);
        }

        private void RenderTileAtPosition(Tilemap tilemap, TileRenderContext tileRenderContext)
        {
            int x = tileRenderContext.X;
            int y = tileRenderContext.Y;

            tilemap.SetTile(new Vector3Int(x, y, 0), GetTileBySetNameAndIndex(tileRenderContext.TileSetName, tileRenderContext.TileName));
        }

        private Tile GetTileBySetNameAndIndex(string tileSetName, string tileName)
        {
            Dictionary<string, Sprite> spritesByName = CachingSpriteLoader.LoadSpritesByNameFromSpriteSetPath(TILESETS_RESOURCES_PATH, tileSetName);

            if (!spritesByName.ContainsKey(tileName))
            {
                return null;
            }

            Tile result = ScriptableObject.CreateInstance<Tile>();
            result.sprite = spritesByName[tileName];

            return result;
        }
    }
}