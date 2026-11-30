using Przegladarka3D.Core.Localization;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Przegladarka3D.Core.Scene;
using Przegladarka3D.Core.Gui;

namespace Przegladarka3D.Core
{
    public class Przegladarka3DGame : Game
    {
        GraphicsDeviceManager graphicsDeviceManager;
        SceneManager _scenemgr;
        GuiManager _guimgr;
        InputManager _inputmgr;
        Entity bryla;

        public Przegladarka3DGame()
        {
            graphicsDeviceManager = new GraphicsDeviceManager(this);
            Services.AddService(typeof(GraphicsDeviceManager), graphicsDeviceManager);
            Content.RootDirectory = "Content";
            // Configure screen orientations.
            graphicsDeviceManager.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
            _inputmgr = new();
        }

        /// <summary>
        /// Initializes the game, including setting up localization and adding the 
        /// initial screens to the ScreenManager.
        /// </summary>
        protected override void Initialize()
        {
            IsMouseVisible = true;
            graphicsDeviceManager.PreferMultiSampling= true;
            this.Window.AllowUserResizing = true;
            _scenemgr = new(graphicsDeviceManager.GraphicsDevice);
            _guimgr = new(graphicsDeviceManager.GraphicsDevice);
            List<CultureInfo> cultures = LocalizationManager.GetSupportedCultures();
            var languages = new List<CultureInfo>();
            for (int i = 0; i < cultures.Count; i++)
            {
                languages.Add(cultures[i]);
            }
            var selectedLanguage = LocalizationManager.DEFAULT_CULTURE_CODE;
            LocalizationManager.SetCulture(selectedLanguage);
            
            _scenemgr.Init();
            _guimgr.Init();
            base.Initialize();
        }

        /// <summary>
        /// Loads game content, such as textures and particle systems.
        /// </summary>
        protected override void LoadContent()
        {
            bryla = new("/run/media/andrzei/Zaraza/Repozytorium/CSharpGame/model/teapot_bin.stl", _scenemgr._konwerter);
            _scenemgr.Entitytest.Add(bryla);
            Texture2D WindowsBase = Content.Load<Texture2D>("Window_Base");
            SpriteFont font1 = Content.Load<SpriteFont>("W95F");
            _guimgr.AddElement(new RollDownList(new Rectangle(0,0,300,100),new Vector2(0,0),WindowsBase,font1,0));
            base.LoadContent();
        }

        /// <summary>
        /// Updates the game's logic, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for game updates.
        /// </param>
        protected override void Update(GameTime gameTime)
        {
            // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
                || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
             // TODO: Add your update logic here
            _inputmgr.Update(gameTime);
            _scenemgr.Update(_inputmgr);
            //_guimgr.Update(_inputmgr);
            base.Update(gameTime);
        }

        /// <summary>
        /// Draws the game's graphics, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for rendering.
        /// </param>
        protected override void Draw(GameTime gameTime)
        {
            _scenemgr.Draw();
            _guimgr.Draw();
            base.Draw(gameTime);
        }
    }
}
