using System;
using Przegladarka3D.Core.Localization;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Przegladarka3D.Core.Gui{
	public class GuiManager{
		GraphicsDevice graphicsdevice;
		SpriteBatch spriteBatch;
		List<Elements> _elementslist;
		public GuiManager(GraphicsDevice grapd){
			graphicsdevice = grapd;
			spriteBatch = new SpriteBatch(graphicsdevice);
		}
		public void Init(){
			_elementslist = new ();
		}

		public void Update(InputManager iomanager){
			
		}
		public void Draw(){
			spriteBatch.Begin(blendState: BlendState.AlphaBlend,samplerState: SamplerState.PointClamp);
			foreach(Elements obj in _elementslist){
				obj.Draw(spriteBatch);
			}
			spriteBatch.End();
		}
		public void AddElement(Elements element){
			_elementslist.Add(element);
		}
	}

	
}
