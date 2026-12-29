using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;


public class RollDownList: Elements,IClick{
	bool _opened;
	bool _lastOpen;
	int _textureNumber = 0;
	Vector2 _origin = new (0,0);
	String _stringText;
	SpriteFont _fontText;
	public RollDownList(String text, SpriteFont font,Rectangle sizePos,Texture2D tex,int zind): base(sizePos,tex,zind){
		_stringText = text;
		_fontText = font;
	}
	public override void Draw(SpriteBatch sp){
		sp.Draw(TextureList[_textureNumber],position:new Vector2(SizePos.X,SizePos.Y),sourceRectangle: null,Color.White,0f,_origin,1,SpriteEffects.None,Zindex);
		sp.DrawString(_fontText,_stringText,Vector2.One,Color.White,0, new Vector2(0,0),5,SpriteEffects.None,Zindex+1);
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
		if((SizePos.X <= mousePos.X && mousePos.X <= SizePos.X+SizePos.Width) && (SizePos.Y<= mousePos.Y && mousePos.Y <= SizePos.Y+SizePos.Height)) return true;
		return false;
	}
	public void AddEntry(){ 
		
	}
}
