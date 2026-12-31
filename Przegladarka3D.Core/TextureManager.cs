using System;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

public class TextureManager : IDisposable
{
	public Dictionary<String,Texture2D> Texture2Dlist{get; private set;}
	public SpriteFont[] FontList{get; private set;}
	public SpriteFont FontMenu{get; private set;}
	public SpriteFont FontButton{get; private set;}
	public SpriteFont FontPanelTitle{get; private set;}
	public SpriteFont FontRow{get; private set;}
	ContentManager _contentManager;
	GraphicsDevice _graphicsDevice;
	//Texture3D[] _texture3Dlist;

	public TextureManager(ContentManager contentManager, GraphicsDevice graphicsDevice)
	{
		_contentManager = contentManager;
		_graphicsDevice = graphicsDevice;
		Texture2Dlist = new();
	}	
	public void Init()
	{
		Func<string,Texture2D> load2D = name => _contentManager.Load<Texture2D>(name);
		Func<string,SpriteFont> loadFont = name => _contentManager.Load<SpriteFont>(name);

        Texture2Dlist.Add("UI",load2D("UI_Theme")) ;	
		FontList = [loadFont("tahoma"),loadFont("framdit")];
		FontMenu = loadFont("FontMenu");
		FontButton = loadFont("FontButton");
		FontPanelTitle = loadFont("FontPanelTitle");
		FontRow = loadFont("FontRow");
	}

	int MapCoord(int coord, int dstSize, int srcSize, int border, int srcMidSize)
	{
	    if (coord < border)
	        return coord;

	    if (coord >= dstSize - border)
	        return srcSize - (dstSize - coord);

	    //return border + ((coord - border) % srcMidSize);
		float t = (float)(coord - border) / Math.Max(1, dstSize - 2 * border);
	    return border + (int)(t * (srcMidSize - 1));
	}

	void Slice9Texture(Color[] dst, Color[] src, Rectangle corners, Rectangle srcRect, Rectangle dstRect)
	{
	    int cw = corners.Width;
	    int ch = corners.Height;

	    int srcW = srcRect.Width;
	    int srcH = srcRect.Height;
	    int dstW = dstRect.Width;
	    int dstH = dstRect.Height;

	    int srcMidW = Math.Max(1, srcW - 2 * cw);
	    int srcMidH = Math.Max(1, srcH - 2 * ch);

	    for (int y = 0; y < dstH; y++)
	    {
	        int sy = MapCoord(y, dstH, srcH, ch, srcMidH);
	        int dstRow = y * dstW;
	        int srcRow = sy * srcW;

	        for (int x = 0; x < dstW; x++)
	        {
	            int sx = MapCoord(x, dstW, srcW, cw, srcMidW);

	            dst[dstRow + x] = src[srcRow + sx];
	        }
	    }
	}
	public Texture2D CreateTextureFromExist(String newTextureName, Rectangle dstRect, Rectangle srcRect, Rectangle cornerSize)
	{	
		if(Texture2Dlist.ContainsKey(newTextureName)) return Texture2Dlist[newTextureName];

		Texture2D cropTexture = new Texture2D(_graphicsDevice,dstRect.Width, dstRect.Height);

		Color[] cropTextureColor = new Color[dstRect.Width*dstRect.Height];
		Color[] originalTexturePart = new Color[srcRect.Width*srcRect.Height];

		Texture2Dlist[GuiStyle.TextureName].GetData<Color>(0, srcRect, originalTexturePart,0,originalTexturePart.Length);

		Slice9Texture(cropTextureColor,originalTexturePart,cornerSize,srcRect,dstRect);

		cropTexture.SetData<Color>(cropTextureColor);		
		Texture2Dlist.Add(newTextureName,cropTexture);
		return cropTexture;
	}
	public List<Texture2D> CreateTextureSet(String key, Rectangle dstRect)
	{
		List<Texture2D> textureSet = new ();
		textureSet.Add(CreateTextureFromExist(key,dstRect,GuiStyle.SrcBase,GuiStyle.Corner));
		textureSet.Add(CreateTextureFromExist(key+"_hover",dstRect,GuiStyle.SrcHover,GuiStyle.Corner));
		textureSet.Add(CreateTextureFromExist(key+"_press",dstRect,GuiStyle.SrcPress,GuiStyle.Corner));
		return textureSet;
	}
	public void Dispose()
	{
		foreach(var tex in Texture2Dlist.Values)
		{
			if (tex != null && ! tex.IsDisposed) tex.Dispose();
		}
		Texture2Dlist.Clear();
	}
}
