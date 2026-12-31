using Przegladarka3D.Core.Localization;
using Microsoft.Xna.Framework.Graphics;
using System.Globalization;
using Microsoft.Xna.Framework;
using Przegladarka3D.Core.Scene;
using Przegladarka3D.Core.Gui;
using NativeFileDialogSharp;
using System;

namespace Przegladarka3D.Core
{
	public class Przegladarka3DGame : Game
	{
		GraphicsDeviceManager _graphicsDeviceManager;
		SceneManager _sceneManager;
		GuiManager _guiManager;
		InputManager _inputManager;
		TextureManager _textureManager;
		ConverterReader _converter;
		Camera _camera;
		ColorPicker _colorPicker;
		ScalePanel _scalePanel;
		AlphaPanel _alphaPanel;
		CameraPanel _cameraPanel;

		public Przegladarka3DGame()
		{
			_graphicsDeviceManager = new GraphicsDeviceManager(this);
			Services.AddService(typeof(GraphicsDeviceManager),_graphicsDeviceManager);
			Content.RootDirectory = "Content";
			_graphicsDeviceManager.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
		}

		protected override void Initialize()
		{
			IsMouseVisible = true;
			_graphicsDeviceManager.PreferMultiSampling = true;
			Window.AllowUserResizing = true;

			_inputManager = new();
			_textureManager = new(Content,_graphicsDeviceManager.GraphicsDevice);
			_converter = new();
			_camera = new();
			_sceneManager = new(_graphicsDeviceManager.GraphicsDevice,_camera);
			_guiManager = new(_graphicsDeviceManager.GraphicsDevice);

			_sceneManager.Init();
			_guiManager.Init(_converter,_sceneManager);
			Window.ClientSizeChanged += OnClientSizeChanged;
			base.Initialize();
		}

		protected override void LoadContent()
		{
			_textureManager.Init();

			RollDownList fileMenu = new RollDownList("Plik",_textureManager.FontMenu,new Rectangle(0,0,60,25),_textureManager,0);
			fileMenu.EntryWidth = 140;
			fileMenu.AddEntry("Otworz plik",OpenFile);
			fileMenu.AddEntry("Zamknij",() => Exit());
			_guiManager.AddElement(fileMenu);

			RollDownList viewMenu = new RollDownList("Wyglad",_textureManager.FontMenu,new Rectangle(60,0,60,25),_textureManager,0);
			viewMenu.EntryWidth = 140;
			viewMenu.AddEntry("Motyw blekitny",() => _sceneManager.SetBackground(new Color(235,245,255),new Color(140,190,235)));
			viewMenu.AddEntry("Motyw ciemny",() => _sceneManager.SetBackground(new Color(45,55,80),Color.Black));
			viewMenu.AddEntry("Motyw cieply",() => _sceneManager.SetBackground(new Color(240,150,70),new Color(60,25,15)));
			viewMenu.AddEntry("Kolor bryly",() => _guiManager.ShowPanel(_colorPicker));
			viewMenu.AddEntry("Tecza",ToggleRainbow);
			viewMenu.AddEntry("Przezroczystosc",() => _guiManager.ShowPanel(_alphaPanel));
			viewMenu.AddEntry("Skala",() => _guiManager.ShowPanel(_scalePanel));
			viewMenu.AddEntry("Ustawienia kamery",() => _guiManager.ShowPanel(_cameraPanel));
			viewMenu.AddEntry("Randomizuj",() => _guiManager.Randomize());
			viewMenu.AddEntry("Tryb PS1",() => _sceneManager.Ps1Mode = !_sceneManager.Ps1Mode);
			_guiManager.AddElement(viewMenu);

			RollDownList optionsMenu = new RollDownList("Opcje",_textureManager.FontMenu,new Rectangle(120,0,60,25),_textureManager,0);
			optionsMenu.EntryWidth = 140;
			optionsMenu.AddEntry("Domyslne",ResetSettings);
			_guiManager.AddElement(optionsMenu);

			_colorPicker = new ColorPicker(_textureManager.FontPanelTitle,_textureManager.FontRow,new Rectangle(10,260,220,130),_textureManager,10,color => _guiManager.SetColor(color));
			_scalePanel = new ScalePanel(_textureManager.FontPanelTitle,_textureManager.FontRow,new Rectangle(10,260,200,130),_textureManager,10,value => _guiManager.SetScale(value));
			_alphaPanel = new AlphaPanel(_textureManager.FontPanelTitle,_textureManager.FontRow,new Rectangle(10,260,200,130),_textureManager,10,value => _sceneManager.Transparency = value);
			_cameraPanel = new CameraPanel(_textureManager.FontPanelTitle,_textureManager.FontRow,new Rectangle(10,260,220,180),_textureManager,_camera,10);
			_guiManager.AddElement(_colorPicker);
			_guiManager.AddElement(_scalePanel);
			_guiManager.AddElement(_alphaPanel);
			_guiManager.AddElement(_cameraPanel);

			base.LoadContent();
		}

		protected override void UnloadContent()
		{
			_sceneManager?.Dispose();
			_textureManager?.Dispose();
			base.UnloadContent();
		}

		void OpenFile()
		{
			DialogResult result = Dialog.FileOpen("stl,obj",null);
			if(result.IsError)
			{
				Console.WriteLine(result.ErrorMessage);
				return;
			}
			if(result.IsCancelled) return;
			_guiManager.LoadModel(result.Path);
			_scalePanel.Reset(1f);
		}

		void ToggleRainbow()
		{
			_sceneManager.Rainbow = !_sceneManager.Rainbow;
		}

		void ResetSettings()
		{
			_guiManager.Reset();
			_colorPicker.SetColor(Color.Gray);
			_scalePanel.Reset(1f);
			_alphaPanel.Reset(1f);
			_camera.Reset();
			_cameraPanel.Synchronize();
			_sceneManager.Rainbow = false;
			_sceneManager.Transparency = 1f;
			_sceneManager.Ps1Mode = false;
			_sceneManager.SetBackground(new Color(235,245,255),new Color(140,190,235));
		}

		void OnClientSizeChanged(object sender, EventArgs e)
		{
			if(Window.ClientBounds.Width <= 0 || Window.ClientBounds.Height <= 0) return;
			_graphicsDeviceManager.PreferredBackBufferWidth = Window.ClientBounds.Width;
			_graphicsDeviceManager.PreferredBackBufferHeight = Window.ClientBounds.Height;
			_graphicsDeviceManager.ApplyChanges();
			_sceneManager.UpdateProjection();
		}

		protected override void Update(GameTime gameTime)
		{
			_inputManager.Update(gameTime);
			bool cursorOnGui = _guiManager.Update(_inputManager);
			_sceneManager.Update(_inputManager,gameTime,cursorOnGui);
			base.Update(gameTime);
		}

		protected override void Draw(GameTime gameTime)
		{
			_sceneManager.Draw();
			_guiManager.Draw();
			base.Draw(gameTime);
		}
	}
}
