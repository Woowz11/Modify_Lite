using Modify_Lite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modify;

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

        public Vector2 Minus
        {
            get { return new Vector2(-1); }
        }
        public Vector2 One
        {
            get { return new Vector2(1); }
        }
        public Vector2 Right
        {
            get { return new Vector2(1, 0); }
        }
        public Vector2 Left
        {
            get { return new Vector2(0, 1); }
        }
        public Vector2 RightMinus
        {
            get { return new Vector2(-1, 0); }
        }
        public Vector2 LeftMinus
        {
            get { return new Vector2(0, -1); }
        }
        public Vector2 Two
        {
            get { return new Vector2(2); }
        }
        public Vector2 Zero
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
            Console.Write(message);
        }
    }
}
