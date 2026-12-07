using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Przegladarka3D.Core.Gui;

public class RollDownList: Elements{
	//dodac liste guzikuw
	int texturenumber = 0;
	Vector2 Origin = new (0,0);
	public RollDownList(Rectangle sizetex, Vector2 position, Texture2D tex,int zind): base(sizetex,position,tex,zind){
		
	}
	public override void Draw(SpriteBatch sp){
		sp.Draw(texturelist[texturenumber],position:pos,sourceRectangle: null,Color.White,0f,Origin,1,SpriteEffects.None,zindex);
		Vector2 Center = new Vector2(size.X,size.Y);
		//sp.DrawString(fontText,"test",Center,Color.Black,0, new Vector2(0,0),5,SpriteEffects.None,zindex+1);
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
