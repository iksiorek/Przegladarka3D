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

	    bool IsCursorInArea(float x,float y,float width, float height, Vector2 mousepos){
			if((x <= mousepos.X && mousepos.X <= x+width) && (y <= mousepos.Y && mousepos.Y <= y+height)) return true;
			return false;
		}

		public void Update(InputManager iomanager){
			if(iomanager.IsMouseCliked(MouseButton.Left)){
				foreach(Elements obj in _elementslist){
					if(obj.IsCursorInArea(iomanager.GetMousePos())){
						Console.WriteLine("Wcisnales przycisk skurwielu !");
						if(obj.GetType() == typeof(RollDownList)){
							Console.WriteLine("Hungry?");


						}						
					obj.Update();
					}
				}
			}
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
