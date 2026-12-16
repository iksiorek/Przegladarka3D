using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

public abstract class Elements{
	public Rectangle Size{get;set;}
	public Vector2 Pos{get;set;}
	protected List<Texture2D> TextureList;
	public int Zindex{get;set;}
	public Elements(Rectangle sizeTex, Vector2 position, Texture2D tex, int zind){
		this.Size = sizeTex;
		Pos = position;
		TextureList = new ();
		TextureList.Add(tex);
		Zindex = zind;
	}
	public abstract void Draw(SpriteBatch sp);
	public abstract void Update();
}
