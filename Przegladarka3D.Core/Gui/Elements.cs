using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

public abstract class Elements{
	public Rectangle size{get;set;}
	public Vector2 pos{get;set;}
	protected List<Texture2D> texturelist;
	public int zindex{get;set;}
	public Elements(Rectangle sizetex, Vector2 position, Texture2D tex, int zind){
		this.size = sizetex;
		pos = position;
		texturelist = new ();
		texturelist.Add(tex);
		zindex = zind;
	}
	public bool IsCursorInArea(Vector2 mousepos){
		if((pos.X <= mousepos.X && mousepos.X <= pos.X+size.Width) && (pos.Y<= mousepos.Y && mousepos.Y <= pos.Y+size.Height)) return true;
		return false;
	}
	public abstract void Draw(SpriteBatch sp);
	public abstract void Update();
}
