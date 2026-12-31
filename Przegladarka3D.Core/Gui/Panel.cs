using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;

public abstract class Panel: Elements,IHitTest
{
	public bool Visible{get;set;}
	protected SpriteFont _font;
	protected SpriteFont _rowFont;
	protected TextureManager _textureManager;
	protected Texture2D _pixel;

	protected Panel(SpriteFont font, SpriteFont rowFont, Rectangle sizePos, TextureManager textureManager, int zind, String name): base(sizePos, textureManager.CreateTextureSet(name+sizePos.Width+"x"+sizePos.Height,sizePos), zind)
	{
		_font = font;
		_rowFont = rowFont;
		_textureManager = textureManager;
		_pixel = new Texture2D(TextureList[0].GraphicsDevice,1,1);
		_pixel.SetData(new[]{Color.White});
	}

	public bool IsCursorInArea(Vector2 mousePos)
	{
		return Visible && SizePos.Contains(mousePos);
	}

	public virtual void Synchronize()
	{
	}

	protected void DrawBackground(SpriteBatch sp)
	{
		sp.Draw(TextureList[0],position:new Vector2(SizePos.X,SizePos.Y),sourceRectangle:null,Color.White,0f,new Vector2(0,0),1,SpriteEffects.None,0f);
	}
}
