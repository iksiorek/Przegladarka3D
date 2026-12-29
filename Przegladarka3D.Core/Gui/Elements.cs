using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

public abstract class Elements{
	public Rectangle SizePos{get;set;}
	protected List<Texture2D> TextureList;
	public int Zindex{get;set;}
	public Elements(Rectangle sizePosTexture, Texture2D tex, int zind){
		this.SizePos = sizePosTexture;
		TextureList = new ();
		TextureList.Add(tex);
		Zindex = zind;
	}
	public abstract void Draw(SpriteBatch sp);
	public abstract void Update();
}
