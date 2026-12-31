using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;

public class Button: Elements,IClick,IHover
{
	public String Text{get;set;}
	SpriteFont _font;
	Action _onClick;
	int _textureIndex = 0;
	Vector2 _origin = new (0,0);

	public Button(String text, SpriteFont font, Rectangle sizePos, TextureManager textureManager, int zind, Action onClick): base(sizePos, textureManager.CreateTextureSet("Button"+sizePos.Width+"x"+sizePos.Height,sizePos), zind)
	{
		Text = text;
		_font = font;
		_onClick = onClick;
	}

	public bool IsCursorInArea(Vector2 mousePos)
	{
		return SizePos.Contains(mousePos);
	}

	public override void Draw(SpriteBatch sp)
	{
		sp.Draw(TextureList[_textureIndex],position:new Vector2(SizePos.X,SizePos.Y),sourceRectangle:null,Color.White,0f,_origin,1,SpriteEffects.None,0f);
		DrawText(sp,_font,Text,SizePos);
	}

	public override void Update(InputManager input)
	{
		Vector2 mousePos = input.GetMousePos();
		if(IsCursorInArea(mousePos))
		{
			if(input.IsMouseClicked(MouseButton.Left)) OnClick();
			else if(input.GetButtonMouseState(MouseButton.Left)) Press();
			else OnHover();
		}
		else
		{
			NotHovered();
			NotClicked();
		}
	}

	void Press()
	{
		_textureIndex = 2;
	}

	public void OnClick()
	{
		Press();
		_onClick?.Invoke();
	}

	public void NotClicked()
	{
		_textureIndex = 0;
	}

	public void OnHover()
	{
		_textureIndex = 1;
	}

	public void NotHovered()
	{
		_textureIndex = 0;
	}
}
