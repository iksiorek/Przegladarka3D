using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;


public class RollDownList: Elements,IClick{
	bool _opened;
	bool _lastOpen;
	int _textureNumber = 0;
	Vector2 _origin = new (0,0);
	public RollDownList(Rectangle sizetex, Vector2 position, Texture2D tex,int zind): base(sizetex,position,tex,zind){
		
	}
	public override void Draw(SpriteBatch sp){
		sp.Draw(TextureList[_textureNumber],position:Pos,sourceRectangle: null,Color.White,0f,_origin,1,SpriteEffects.None,Zindex);
		//sp.DrawString(fontText,"test",Center,Color.Black,0, new Vector2(0,0),5,SpriteEffects.None,zindex+1);
	}
	public override void Update(){
		if(_opened){
			Console.WriteLine("wcisniety!!");
		}else{
			Console.WriteLine("Nie wcisnieto!!");
		}
	}
	public void OnClick(){ _opened = true;}
	public void NotClicked(){ _opened = false;}
	public bool IsCursorInArea(Vector2 mousePos){
		if((Pos.X <= mousePos.X && mousePos.X <= Pos.X+Size.Width) && (Pos.Y<= mousePos.Y && mousePos.Y <= Pos.Y+Size.Height)) return true;
		return false;
	}
	public void AddEntry(){ 
		
	}
}
