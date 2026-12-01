using Microsoft.Xna.Framework;

namespace CStrike2D
{
    public class Tile
    {
        public const int TILE_SIZE = 32;
        public const byte NO_PROPERTY = 0;
        public const byte SOLID = 1;
        public const byte A_PLANT_SPOT = 2;
        public const byte B_PLANT_SPOT = 3;
        public const byte SAVE_SPOT = 4;
        public const byte CT_SPAWN_POINT = 5;
        public const byte T_SPAWN_POINT = 6;
        public const byte A_SITE_DEFENCE_POINT = 7;
        public const byte B_SITE_DEFENCE_POINT = 8;

        public Rectangle TileRect { get; private set; }
        public byte Property { get; private set; }
        public byte TileType { get; private set; }
        public int FCost { get; set; }
        public int GCost { get; set; }
        public int HCost { get; set; }

        public Tile(byte tileType, byte property, int col, int row, Rectangle mapArea)
        {
            TileType = tileType;
            Property = property;
            TileRect = new Rectangle(
                col * TILE_SIZE + mapArea.X,
                row * TILE_SIZE + mapArea.Y,
                TILE_SIZE,
                TILE_SIZE);
        }

        public void SetProperty(byte property)
        {
            Property = property;
        }

        public void SetTileType(byte tileType)
        {
            TileType = tileType;
        }
    }
}
