using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace monogame_towerdefense;

internal class Goblin : Sprite
{
    //Attributes
    public Vector2 Velocity { get; set; }

    //Constructor
    public Goblin(Texture2D texture, Vector2 position, Vector2 velocity, float scale = 1f)
        : base(texture, position, scale)
    {
        Velocity = velocity;
    }

    //Standarize movement speed using deltatime
    public void Update(float deltaTime)
    {
        Position += Velocity * deltaTime;
    }
}