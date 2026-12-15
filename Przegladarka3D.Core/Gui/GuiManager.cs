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
			if(iomanager.IsMouseCliked(MouseButton.Left)){
				foreach(Elements obj in _elementslist){
					if(obj.IsCursorInArea(iomanager.GetMousePos())){
						if(obj.GetType() == typeof(RollDownList)){
							RollDownList rdlobj = (RollDownList)obj;
							rdlobj.OnClick();
						}						
					}else{
							if(obj.GetType() == typeof(RollDownList)){
								RollDownList rdlobj = (RollDownList)obj;
								rdlobj.OnDown();
							}
					}
				}
			}
			foreach(Elements obj in _elementslist){
				obj.Update();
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
