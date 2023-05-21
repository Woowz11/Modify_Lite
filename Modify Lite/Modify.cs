using Modify_Lite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Woowz;

namespace Modify
{
    class Tile_Phyisc : Object
    {

    }

    class Tile_Properties : Object
    {
        public Tile_Phyisc Physic;
        public string Name = "new tile";
        bool Background;
        public static Tile_Properties New(string name, bool Background)
        {
            WO.Log("Tile Created! ["+name+"]");
            Tile_Properties TP = new Tile_Properties(name, Background);
            MO.All_Tiles_In_Game.Add(TP);
            return TP;
        }
        public static Tile_Properties Clone(Tile_Properties TP, string name, bool Background)
        {
            WO.Log("Tile Created! ["+name+"]");
            Tile_Properties TP_ = (Tile_Properties)TP.MemberwiseClone();
            TP_.Name = name;
            TP_.Background = Background;
            MO.All_Tiles_In_Game.Add(TP_);
            return TP_;
        }
        public Tile_Properties(string Name, bool Background = false)
        {
            this.Name = Name;
            this.Background = Background;
        }
    }
    class Tile_Info : Object
    {
        public Vector2 Position;
        public Tile_Properties Properties;
        public Tile_Info(Tile_Properties P, Vector2 position)
        {
            this.Position = (position == null ? Vector2.Zero : position);
            this.Properties = P;
        }
    }
    internal static class MO
    {
        public static List<Tile_Properties> All_Tiles_In_Game = new List<Tile_Properties>();
        public static List<Tile_Info> All_Tiles = new List<Tile_Info>();
        public static List<Tile_Info> All_Tiles_Background = new List<Tile_Info>();
        public static Vector2 MapSize;

        public static Tile_Properties GetTileInFiles(string name)
        {
            foreach (Tile_Properties tile in All_Tiles_In_Game)
            {
                if (tile.Name == name)
                {
                    return tile;
                }
            }
            WO.Log("Tiled not found! [" + name + "]");
            return null;
        }

        #region Tile Generation to Files
        public static void LoadTilesInGame()
        {
            Tile_Properties TP_Empty = Tile_Properties.New("Empty", false);
            Tile_Properties TP_Vacuum = Tile_Properties.New("Vacuum", true);

            Tile_Properties TP_Dirt = Tile_Properties.Clone(GetTileInFiles("Empty"),"Dirt",false);
            Tile_Properties TP_Water = Tile_Properties.Clone(GetTileInFiles("Vacuum"),"Water",true);
            WO.Log("Tiled generated!");
        }
        #endregion
        public static void GenerateGame(Vector2 MS, MainWindow MW)
        {
            WO.Log("Map generated with size [" + MS.x + " : " + MS.y + "]");
            MapSize = MS;
            for (int x = 0; x < MS.x; x++)
            {
                for (int y = 0; y < MS.y; y++)
                {
                    CreateGameTile(new Vector2(x * 16, y * 16), (Grid)((Grid)MW.FindName("MainGrid")).FindName("GameGrid"));
                }
            }
        }
        public static void CreateGameTileOne(Vector2 Position, Grid MG, bool Back)
        {
            float x = -16 + Position.x;
            float y = -16 + Position.y;
            Image Tile = new Image() { Name = "x_" + Position.x + "_y_" + Position.y + "_itsbackground_" + (Back ? "true" : "false"), Height = 48, Width = 48 };
            Tile.Margin = new System.Windows.Thickness(x, y, 0, 0);
            Tile.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            Tile.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            MG.Children.Add(Tile);

            Panel.SetZIndex(Tile, (int)(Position.x + Position.y * (Back ? -1 : 1)));

            if (Back)
            {
                All_Tiles_Background.Add(new Tile_Info(GetTileInFiles("Vacuum"),Position));
            }
            else
            {
                All_Tiles.Add(new Tile_Info(GetTileInFiles("Empty"),Position));
            }
            Tile.Source = (WO.GetRandom() > 0.5f ? WO.LoadTileTex("test") : WO.LoadTileTex("empty"));
        }
        public static void CreateGameTile(Vector2 Position, Grid MG)
        {
            CreateGameTileOne(Position, MG, false);
            CreateGameTileOne(Position, MG, true);
        }
    }
}
