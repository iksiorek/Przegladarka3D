using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Przegladarka3D.Core;

public abstract class Elements
{
	public Rectangle SizePos{get;set;}
	protected List<Texture2D> TextureList;
	public int Zindex{get;set;}

	public Elements(Rectangle sizePosTexture, List<Texture2D> textureList, int zind)
	{
		SizePos = sizePosTexture;
		TextureList = textureList;
		Zindex = zind;
	}

	public abstract void Draw(SpriteBatch sp);
	public abstract void Update(InputManager input);

	protected void DrawText(SpriteBatch sp, SpriteFont font, String text, Rectangle area)
	{
		Vector2 textSize = font.MeasureString(text);
		Vector2 textPos = new Vector2(Math.Max(area.X+2,area.X+(area.Width-textSize.X)/2),Math.Max(area.Y+2,area.Y+(area.Height-textSize.Y)/2));
		sp.DrawString(font,text,textPos,Color.White,0,new Vector2(0,0),1,SpriteEffects.None,0f);
	}
}
