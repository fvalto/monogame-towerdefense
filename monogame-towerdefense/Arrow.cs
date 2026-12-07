using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace monogame_towerdefense;

internal class Arrow : Sprite
{
    
    public Vector2 Velocity { get; set; }

    //constructor
    public Arrow(Texture2D texture, Vector2 position, Vector2 velocity, float scale = 1f)
        : base(texture, position, scale)
    {
        Velocity = velocity;
    }

    //sStandarize movement speed using deltatime
    public void Update(float deltaTime)
    {
        Position += Velocity * deltaTime;
    }

    //draw constructor
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Position, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
    }
}