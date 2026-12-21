using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core.Gui;
namespace Przegladarka3D.Core.Scene;

public class SceneManager{

	BasicEffect _basicEffect;
	GraphicsDevice _graphicsDeviceEntry;
	Camera _camera;
 	public ConverterReader _konwerter;
	List<Object3D>_objectsList = new();

	public SceneManager(GraphicsDevice gd)
	{
		_graphicsDeviceEntry = gd;
	}

	public void Init()
	{
		_camera = new Camera();
        _camera.CreatePerspectiveFOV(45,_graphicsDeviceEntry,1f,1000f);
		_konwerter = new();
		_basicEffect = new BasicEffect(_graphicsDeviceEntry);
		_basicEffect.Alpha = 1f;
		_basicEffect.VertexColorEnabled = true;
	}

	public void Draw()
	{
            _basicEffect.Projection = _camera.ProjectionMatrix;
            _basicEffect.View = _camera.ViewMatrix;
            
            _graphicsDeviceEntry.Clear(Color.White);
            _graphicsDeviceEntry.DepthStencilState = DepthStencilState.Default;
            RasterizerState rasterizerState1 = new RasterizerState();
            rasterizerState1.FillMode = FillMode.Solid;
			rasterizerState1.CullMode = CullMode.CullClockwiseFace;
            _graphicsDeviceEntry.RasterizerState = rasterizerState1;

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
				entry.Draw(_graphicsDeviceEntry,_basicEffect);
			}
	}
	public void Update(InputManager iomanager){
		if(iomanager.GetButtonMouseState(MouseButton.Left)){
			_camera.BeginArcball(iomanager.GetMousePos());
			_camera.UpdateArcball(iomanager.GetMousePos(),_graphicsDeviceEntry.Viewport.Width,_graphicsDeviceEntry.Viewport.Height );
		}else _camera.EndArcball();
		_camera.Zoom(iomanager.GetMouseScrollDelta());
	}
	public void AddEntity(Entity entry){
		_objectsList.Add(entry);		
	}

	public void UpdateProjection()
	{
	    _camera.CreatePerspectiveFOV(45f, _graphicsDeviceEntry, 0.1f, 1000f);
	}
}
					
