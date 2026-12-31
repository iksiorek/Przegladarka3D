using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core;

public class RollDownList: Elements,IClick,IHover
{
	public int EntryWidth{get;set;}
	bool _opened;
	int _textureIndex = 0;
	Vector2 _origin = new (0,0);
	String _text;
	SpriteFont _font;
	TextureManager _textureManager;
	List<Button> _entries;

	public RollDownList(String text, SpriteFont font, Rectangle sizePos, TextureManager textureManager, int zind): base(sizePos, textureManager.CreateTextureSet("RollDownList"+sizePos.Width+"x"+sizePos.Height,sizePos), zind)
	{
		_text = text;
		_font = font;
		_textureManager = textureManager;
		_entries = new ();
		EntryWidth = sizePos.Width;
	}

	public override void Draw(SpriteBatch sp)
	{
		sp.Draw(TextureList[_textureIndex],position:new Vector2(SizePos.X,SizePos.Y),sourceRectangle:null,Color.White,0f,_origin,1,SpriteEffects.None,0f);
		DrawText(sp,_font,_text,SizePos);
	}

	public void DrawEntries(SpriteBatch sp)
	{
		if(!_opened) return;
		foreach(Button entry in _entries) entry.Draw(sp);
	}

	public void UpdateEntries(InputManager input)
	{
		if(!_opened) return;
		for(int i = 0; i < _entries.Count; i++)
		{
			_entries[i].SizePos = EntryPosition(i);
			_entries[i].Update(input);
		}
	}

	public bool IsCursorInArea(Vector2 mousePos)
	{
		if(SizePos.Contains(mousePos)) return true;
		if(!_opened) return false;
		foreach(Button entry in _entries)
		{
			if(entry.IsCursorInArea(mousePos)) return true;
		}
		return false;
	}

	public override void Update(InputManager input)
	{
		Vector2 mousePos = input.GetMousePos();
		bool clicked = input.IsMouseClicked(MouseButton.Left);
		if(IsCursorInArea(mousePos))
		{
			if(clicked) OnClick();
			else if(input.GetButtonMouseState(MouseButton.Left)) Press();
			else OnHover();
		}
		else
		{
			NotHovered();
			if(clicked) NotClicked();
		}
	}

	void Press()
	{
		_textureIndex = 2;
	}

	public void OnClick()
	{
		Press();
		_opened = !_opened;
	}

	public void NotClicked()
	{
		_textureIndex = 0;
		_opened = false;
	}

	public void OnHover()
	{
		_textureIndex = 1;
	}

	public void NotHovered()
	{
		_textureIndex = 0;
	}

	public void AddEntry(String text, Action action)
	{
		int index = _entries.Count;
		Button entry = new Button(text,_font,EntryPosition(index),_textureManager,Zindex+1,() => SelectEntry(action));
		_entries.Add(entry);
	}

	void SelectEntry(Action action)
	{
		_opened = false;
		action?.Invoke();
	}

	Rectangle EntryPosition(int index)
	{
		return new (SizePos.X,SizePos.Y + (index+1)*SizePos.Height,EntryWidth,SizePos.Height);
	}
}
