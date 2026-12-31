using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
namespace Przegladarka3D.Core.Scene;

public class SceneManager
{
	BasicEffect _basicEffect;
	GraphicsDevice _graphicsDevice;
	Camera _camera;
	List<Object3D> _objectsList = new();
	SpriteBatch _spriteBatch;
	Texture2D _backgroundTexture;
	RenderTarget2D _ps1Target;
	const int _ps1Width = 256;
	const int _ps1Height = 144;
	float _rainbowTime;
	public bool Rainbow{get;set;}
	public bool Ps1Mode{get;set;}
	public float Transparency{get;set;} = 1f;
	public float Fov{get => _camera.Fov; set => _camera.Fov = value;}
	public float NearPlane{get => _camera.NearPlane; set => _camera.NearPlane = value;}
	public float FarPlane{get => _camera.FarPlane; set => _camera.FarPlane = value;}
	public float Distance{get => _camera.Distance; set => _camera.Distance = value;}

	public SceneManager(GraphicsDevice gd, Camera camera)
	{
		_graphicsDevice = gd;
		_camera = camera;
	}

	public void Init()
	{
		UpdateProjection();
		_basicEffect = new BasicEffect(_graphicsDevice);
		_basicEffect.Alpha = 1f;
		_basicEffect.VertexColorEnabled = true;
		_spriteBatch = new SpriteBatch(_graphicsDevice);
		_ps1Target = new RenderTarget2D(_graphicsDevice,_ps1Width,_ps1Height);
		SetBackground(new Color(235,245,255),new Color(140,190,235));
	}

	public void SetBackground(Color center, Color edge)
	{
		const int size = 128;
		if(_backgroundTexture != null && !_backgroundTexture.IsDisposed) _backgroundTexture.Dispose();
		_backgroundTexture = new Texture2D(_graphicsDevice,size,size);
		Color[] pixels = new Color[size*size];
		for(int y = 0; y < size; y++)
		{
			for(int x = 0; x < size; x++)
			{
				float dx = (x + 0.5f)/size * 2f - 1f;
				float dy = (y + 0.5f)/size * 2f - 1f;
				float distance = MathF.Min(1f,MathF.Sqrt(dx*dx+dy*dy));
				pixels[y*size+x] = Color.Lerp(center,edge,distance);
			}
		}
		_backgroundTexture.SetData(pixels);
	}

	public void Draw()
	{
		if(Ps1Mode) _graphicsDevice.SetRenderTarget(_ps1Target);
		DrawScene();
		if(Ps1Mode)
		{
			_graphicsDevice.SetRenderTarget(null);
			_spriteBatch.Begin(samplerState: SamplerState.PointClamp);
			_spriteBatch.Draw(_ps1Target,new Rectangle(0,0,_graphicsDevice.Viewport.Width,_graphicsDevice.Viewport.Height),Color.White);
			_spriteBatch.End();
		}
	}

	void DrawScene()
	{
		_graphicsDevice.Clear(ClearOptions.DepthBuffer | ClearOptions.Stencil,Color.Black,1f,0);
		_spriteBatch.Begin();
		_spriteBatch.Draw(_backgroundTexture,new Rectangle(0,0,_graphicsDevice.Viewport.Width,_graphicsDevice.Viewport.Height),Color.White);
		_spriteBatch.End();

		_basicEffect.Projection = _camera.ProjectionMatrix;
		_basicEffect.View = _camera.ViewMatrix;
		_basicEffect.Alpha = Transparency;
		_graphicsDevice.BlendState = Transparency < 1f ? BlendState.AlphaBlend : BlendState.Opaque;
		_graphicsDevice.DepthStencilState = Transparency < 1f ? DepthStencilState.DepthRead : DepthStencilState.Default;
		RasterizerState rasterizerState = new RasterizerState();
		rasterizerState.FillMode = FillMode.Solid;
		rasterizerState.CullMode = CullMode.CullClockwiseFace;
		_graphicsDevice.RasterizerState = rasterizerState;

		Vector3 lightDirection = -(_camera.CamPosition - _camera.CamTarget);
		lightDirection.Normalize();
		_basicEffect.LightingEnabled = true;
		_basicEffect.PreferPerPixelLighting = true;
		_basicEffect.DirectionalLight0.Enabled = true;
		_basicEffect.DirectionalLight0.Direction = lightDirection;
		_basicEffect.DirectionalLight0.DiffuseColor = Color.Gray.ToVector3();
		_basicEffect.AmbientLightColor = new Vector3(0.1f);
		foreach(var entry in _objectsList)
		{
			entry.Draw(_graphicsDevice,_basicEffect);
		}
	}

	public void Update(InputManager input, GameTime gameTime, bool cursorOnGui)
	{
		if(Rainbow)
		{
			_rainbowTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
			_basicEffect.DiffuseColor = RainbowColor(_rainbowTime) * 1.6f;
		}
		else _basicEffect.DiffuseColor = Vector3.One;

		if(!cursorOnGui && input.GetButtonMouseState(MouseButton.Left))
		{
			_camera.BeginArcball(input.GetMousePos());
			_camera.UpdateArcball(input.GetMousePos(),_graphicsDevice.Viewport.Width,_graphicsDevice.Viewport.Height);
		}
		else _camera.EndArcball();
		_camera.Zoom(input.GetMouseScrollDelta());
		_camera.UpdateZoom((float)gameTime.ElapsedGameTime.TotalSeconds);
	}

	Vector3 RainbowColor(float time)
	{
		float h = (time * 0.15f) % 1f * 6f;
		int sector = (int)h;
		float f = h - sector;
		return sector switch
		{
			0 => new Vector3(1f,f,0f),
			1 => new Vector3(1f-f,1f,0f),
			2 => new Vector3(0f,1f,f),
			3 => new Vector3(0f,1f-f,1f),
			4 => new Vector3(f,0f,1f),
			_ => new Vector3(1f,0f,1f-f)
		};
	}

	public void AddEntity(Entity entry)
	{
		_objectsList.Add(entry);
	}

	public void ClearEntities()
	{
		foreach(var entry in _objectsList)
		{
			if(entry is Entity entity) entity.Dispose();
		}
		_objectsList.Clear();
	}

	public void UpdateProjection()
	{
		_camera.SetAspect(_graphicsDevice.Viewport.AspectRatio);
	}

	public void Dispose()
	{
		_ps1Target?.Dispose();
		_backgroundTexture?.Dispose();
		_spriteBatch?.Dispose();
	}
}
