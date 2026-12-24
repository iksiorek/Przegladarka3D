using System;
using Przegladarka3D.Core.Localization;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

public class TextureManager
{
	Dictionary<String,Texture2D> _texture2Dlist;
	SpriteFont[] _fontList;
	ContentManager _contentManager;
	//Texture3D[] _texture3Dlist;

	public TextureManager(ContentManager contentManager)
	{
		_contentManager = contentManager;
		_texture2Dlist = new();
	}	
	public void Init()
	{
		Func<string,Texture2D> load2D = name => _contentManager.Load<Texture2D>(name);
		Func<string,SpriteFont> loadFont = name => _contentManager.Load<SpriteFont>(name);
        _texture2Dlist.Add("UI",load2D("UI_Theme.png")) ;	
		_fontList = [loadFont("tahoma"),loadFont("framdit")];
	}
	public void CreateTextureFromExist(String textureName, String newTextureName,Rectangle srcRect)
	{	
		Color[] data = new Color[srcRect.Width * srcRect.Height];
	    source.GetData(0, srcRect, data, 0, data.Length);
	    Texture2D result = new Texture2D(device, srcRect.Width, srcRect.Height);
	    result.SetData(data);
	    return result;
	}

}
