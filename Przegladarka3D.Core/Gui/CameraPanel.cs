using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;
using Przegladarka3D.Core.Scene;

public class CameraPanel: Panel
{
	Camera _camera;
	Slider _fovSlider;
	Slider _nearSlider;
	Slider _farSlider;
	Slider _distanceSlider;
	Button _closeButton;

	public CameraPanel(SpriteFont font, SpriteFont rowFont, Rectangle sizePos, TextureManager textureManager, Camera camera, int zind): base(font,rowFont,sizePos,textureManager,zind,"CameraPanel")
	{
		_camera = camera;
		_fovSlider = new Slider(SliderBounds(0),20f,120f,camera.Fov,new Color(90,170,255),_pixel);
		_nearSlider = new Slider(SliderBounds(1),-1f,3f,0f,new Color(90,170,255),_pixel);
		_farSlider = new Slider(SliderBounds(2),2f,5f,3f,new Color(90,170,255),_pixel);
		_distanceSlider = new Slider(SliderBounds(3),1f,4f,2f,new Color(90,170,255),_pixel);
		_closeButton = new Button("Zamknij",_textureManager.FontButton,new Rectangle(SizePos.X+130,SizePos.Y+148,80,24),textureManager,zind+1,() => Visible = false);
		Synchronize();
	}

	Rectangle SliderBounds(int index)
	{
		return new Rectangle(SizePos.X+50,SizePos.Y+28+index*24,96,10);
	}

	public override void Synchronize()
	{
		_fovSlider.Value = _camera.Fov;
		SetLogRange(_nearSlider,0.1f,_camera.MaxNear,_camera.NearPlane);
		SetLogRange(_farSlider,_camera.MinFar,100000f,_camera.FarPlane);
		SetLogRange(_distanceSlider,10f,10000f,_camera.Distance);
	}

	void SetLogRange(Slider slider, float minimum, float maximum, float value)
	{
		slider.SetRange(MathF.Log10(minimum),MathF.Log10(maximum));
		slider.Value = MathF.Log10(MathHelper.Clamp(value,minimum,maximum));
	}

	float GetLogValue(Slider slider, Vector2 mousePos)
	{
		return MathF.Pow(10f,slider.GetValue(mousePos));
	}

	public override void Draw(SpriteBatch sp)
	{
		if(!Visible) return;
		DrawBackground(sp);
		DrawText(sp,_font,$"Kamera   Dystans: {_camera.Distance:0}",new Rectangle(SizePos.X,SizePos.Y+4,SizePos.Width,18));
		DrawRow(sp,0,"Kat",_fovSlider,_camera.Fov.ToString("0"));
		DrawRow(sp,1,"Blisko",_nearSlider,_camera.NearPlane.ToString("0.0"));
		DrawRow(sp,2,"Daleko",_farSlider,_camera.FarPlane.ToString("0"));
		DrawRow(sp,3,"Dystans",_distanceSlider,_camera.Distance.ToString("0"));
		DrawText(sp,_rowFont,$"Blisko < {_camera.MaxNear:0.0}   Daleko > {_camera.MinFar:0}",new Rectangle(SizePos.X,SizePos.Y+123,SizePos.Width,16));
		_closeButton.Draw(sp);
	}

	void DrawRow(SpriteBatch sp, int index, String label, Slider slider, String value)
	{
		int y = SizePos.Y+26+index*24;
		DrawText(sp,_rowFont,label,new Rectangle(SizePos.X+2,y,48,14));
		slider.Draw(sp);
		DrawText(sp,_rowFont,value,new Rectangle(SizePos.X+150,y,64,14));
	}

	public override void Update(InputManager input)
	{
		if(!Visible) return;
		Vector2 mousePos = input.GetMousePos();
		_closeButton.Update(input);
		if(_closeButton.IsCursorInArea(mousePos)) return;
		if(!input.GetButtonMouseState(MouseButton.Left)) return;
		if(_fovSlider.Contains(mousePos,6)) _camera.Fov = MathF.Round(_fovSlider.GetValue(mousePos));
		else if(_nearSlider.Contains(mousePos,6)) _camera.NearPlane = MathF.Round(GetLogValue(_nearSlider,mousePos)*10f)/10f;
		else if(_farSlider.Contains(mousePos,6)) _camera.FarPlane = MathF.Round(GetLogValue(_farSlider,mousePos)/10f)*10f;
		else if(_distanceSlider.Contains(mousePos,6)) _camera.Distance = MathF.Round(GetLogValue(_distanceSlider,mousePos)/10f)*10f;
		Synchronize();
	}
}
