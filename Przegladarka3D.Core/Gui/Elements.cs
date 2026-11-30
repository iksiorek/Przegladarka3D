
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Przegladarka3D.Core.Gui;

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
	public abstract void Draw(SpriteBatch sp);
	public abstract void Update();
}
