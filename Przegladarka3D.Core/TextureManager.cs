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
	GraphicsDevice _graphicsDevice;
	//Texture3D[] _texture3Dlist;

	public TextureManager(ContentManager contentManager, GraphicsDevice graphicsDevice)
	{
		_contentManager = contentManager;
		_graphicsDevice = graphicsDevice;
		_texture2Dlist = new();
	}	
	public void Init()
	{
		Func<string,Texture2D> load2D = name => _contentManager.Load<Texture2D>(name);
		Func<string,SpriteFont> loadFont = name => _contentManager.Load<SpriteFont>(name);
        _texture2Dlist.Add("UI",load2D("UI_Theme.png")) ;	
		_fontList = [loadFont("tahoma"),loadFont("framdit")];
	}
	
	int GetPosFromColorArray(int x, int y,int width, int height)
	{
		if( x >= width || y >= height) return -1;
		return  x + y*height;
	}
	void Slice9Texture(Color[] dst, Color[] src,Rectangle corners, Rectangle topBottomMid,Rectangle srcRect, Rectangle dstRect)
	{
	// TODO: POPRAWIC TO.
	// rogi >:) i pionowe krawedzie ||
		for(int i = 0; i<corners.Width;i++)
		{
			for(int j = 0; j<corners.Height;j++)
			{
				dst[GetPosFromColorArray(i,j,dstRect.Width,dstRect.Height)] = src[GetPosFromColorArray(i,j,srcRect.Width,srcRect.Height)];
				dst[GetPosFromColorArray(i+dstRect.Width-corners.Width,j,dstRect.Width,dstRect.Height)] = src[GetPosFromColorArray(i+srcRect.Width-corners.Width,j,srcRect.Width,srcRect.Height)];
				dst[GetPosFromColorArray(i,j+dstRect.Height-corners.Height,dstRect.Width,dstRect.Height)] = src[GetPosFromColorArray(i,j+srcRect.Height-corners.Height,srcRect.Width,srcRect.Height)];
				dst[GetPosFromColorArray(i+dstRect.Width-corners.Width,j+dstRect.Height-corners.Height,dstRect.Width,dstRect.Height)] = src[GetPosFromColorArray(i+srcRect.Width-corners.Width,j+srcRect.Height-corners.Height,srcRect.Width,srcRect.Height)];
			}
			for(int j = 0; j<dstRect.Height-2*corners.Height;j++)
			{
				dst[GetPosFromColorArray(i,j+corners.Height,dstRect.Width,dstRect.Height)] = src[GetPosFromColorArray(i,j+corners.Height,srcRect.Width,srcRect.Height)];
				dst[GetPosFromColorArray(i+dstRect.Width-corners.Width,j+corners.Height,dstRect.Width,dstRect.Height)] = src[GetPosFromColorArray(i+dstRect.Width-corners.Width,j+corners.Height,srcRect.Width,srcRect.Height)];
				
			}
		}
		//gora dol srodek
		for(int i = 0; i <dstRect.Width - 2*corners.Width;)
		{
			for (int k = 0; k < topBottomMid.Width; k++)
			{
				if(!(i <dstRect.Width - 2*corners.Width)) break;
				for(int j = 0; j<topBottomMid.Height;j++)
				{
					dst[GetPosFromColorArray(i+corners.Width,j,dstRect.Width - 2*corners.Width,dstRect.Height)]= src[GetPosFromColorArray(k,j,topBottomMid.Width,topBottomMid.Height)];
					dst[GetPosFromColorArray(i+corners.Width,j+dstRect.Height-corners.Height,dstRect.Width - 2*corners.Width,dstRect.Height)]= src[GetPosFromColorArray(k,j,topBottomMid.Width,topBottomMid.Height)];
				}
				i++;
			}
		}
		//srodek

	}

	public void CreateTextureFromExist(String textureName, String newTextureName,Rectangle dstRect, Rectangle srcRect, Rectangle[] CutRectangles)
	{	
		if(CutRectangles.Length > 2){ Console.WriteLine("Podales wiecej niz dwa arg do wyciecia !!!"); return;}
		Texture2D cropTexture = new Texture2D(_graphicsDevice,dstRect.Width, dstRect.Height);
		Color[] cropTextureColor = new Color[dstRect.Width*dstRect.Height];
		Color[] originalTexturePart = new Color[srcRect.Width*srcRect.Height];
		_texture2Dlist[textureName].GetData<Color>(0, srcRect, originalTexturePart,0,originalTexturePart.Length);

		
		cropTexture.SetData<Color>(cropTextureColor);		
		_texture2Dlist.Add(newTextureName,cropTexture);
	}

}
