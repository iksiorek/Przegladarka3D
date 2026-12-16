using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Przegladarka3D.Core.Gui{
	public class GuiManager{

		GraphicsDevice _graphicsDevice;
		SpriteBatch _spriteBatch;
		List<Elements> _elementsList;

		public GuiManager(GraphicsDevice grapd){
			_graphicsDevice = grapd;
			_spriteBatch = new SpriteBatch(_graphicsDevice);
		}

		public void Init(){
			_elementsList = new ();
		}

		public void Update(InputManager iomanager){
			if(iomanager.IsMouseCliked(MouseButton.Left)){
				foreach(IClick obj in _elementsList){
					if(obj.IsCursorInArea(iomanager.GetMousePos())) obj.OnClick(); else obj.NotClicked();
				}
			}
			foreach(Elements obj in _elementsList){
				obj.Update();
			}
		}

		public void Draw(){
			_spriteBatch.Begin(blendState: BlendState.AlphaBlend,samplerState: SamplerState.PointClamp);
			foreach(Elements obj in _elementsList){
				obj.Draw(_spriteBatch);
			}
			_spriteBatch.End();
		}

		public void AddElement(Elements element){
			_elementsList.Add(element);
		}
	}

	
}
