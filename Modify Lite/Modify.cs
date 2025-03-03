using Modify_Lite;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Woowz;

namespace Modify
{
    class Tile_Phyisc : Object
    {
        public float Mass = 1;
    }

    class Tile_Properties : Object
    {
        public Tile_Phyisc Physic;
        public string Name = "new tile";
        public List<ImageSource> Textures = new List<ImageSource>();
        public string Texture = "test";
        public bool Background;
        public float BackgroundOpacity = 0.5f; /*от 1 до 0, 1=текстура полностью прозрачна*/
        public static Tile_Properties New(string name, bool Background, string texture)
        {
            WO.Log("Tile Created! [" + name.ToUpper() + "]" + (Background ? " [Background]" : ""));
            Tile_Properties TP = new Tile_Properties(name.ToUpper(), Background);
            MO.All_Tiles_In_Game.Add(TP);
            TP.Texture = texture.ToLower();
            return TP;
        }
        public static Tile_Properties Clone(Tile_Properties TP, string name, bool Background, string texture)
        {
            WO.Log("Tile Created! [" + name.ToUpper() + "]" + (Background ? " [Background]" : ""));
            Tile_Properties TP_ = (Tile_Properties)TP.MemberwiseClone();
            TP_.Name = name.ToUpper();
            TP_.Background = Background;
            MO.All_Tiles_In_Game.Add(TP_);
            TP_.Texture = texture.ToLower();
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
        public Image ImageTile;
        public float Pressive = 0;
        public float Temperature
        {
            get { return Temperature; }
            set { Temperature = value.ClampMin(-273.15f); }
        }
        public Tile_Info(Tile_Properties P, Vector2 position)
        {
            this.Position = (position == null ? Vector2.Zero : position);
            this.Properties = P;
        }
        public bool Background
        {
            get { return Properties.Background; }
            set { Properties.Background = value; }
        }

        public void Set(Tile_Properties TP)
        {
            Properties = TP;
            UpdateTexture();
        }
        public void Set(Tile_Info TP)
        {
            Properties = TP.Properties;
            Temperature = TP.Temperature;
            UpdateTexture();

        }

        public void UpdateTexture(bool heibhor = false)
        {

            bool ItsBackground = Properties.Background;
            if (ItsBackground)
            {
                ImageTile.Opacity = 1 - MO.GetTile(Position, false).Properties.BackgroundOpacity.Clamp();
            }
            MO.LoadTileTexture(this);
            if (!heibhor)
            {
                MO.GetTile(Position, !Background).UpdateTexture(true);
            }
        }
    }
    internal static class MO
    {
        public static List<Tile_Properties> All_Tiles_In_Game = new List<Tile_Properties>();
        public static List<Tile_Info> All_Tiles = new List<Tile_Info>();
        public static List<Tile_Info> All_Tiles_Background = new List<Tile_Info>();
        public static Vector2 MapSize;
        public static Tile_Info[] Selected = new Tile_Info[2];
        public static Vector2 MousePosition = Vector2.Zero;

        public static void MouseEnterEvent(object sender, System.Windows.Input.MouseEventArgs e)
        {
            string[] data = ((Image)sender).Name.Split('_');
            int x = int.Parse(data[1]);
            int y = int.Parse(data[3]);
            Vector2 pos = new Vector2(x, y);
            MousePosition = pos;
            Selected[0] = GetTile(pos, true);
            Selected[1] = GetTile(pos, false);
        }

        public static void MousePressedEvent(MouseButton MB)
        {
            SetTile(MousePosition, (MB == MouseButton.Left ? GetTileInFiles("Dirt") : GetTileInFiles("Water")));
        }

        public static Vector2 GetPosition(this Tile_Info TI)
        {
            return TI.Position;
        }
        public static void SetTile(Vector2 Position, Tile_Info TI)
        {
            GetTile(Position, TI.Background).Set(TI);
        }
        public static void SetTile(Vector2 Position, Tile_Properties TI)
        {
            GetTile(Position, TI.Background).Set(TI);
        }
        public static Tile_Info ChangePosition(this Tile_Info TI, Vector2 Position, Tile_Properties ReplaceToThis = null)
        {
            Tile_Info TI_2 = GetTile(Position, TI.Background);
            Tile_Properties TP_Save = TI.Properties;
            Tile_Properties TP_2_Save = TI_2.Properties;
            TI_2.Set(TP_Save);
            TI.Set((ReplaceToThis == null ? TP_2_Save : ReplaceToThis));
            return TI_2;
        }
        public static Tile_Info GetTile(Vector2 Position, bool Background = false)
        {
            List<Tile_Info> LTF = (Background ? All_Tiles_Background : All_Tiles);
            return LTF[Position.yi + (MapSize.yi * Position.xi)];
        }
        public static Tile_Properties GetTileInFiles(string name)
        {
            name = name.ToUpper();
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
        public static void LoadTileTexture(Tile_Info TI)
        {
            if (Application.Current != null)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    TI.ImageTile.Source = TI.Properties.Textures[new Random().Next(0, TI.Properties.Textures.Count)];
                });
            }
        }
        public static Dictionary<string, ImageSource> GetAllTexturesInFiles()
        {
            Dictionary<string, ImageSource> LIS = new Dictionary<string, ImageSource>();
            List<UnmanagedMemoryStream> Files = WO.GetAllResources<UnmanagedMemoryStream>("resources/blocks/");
            List<string> FilesN = WO.GetAllResourcesNames("resources/blocks/");

            for (int i = 0; i < Files.Count; i++)
            {
                UnmanagedMemoryStream UMS = Files[i];
                string name = FilesN[i];
                MemoryStream ms1 = new MemoryStream();
                UMS.CopyTo(ms1);
                BitmapImage bmi = new BitmapImage();
                bmi.BeginInit();
                bmi.StreamSource = new MemoryStream(ms1.ToArray());
                bmi.EndInit();
                LIS.Add(name.Replace("resources/blocks/", "").Replace(".png", ""), bmi);
            }

            return LIS;
        }
        public static void LoadToTilesTextures()
        {
            Dictionary<string, ImageSource> LIS = GetAllTexturesInFiles();
            foreach (Tile_Properties tile in All_Tiles_In_Game)
            {
                string texture = (tile.Texture.IsEmpty() ? "error" : tile.Texture);
                List<ImageSource> IS = new List<ImageSource>();
                for (int i = 0; i < LIS.Count; i++)
                {
                    string name = LIS.Keys.ElementAt(i);
                    if (tile.Texture == name.Replace("0", "").Replace("1", "").Replace("2", "").Replace("3", "").Replace("4", "").Replace("5", "").Replace("6", "").Replace("7", "").Replace("8", "").Replace("9", ""))
                    {
                        IS.Add(LIS.Values.ElementAt(i));
                    }
                }
                tile.Textures = IS;
            }
            WO.Log("All Textures Loaded to Tiles!");
        }
        #region Tile Generation to Files
        public static void LoadTilesInGame()
        {
            Tile_Properties TP_Empty = Tile_Properties.New("EMPTY", false, "empty");
            Tile_Properties TP_Vacuum = Tile_Properties.New("VACUUM", true, "empty");

            Tile_Properties TP_Dirt = Tile_Properties.Clone(GetTileInFiles("EMPTY"), "DIRT", false, "dirt");
            TP_Dirt.BackgroundOpacity = 0.8f;
            Tile_Properties TP_Water = Tile_Properties.Clone(GetTileInFiles("VACUUM"), "WATER", true, "water");

            LoadToTilesTextures();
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
        public static void CreateMouseTiles(Vector2 Position, Grid MG)
        {
            Image Tile = new Image() { Name = "x_" + (Position.x / 16) + "_y_" + (Position.y / 16) + "_event", Height = 16, Width = 16 };
            Tile.Margin = new System.Windows.Thickness(Position.x, Position.y, 0, 0);
            Tile.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            Tile.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            MG.Children.Add(Tile);
            Panel.SetZIndex(Tile, int.MaxValue);
            Tile.Source = WO.LoadImage("Resources/empty");
            Tile.MouseEnter += MouseEnterEvent;
        }
        public static void CreateGameTileOne(Vector2 Position, Grid MG, bool Back)
        {
            string DefaultSolid = "Empty";/*Empty*/
            string DefaultNotSolid = "Vacuum";/*Vacuum*/
            float x = -16 + Position.x;
            float y = -16 + Position.y;
            Image Tile = new Image() { Name = "x_" + (Position.x / 16) + "_y_" + (Position.y / 16) + "_itsbackground_" + (Back ? "true" : "false"), Height = 48, Width = 48 };
            Tile.Margin = new System.Windows.Thickness(x, y, 0, 0);
            Tile.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            Tile.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            MG.Children.Add(Tile);

            Panel.SetZIndex(Tile, (int)(Position.x + Position.y * (Back ? 1 : -1) + (Back ? 10 : 0)));
            Tile_Info TI = new Tile_Info(GetTileInFiles(Back ? DefaultNotSolid : DefaultSolid), new Vector2(Position.x / 16, Position.y / 16));
            TI.ImageTile = Tile;
            if (Back)
            {
                All_Tiles_Background.Add(TI);
            }
            else
            {
                All_Tiles.Add(TI);
            }
            TI.UpdateTexture(true);
        }
        public static void Update(object source, EventArgs e)
        {
            if (WO.MousePressed(MouseButton.Left))
            {
                MousePressedEvent(MouseButton.Left);
            }
            if (WO.MousePressed(MouseButton.Right))
            {
                MousePressedEvent(MouseButton.Right);
            }
        }
        public static void CreateGameTile(Vector2 Position, Grid MG)
        {
            CreateGameTileOne(Position, MG, false);
            CreateGameTileOne(Position, MG, true);
            CreateMouseTiles(Position, MG);
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 0, 0, 1);
            timer.Tick += Update;
            timer.Start();
        }
    }
}
