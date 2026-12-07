using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Reflection.PortableExecutable;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace monogame_towerdefense;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    //PLAYER
    private Sprite _playerSprite;

    //WALL PROPERTIES
    private Texture2D _wall;
    private float _wallHealth = 100f;
    private const float WallDamagePerHit = 25f;
    private bool _wallBreached = false;
    // GOBLIN PROPERTIES
    private Texture2D _goblin;
    private readonly List<Goblin> _enemies = new();
    private readonly Random _rng = new();
    private float _enemySpeed = 150f;
    private float _spawnCooldown = 0.5f;
    private const float SpawnInterval = 2.0f; // spawn a goblin every 2 seconds

    //ARROWS PROPERTIES
    private Texture2D _arrow;
    private readonly List<Arrow> _arrows = new();
    private float _arrowSpeed = 450f;
    private float _attackCooldown = 0f;
    private const float AttackInterval = 1.5f;

    //KILL COUNTER
    private SpriteFont _killCountHud;
    private int _defeatedEnemies = 0;

    //SOUND EFFECTS
    private SoundEffect _bowShotSound;
    private SoundEffect _enemyHitSound;
    private SoundEffect _grassSteps;
    private SoundEffectInstance _grassStepsInstance;
    private SoundEffect _goblinLaugh;
    private SoundEffect _wallHitSound;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        //Load Player
        Texture2D playerTexture = Content.Load<Texture2D>("player");
        _playerSprite = new Sprite(playerTexture, Vector2.Zero, 1f);
        //load wall
        _wall = Content.Load<Texture2D>("wall");
        //load goblin
        _goblin = Content.Load<Texture2D>("goblin");
        //load arrow
        _arrow = Content.Load<Texture2D>("arrow");
        //kill counter
        _killCountHud = Content.Load<SpriteFont>("killCount");
        //sound effects
        _bowShotSound = Content.Load<SoundEffect>("bow-shot");
        _enemyHitSound = Content.Load<SoundEffect>("hit");
        _goblinLaugh = Content.Load<SoundEffect>("goblin-laugh");
        _wallHitSound = Content.Load<SoundEffect>("hammer-smash");
        //steps as instance not to repeat it
        _grassSteps = Content.Load<SoundEffect>("steps-grass");
        _grassStepsInstance = _grassSteps.CreateInstance();
        _grassStepsInstance.IsLooped = true;

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        //UPDATE LOGIC, TO TRACK THINGS HAPPENING EVERY SECOND
        //check early if wall is breached
        if (_wallBreached)
        {
            base.Update(gameTime);
            return;
        }

        //keyboard and player position
        KeyboardState state = Keyboard.GetState();
        Vector2 pos = _playerSprite.Position;


        //track moving player to display sound after
        bool isMoving = false;

        //If key W is push, moves up (Subtract from Y axis)
        if (state.IsKeyDown(Keys.W))
        {
            pos.Y -= 2f;
            isMoving = true;
        }

        //If key S is push, moves up (Add to Y axis)
        if (state.IsKeyDown(Keys.S))
        {
            pos.Y += 2f;
            isMoving = true;
        }

        //display soundeffect if moving
        if (isMoving)
        {
            if (_grassStepsInstance.State != SoundState.Playing)
            {
                _grassStepsInstance.Play();
            }
        }
        else if (_grassStepsInstance.State == SoundState.Playing)
        {
            _grassStepsInstance.Stop();
        }

        //get actual position for player
        _playerSprite.Position = pos;

        //PLAYER ATTACK LOGIC
        //cooldown for attack
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_attackCooldown > 0f)
            _attackCooldown -= dt;

        //If key Space is pushed, attacks (also if cooldown time is zero)
            if (state.IsKeyDown(Keys.Space) && _attackCooldown <= 0f)
            {
                //play bow attack sound effect
                _bowShotSound.Play();

                //determine position to spawn arrow
                Vector2 spawnPos = new Vector2(
                    _playerSprite.Position.X + _playerSprite.Texture.Width * _playerSprite.Scale,
                    _playerSprite.Position.Y + _playerSprite.Texture.Height * _playerSprite.Scale / 2f
                );

                //determine velocity for arrow
                Vector2 velocity = new Vector2(_arrowSpeed, 0f);
                _arrows.Add(new Arrow(_arrow, spawnPos, velocity, 1f));

                //reset cooldown
                _attackCooldown = AttackInterval;
            }

        int wallPosition = GraphicsDevice.Viewport.Width / 6;

        //spawn enemies on a timer
        if (_spawnCooldown > 0f)
            _spawnCooldown -= dt;

        //spawn enemy at random position in Y axis
        if (_spawnCooldown <= 0f)
        {
            int maxY = Math.Max(10, GraphicsDevice.Viewport.Height - _goblin.Height - 10);
            float spawnY = _rng.Next(10, maxY);
            Vector2 spawnPos = new Vector2(GraphicsDevice.Viewport.Width + 10f, spawnY);
            Vector2 enemyVel = new Vector2(-_enemySpeed, 0f);

            _enemies.Add(new Goblin(_goblin, spawnPos, enemyVel, scale: 1f));
            _goblinLaugh.Play();
            _spawnCooldown = SpawnInterval;
        }

        //move enemies left toward the wall
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            _enemies[i].Update(dt);

            //reached the wall: remove enemy and deal damage to the wall
            if (_enemies[i].Position.X <= wallPosition + 16f)
            {
                _wallHealth = Math.Max(0f, _wallHealth - WallDamagePerHit);
                _wallHitSound.Play();
                _enemies.RemoveAt(i);
                if (_wallHealth <= 0.4f)
                {
                    _wallHealth = 0f;
                    _wallBreached = true;
                }
            }
        }

        //Move arrows, check goblin hits, and remove off-screen arrows
        for (int i = _arrows.Count - 1; i >= 0; i--)
        {
            _arrows[i].Update(dt);

            if (_arrows[i].Position.X > GraphicsDevice.Viewport.Width + 50f)
            {
                _arrows.RemoveAt(i);
                continue;
            }

            //create arrow hit tracker
            bool arrowHit = false;

            //if arrow hits the enemy: display sound effect, remove enemy, add to kill count
            for (int j = _enemies.Count - 1; j >= 0; j--)
            {
                if (_arrows[i].Bounds.Intersects(_enemies[j].Bounds))
                {
                    _enemyHitSound.Play();
                    _enemies.RemoveAt(j);
                    _defeatedEnemies++;
                    arrowHit = true;
                    break;
                }
            }

            //if arrow hits enemy, remove arrow
            if (arrowHit)
            {
                _arrows.RemoveAt(i);
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DarkSeaGreen);
        _spriteBatch.Begin();

        //DRAW LOGIC

        //draw player close to the left border
        _spriteBatch.Draw(_playerSprite.Texture, _playerSprite.Position, null, Color.White);
        
        //repeat wall brick to form a wall
        for (int y = 0; y < GraphicsDevice.Viewport.Height; y += 20) 
        {
            _spriteBatch.Draw(_wall, new Rectangle((GraphicsDevice.Viewport.Width / 6) - 4, y, 20, 20), Color.White);
        }

        //draw arroes
        foreach (Arrow arrow in _arrows)
        {
            arrow.Draw(_spriteBatch);
        }

        //draw enemies
        foreach (Goblin goblin in _enemies)
        {
            _spriteBatch.Draw(goblin.Texture, goblin.Position, null, Color.White, 0f, Vector2.Zero, goblin.Scale, SpriteEffects.None, 0f);
        }

        //draw kill count
        string kilCountText = $"Defeated: {_defeatedEnemies}";
        Vector2 textSize = _killCountHud.MeasureString(kilCountText);
        float centerX = (GraphicsDevice.Viewport.Width - textSize.X) / 2f;
        _spriteBatch.DrawString(_killCountHud, kilCountText, new Vector2(centerX + 2f, 12f), Color.Black);
        _spriteBatch.DrawString(_killCountHud, kilCountText, new Vector2(centerX, 10f), Color.White);

        //wall health display
        string wallText = $"Wall: {_wallHealth:0.0}%";
        Color wallColor = _wallHealth > 35f ? Color.White : Color.Red;
        _spriteBatch.DrawString(_killCountHud, wallText, new Vector2(16f, 12f), Color.Black);
        _spriteBatch.DrawString(_killCountHud, wallText, new Vector2(14f, 10f), wallColor);
        
        //If wall breached, stop game and display fail message!
        if (_wallBreached)
        {
            string breachedText = "WALL BREACHED!\n Press ESC to end game";
            Vector2 breachedSize = _killCountHud.MeasureString(breachedText);
            Vector2 breachedPos = new Vector2(
                (GraphicsDevice.Viewport.Width - breachedSize.X) / 2f,
                (GraphicsDevice.Viewport.Height - breachedSize.Y) / 2f
            );

            _spriteBatch.DrawString(_killCountHud, breachedText, breachedPos + new Vector2(2f, 2f), Color.Black);
            _spriteBatch.DrawString(_killCountHud, breachedText, breachedPos, Color.Crimson);
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
