using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Slider
{
	public Rectangle Bounds{get;set;}
	public float Value
	{
		get => _value;
		set => _value = MathHelper.Clamp(value,_min,_max);
	}
	float _min;
	float _max;
	float _value;
	Color _color;
	Texture2D _pixel;

	public Slider(Rectangle bounds, float minimum, float maximum, float value, Color color, Texture2D pixel)
	{
		Bounds = bounds;
		SetRange(minimum,maximum);
		_value = MathHelper.Clamp(value,_min,_max);
		_color = color;
		_pixel = pixel;
	}

	public void SetRange(float minimum, float maximum)
	{
		_min = minimum;
		_max = MathF.Max(minimum + 0.0001f,maximum);
		_value = MathHelper.Clamp(_value,_min,_max);
	}

	public bool Contains(Vector2 mousePos, int margin)
	{
		return mousePos.X >= Bounds.X && mousePos.X <= Bounds.Right && mousePos.Y >= Bounds.Y-margin && mousePos.Y <= Bounds.Bottom+margin;
	}

	public float GetValue(Vector2 mousePos)
	{
		float t = MathHelper.Clamp((mousePos.X - Bounds.X) / (float)Bounds.Width,0f,1f);
		return _min + t * (_max - _min);
	}

	public void Draw(SpriteBatch sp)
	{
		sp.Draw(_pixel,Bounds,new Color(35,45,60));
		int fill = (int)(Bounds.Width * (_value - _min) / (_max - _min));
		if(fill > 0) sp.Draw(_pixel,new Rectangle(Bounds.X,Bounds.Y,fill,Bounds.Height),_color);
		int handlePos = MathHelper.Clamp(Bounds.X + fill - 3,Bounds.X,Bounds.Right - 6);
		sp.Draw(_pixel,new Rectangle(handlePos,Bounds.Y-3,6,Bounds.Height+6),Color.White);
	}
}
