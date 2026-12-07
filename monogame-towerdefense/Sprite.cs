using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace monogame_towerdefense
{
    internal class Sprite
    {
        //Atributes
        public Texture2D Texture { get; set; }
        public Vector2 Position { get; set; }
        public float Scale { get; set; }
        public Rectangle Bounds => new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            (int)(Texture.Width * Scale),
            (int)(Texture.Height * Scale)
        );

        //Constructor
        public Sprite(Texture2D texture, Vector2 position, float scale = 1f)
        {
            Texture = texture;
            Position = position;
            Scale = scale;
        }
    }
}