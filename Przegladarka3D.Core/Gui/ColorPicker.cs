using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;

public class ColorPicker: Panel
{
	Action<Color> _onColorChange;
	Color _color;
	Slider _redSlider;
	Slider _greenSlider;
	Slider _blueSlider;
	Rectangle _preview;
	Button _closeButton;

	public ColorPicker(SpriteFont font, SpriteFont rowFont, Rectangle sizePos, TextureManager textureManager, int zind, Action<Color> onColorChange): base(font,rowFont,sizePos,textureManager,zind,"ColorPicker")
	{
		_onColorChange = onColorChange;
		_color = Color.Gray;
		_redSlider = new Slider(new Rectangle(SizePos.X+28,SizePos.Y+26,110,12),0f,255f,_color.R,Color.Red,_pixel);
		_greenSlider = new Slider(new Rectangle(SizePos.X+28,SizePos.Y+46,110,12),0f,255f,_color.G,Color.Green,_pixel);
		_blueSlider = new Slider(new Rectangle(SizePos.X+28,SizePos.Y+66,110,12),0f,255f,_color.B,Color.Blue,_pixel);
		_preview = new Rectangle(SizePos.X+178,SizePos.Y+26,34,52);
		_closeButton = new Button("Zamknij",_textureManager.FontButton,new Rectangle(SizePos.X+130,SizePos.Y+100,80,22),textureManager,zind+1,() => Visible = false);
	}

	public void SetColor(Color color)
	{
		_color = color;
		_redSlider.Value = color.R;
		_greenSlider.Value = color.G;
		_blueSlider.Value = color.B;
	}

	public override void Draw(SpriteBatch sp)
	{
		if(!Visible) return;
		DrawBackground(sp);
		DrawText(sp,_font,"Kolor bryly",new Rectangle(SizePos.X,SizePos.Y+4,SizePos.Width,14));
		DrawSlider(sp,_redSlider,"R",_color.R);
		DrawSlider(sp,_greenSlider,"G",_color.G);
		DrawSlider(sp,_blueSlider,"B",_color.B);
		sp.Draw(_pixel,_preview,_color);
		_closeButton.Draw(sp);
	}

	void DrawSlider(SpriteBatch sp, Slider slider, String label, byte value)
	{
		DrawText(sp,_rowFont,label,new Rectangle(SizePos.X+6,slider.Bounds.Y,18,slider.Bounds.Height));
		slider.Draw(sp);
		DrawText(sp,_rowFont,value.ToString(),new Rectangle(slider.Bounds.Right+3,slider.Bounds.Y,32,slider.Bounds.Height));
	}

	public override void Update(InputManager input)
	{
		if(!Visible) return;
		Vector2 mousePos = input.GetMousePos();
		_closeButton.Update(input);
		if(_closeButton.IsCursorInArea(mousePos)) return;
		if(input.GetButtonMouseState(MouseButton.Left))
		{
			if(_redSlider.Contains(mousePos,6)) UpdateSlider(_redSlider,mousePos,0);
			else if(_greenSlider.Contains(mousePos,6)) UpdateSlider(_greenSlider,mousePos,1);
			else if(_blueSlider.Contains(mousePos,6)) UpdateSlider(_blueSlider,mousePos,2);
		}
	}

	void UpdateSlider(Slider slider, Vector2 mousePos, int channel)
	{
		byte next = (byte)MathHelper.Clamp(MathF.Round(slider.GetValue(mousePos)),0,255);
		Color previous = _color;
		if(channel == 0) _color.R = next;
		else if(channel == 1) _color.G = next;
		else _color.B = next;
		if(previous != _color)
		{
			slider.Value = next;
			_onColorChange?.Invoke(_color);
		}
	}
}
