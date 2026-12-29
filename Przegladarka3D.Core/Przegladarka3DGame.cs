using Przegladarka3D.Core.Localization;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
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
        TextureManager _texturemgr;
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
            _texturemgr = new(Content,_graphicsDeviceManager.GraphicsDevice);                        
            _scenemgr = new(_graphicsDeviceManager.GraphicsDevice);
            _guimgr = new(_graphicsDeviceManager.GraphicsDevice);

            _scenemgr.Init();
            _guimgr.Init();
            this.Window.ClientSizeChanged += OnClientSizeChanged;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _texturemgr.Init();
            _texturemgr.CreateTextureFromExist("UI","RDL_base",new Rectangle(0,0,200,100),new Rectangle(460,519,26,23),new Rectangle(0,0,3,3));
            var txtlist = _texturemgr.Texture2Dlist;
            var fontlist = _texturemgr.FontList;
            _guimgr.AddElement(new RollDownList("Witam w podziemiach",fontlist[0],new Rectangle(0,0,txtlist["RDL_base"].Width,txtlist["RDL_base"].Height),txtlist["RDL_base"],0));
            base.LoadContent();
        }

        protected override void UnloadContent()
        {
            _texturemgr?.Dispose();
            base.UnloadContent();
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
