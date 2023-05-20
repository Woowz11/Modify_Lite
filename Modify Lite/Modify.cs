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
    internal static class MO
    {
        public static void GenerateGame(Vector2 MapSize, MainWindow MW)
        {
            WO.Log("Map generated with size [" + MapSize.x + " : " + MapSize.y + "]");
            for (int x = 0; x < MapSize.x; x++)
            {
                for (int y = 0; y < MapSize.y; y++)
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
            Tile.Source = (WO.GetRandom()>0.5f?WO.LoadTileTex("test"):WO.LoadTileTex("empty"));
            Tile.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            Tile.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            MG.Children.Add(Tile);

            Panel.SetZIndex(Tile, (int)(Position.x + Position.y * (Back ? -1 : 1)));
        }
        public static void CreateGameTile(Vector2 Position, Grid MG)
        {
            CreateGameTileOne(Position, MG, false);
            CreateGameTileOne(Position, MG, true);
        }
    }
}
