using System;
using Microsoft.Xna.Framework;

namespace CStrike2D
{
    public class RayCast
    {
        public RayCastResult RayCastMethod(Vector2 emitPos, Vector2 directionVect, float rayLineLength, Tile[,] tileMap, Rectangle mapArea, float angle)
        {
            RayCastResult result = new RayCastResult();

            if (rayLineLength == 0f)
            {
                result.CollisionPos = emitPos;
                result.IsColliding = IsVectorAccessible(emitPos, tileMap);
                return result;
            }

            directionVect.Normalize();
            Vector2[] points = GetPointsOnRay(emitPos, emitPos + directionVect * rayLineLength);

            if (points.Length == 0)
            {
                result.CollisionPos = emitPos;
                return result;
            }

            int index = points[0] != emitPos ? points.Length - 1 : 0;
            int step = points[0] != emitPos ? -1 : 1;

            while (index >= 0 && index < points.Length)
            {
                Vector2 point = points[index];
                if (!IsVectorAccessible(point, tileMap))
                {
                    result.CollisionPos = point;
                    result.IsColliding = true;
                    return result;
                }

                index += step;
            }

            result.CollisionPos = points[points.Length - 1];
            return result;
        }

        private static bool IsVectorAccessible(Vector2 point, Tile[,] tileMap)
        {
            int tileX = (int)Math.Floor(point.X / Tile.TILE_SIZE);
            int tileY = (int)Math.Floor(point.Y / Tile.TILE_SIZE);

            if (tileX < 0 || tileY < 0 || tileX >= tileMap.GetLength(0) || tileY >= tileMap.GetLength(1))
            {
                return false;
            }

            Tile tile = tileMap[tileX, tileY];
            return tile != null && tile.Property != Tile.SOLID;
        }

        private static Vector2[] GetPointsOnRay(Vector2 point1, Vector2 point2)
        {
            bool steep = Math.Abs(point2.Y - point1.Y) >= Math.Abs(point2.X - point1.X);

            if (steep)
            {
                point1 = new Vector2(point1.Y, point1.X);
                point2 = new Vector2(point2.Y, point2.X);
            }

            if (point1.X > point2.X)
            {
                Vector2 temp = point1;
                point1 = point2;
                point2 = temp;
            }

            Vector2 difference = new Vector2(point2.X - point1.X, Math.Abs(point2.Y - point1.Y));
            int length = (int)Math.Ceiling(Math.Abs(point2.X - point1.X));
            Vector2[] points = new Vector2[length];
            int error = 0;
            float currentY = point1.Y;
            float yChange = point1.Y > point2.Y ? -1f : 1f;

            for (int currentX = 0; currentX < length; currentX++)
            {
                points[currentX] = steep
                    ? new Vector2(currentY, currentX + point1.X)
                    : new Vector2(currentX + point1.X, currentY);

                error += (int)difference.Y;
                if (error * 2 >= difference.X)
                {
                    currentY += yChange;
                    error -= (int)difference.X;
                }
            }

            return points;
        }
    }

    public class RayCastResult
    {
        public bool IsColliding { get; set; }
        public Vector2 CollisionPos { get; set; }
    }
}
