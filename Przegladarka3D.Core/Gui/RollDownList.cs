using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Przegladarka3D.Core.Gui;

public class RollDownList: Elements{
	//dodac liste guzikuw
	public RollDownList(Rectangle sizetex, Vector2 position, Texture2D tex,SpriteFont fonttex, int zind): base(sizetex,position,tex,zind){

	}
	public override void Draw(SpriteBatch sp){
		sp.Draw(texturelist[0],size,Color.White);
	}
	public override void Update(){
		
	}
	public bool IsOpened(){
		return true;
		// policz rozmiar wraz z polami
	}
	public void AddEntry(){ //dodawane listy wpisuw(guzikuw)
		
	}
}
