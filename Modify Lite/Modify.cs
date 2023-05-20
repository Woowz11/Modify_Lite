using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Woowz;

namespace Modify
{
    internal static class MO
    {
        public static void GenerateGame(Vector2 MapSize)
        {
            WO.Log("Map generated with size [" + MapSize.x + " : " + MapSize.y + "]");
            for (int x = 0; x < MapSize.x; x++)
            {
                for (int y = 0; y < MapSize.y; y++)
                {
                    CreateGameTile(new Vector2(x*16,y*16));
                }
            }
        }
        public static void CreateGameTile(Vector2 Position)
        {
            float x = -16+Position.x;
            float y = -16+Position.y;
            WO.Log(x+" "+y);
        }
    }
}
