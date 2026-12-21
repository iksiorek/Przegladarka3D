using Przegladarka3D.Core.Localization;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Przegladarka3D.Core.Scene;
using Przegladarka3D.Core.Gui;
using System;

namespace Przegladarka3D.Core
{
    public class Przegladarka3DGame : Game
    {
        GraphicsDeviceManager _graphicsDeviceManager;
        SceneManager _scenemgr;
        GuiManager _guimgr;
        InputManager _inputmgr;
        Entity _bryla;

        public Przegladarka3DGame()
        {
            _graphicsDeviceManager = new GraphicsDeviceManager(this);
            Services.AddService(typeof(GraphicsDeviceManager), _graphicsDeviceManager);
            Content.RootDirectory = "Content";
            _graphicsDeviceManager.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
        }

        protected override void Initialize()
        {
            IsMouseVisible = true;
            _graphicsDeviceManager.PreferMultiSampling= true;
            this.Window.AllowUserResizing = true;

            _inputmgr = new();
            _scenemgr = new(_graphicsDeviceManager.GraphicsDevice);
            _guimgr = new(_graphicsDeviceManager.GraphicsDevice);
            
            _scenemgr.Init();
            _guimgr.Init();
            this.Window.ClientSizeChanged += OnClientSizeChanged;
            base.Initialize();
        }

        protected override void LoadContent()
        {
        // TO DO: poprawic tak to nie ma byc.
            //_bryla = new("/run/media/andrzei/Pr_ca/Repozytorium/Przegladarka3D/model/teapot_bin.stl", _scenemgr._konwerter);
            //_scenemgr.Entitytest.Add(_bryla);
            Texture2D WindowsBase = Content.Load<Texture2D>("Pliki_button_1");
            _guimgr.AddElement(new RollDownList(new Rectangle(0,0,WindowsBase.Width,WindowsBase.Height),new Vector2(0,0),WindowsBase,0));
            base.LoadContent();
        }

        private void OnClientSizeChanged(object sender, EventArgs e)
        {
            if (Window.ClientBounds.Width <= 0 || Window.ClientBounds.Height <= 0)
                return;
            _graphicsDeviceManager.PreferredBackBufferWidth = Window.ClientBounds.Width;
            _graphicsDeviceManager.PreferredBackBufferHeight = Window.ClientBounds.Height;
            _graphicsDeviceManager.ApplyChanges();
            _scenemgr.UpdateProjection();
        }

        protected override void Update(GameTime gameTime)
        {
            _inputmgr.Update(gameTime);
            _scenemgr.Update(_inputmgr);
            _guimgr.Update(_inputmgr);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            _scenemgr.Draw();
            _guimgr.Draw();
            base.Draw(gameTime);
        }
    }
}
