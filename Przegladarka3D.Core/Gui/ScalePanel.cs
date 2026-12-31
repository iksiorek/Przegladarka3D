using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;

public class ScalePanel: Panel
{
	Action<float> _onScaleChange;
	Slider _slider;
	Button _closeButton;
	Button _minusButton;
	Button _plusButton;
	const float _min = 0.1f;
	const float _max = 5f;

	public ScalePanel(SpriteFont font, SpriteFont rowFont, Rectangle sizePos, TextureManager textureManager, int zind, Action<float> onScaleChange): base(font,rowFont,sizePos,textureManager,zind,"ScalePanel")
	{
		_onScaleChange = onScaleChange;
		_minusButton = new Button("-",_textureManager.FontButton,new Rectangle(SizePos.X+10,SizePos.Y+46,24,24),textureManager,zind+1,() => SetValue(_slider.Value - 0.1f));
		_plusButton = new Button("+",_textureManager.FontButton,new Rectangle(SizePos.X+166,SizePos.Y+46,24,24),textureManager,zind+1,() => SetValue(_slider.Value + 0.1f));
		_slider = new Slider(new Rectangle(SizePos.X+40,SizePos.Y+52,120,12),_min,_max,1f,new Color(90,170,255),_pixel);
		_closeButton = new Button("Zamknij",_textureManager.FontButton,new Rectangle(SizePos.X+110,SizePos.Y+96,80,24),textureManager,zind+1,() => Visible = false);
	}

	public void SetValue(float value)
	{
		float next = MathF.Round(MathHelper.Clamp(value,_min,_max)*100f)/100f;
		if(MathF.Abs(next - _slider.Value) < 0.001f) return;
		_slider.Value = next;
		_onScaleChange?.Invoke(next);
	}

	public void Reset(float value)
	{
		_slider.Value = value;
	}

	public override void Draw(SpriteBatch sp)
	{
		if(!Visible) return;
		DrawBackground(sp);
		DrawText(sp,_font,"Skala: "+_slider.Value.ToString("0.00"),new Rectangle(SizePos.X,SizePos.Y+8,SizePos.Width,18));
		_minusButton.Draw(sp);
		_plusButton.Draw(sp);
		_slider.Draw(sp);
		_closeButton.Draw(sp);
	}

	public override void Update(InputManager input)
	{
		if(!Visible) return;
		Vector2 mousePos = input.GetMousePos();
		_minusButton.Update(input);
		_plusButton.Update(input);
		_closeButton.Update(input);
		if(_closeButton.IsCursorInArea(mousePos)) return;
		if(_slider.Contains(mousePos,6) && input.GetButtonMouseState(MouseButton.Left))
		{
			SetValue(_slider.GetValue(mousePos));
		}
	}
}
