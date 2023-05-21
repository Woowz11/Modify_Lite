using Modify;
using Modify_Lite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Woowz
{
    class Vector2 : Object
    {
        public float x, y;
        public float X
        {
            get { return x; }
            set { x = value; }
        }
        public float Y
        {
            get { return y; }
            set { y = value; }
        }
        public int xi
        {
            get { return (int)x; }
            set { x = value; }
        }
        public int yi
        {
            get { return (int)y; }
            set { y = value; }
        }
        public uint xu
        {
            get { return (uint)x; }
            set { x = value; }
        }
        public uint yu
        {
            get { return (uint)y; }
            set { y = value; }
        }

        public static Vector2 Minus
        {
            get { return new Vector2(-1); }
        }
        public static Vector2 One
        {
            get { return new Vector2(1); }
        }
        public static Vector2 Right
        {
            get { return new Vector2(1, 0); }
        }
        public static Vector2 Left
        {
            get { return new Vector2(0, 1); }
        }
        public static Vector2 RightMinus
        {
            get { return new Vector2(-1, 0); }
        }
        public static Vector2 LeftMinus
        {
            get { return new Vector2(0, -1); }
        }
        public static Vector2 Two
        {
            get { return new Vector2(2); }
        }
        public static Vector2 Zero
        {
            get { return new Vector2(0); }
        }

        public Vector2(float xy)
        {
            this.x = xy;
            this.y = xy;
        }
        public Vector2(int xy)
        {
            this.x = xy;
            this.y = xy;
        }

        public Vector2(uint xy)
        {
            this.x = xy;
            this.y = xy;
        }

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
        public Vector2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public Vector2(uint x, uint y)
        {
            this.x = x;
            this.y = y;
        }
    }
    internal static class WO
    {   
        public static float Clamp(this float f, float min, float max)
        {
            return (f < min) ? min : (f > max ? max : f);
        }
        public static float Clamp(this float f, float max)
        {
            return (f < 0) ? 0 : (f > max ? max : f);
        }
        public static float Clamp(this float f)
        {
            return (f < 0) ? 0 : (f > 1 ? 1 : f);
        }
        public static float GetRandom()
        {
            Random r = new Random();
            float r1 = (float)r.NextDouble();
            return r1;
        }
        public static ImageSource LoadTileTex(string name)
        {
            return LoadTileTexture(name);
        }
        public static ImageSource LoadTileTexture(string name)
        {
            return LoadImage("Resources/Blocks/" + name);
        }
        public static ImageSource LoadImage(string path)
        {
            BitmapImage BI = new BitmapImage(new Uri("pack://application:,,,/" + path + ".png"));
            RenderOptions.SetBitmapScalingMode(BI, BitmapScalingMode.NearestNeighbor);
            return BI;
        }
        public static void Write(object messange)
        {
            Log(messange);
        }
        public static void Print(object messange)
        {
            Log(messange);
        }
        public static void Log(object message)
        {
            Console.WriteLine(message);
        }
    }
}
