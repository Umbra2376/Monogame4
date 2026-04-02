using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Runtime.InteropServices;

namespace Monogame4
{
    public class Game1 : Game
    {
        float seconds;
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D bombTexture, difuseTexture;
        Rectangle screen, bombSize, difuseSize;
        SpriteFont timeFont;
        MouseState mouseState;
        SoundEffect explosion;
        SoundEffectInstance explosionInstance;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            screen = new Rectangle(0, 0, 800, 500);
            bombSize = new Rectangle(50, 50, 700, 400);
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 500;
            _graphics.ApplyChanges();
            seconds = 10;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            timeFont = Content.Load<SpriteFont>("DigitalFont");
            bombTexture = Content.Load<Texture2D>("bomb");
            explosion = Content.Load<SoundEffect>("explosion");
            explosionInstance = explosion.CreateInstance();
            difuseTexture = Content.Load<Texture2D>("difuse");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            seconds -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            mouseState = Mouse.GetState();
            difuseSize = new Rectangle(mouseState.X, mouseState.Y, 100, 100);
            if (mouseState.LeftButton == ButtonState.Pressed)
                seconds = 10f;
            if (seconds <= 0)
            {
                explosionInstance.Play();
                seconds = 0f;
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(bombTexture, bombSize, Color.White);
            _spriteBatch.DrawString(timeFont, seconds.ToString("00.0"), new Vector2(270, 200), Color.Black);
            _spriteBatch.Draw(difuseTexture, difuseSize, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
