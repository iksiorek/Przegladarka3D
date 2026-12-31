using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;

public class AlphaPanel: Panel
{
	Action<float> _onAlphaChange;
	Slider _slider;
	Button _closeButton;
	const float _min = 0.05f;
	const float _max = 1f;

	public AlphaPanel(SpriteFont font, SpriteFont rowFont, Rectangle sizePos, TextureManager textureManager, int zind, Action<float> onAlphaChange): base(font,rowFont,sizePos,textureManager,zind,"AlphaPanel")
	{
		_onAlphaChange = onAlphaChange;
		_slider = new Slider(new Rectangle(SizePos.X+20,SizePos.Y+56,160,12),_min,_max,1f,new Color(90,170,255),_pixel);
		_closeButton = new Button("Zamknij",_textureManager.FontButton,new Rectangle(SizePos.X+110,SizePos.Y+96,80,24),textureManager,zind+1,() => Visible = false);
	}

	public void Reset(float value)
	{
		_slider.Value = value;
	}

	public override void Draw(SpriteBatch sp)
	{
		if(!Visible) return;
		DrawBackground(sp);
		DrawText(sp,_font,"Przezroczystosc: "+_slider.Value.ToString("0.00"),new Rectangle(SizePos.X,SizePos.Y+8,SizePos.Width,18));
		_slider.Draw(sp);
		_closeButton.Draw(sp);
	}

	public override void Update(InputManager input)
	{
		if(!Visible) return;
		Vector2 mousePos = input.GetMousePos();
		_closeButton.Update(input);
		if(_closeButton.IsCursorInArea(mousePos)) return;
		if(_slider.Contains(mousePos,6) && input.GetButtonMouseState(MouseButton.Left))
		{
			float next = MathF.Round(_slider.GetValue(mousePos)*100f)/100f;
			if(MathF.Abs(next - _slider.Value) > 0.001f)
			{
				_slider.Value = next;
				_onAlphaChange?.Invoke(next);
			}
		}
	}
}
