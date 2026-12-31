using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Przegladarka3D.Core.Scene;

namespace Przegladarka3D.Core.Gui
{
	public class GuiManager
	{
		SpriteBatch _spriteBatch;
		List<Elements> _elementsList;
		List<Panel> _panels;
		ConverterReader _converter;
		SceneManager _sceneManager;
		Vector3[] _originalPoints;
		int[] _originalIndices;
		Vector3[] _originalNormals;
		float _scale = 1f;
		bool _randomized;
		Color _modelColor = Color.Gray;
		Entity _entity;
		Random _random = new ();

		public GuiManager(GraphicsDevice graphicsDevice)
		{
			_spriteBatch = new SpriteBatch(graphicsDevice);
		}

		public void Init(ConverterReader converter, SceneManager sceneManager)
		{
			_elementsList = new ();
			_panels = new ();
			_converter = converter;
			_sceneManager = sceneManager;
		}

		public bool Update(InputManager inputManager)
		{
			Vector2 mousePos = inputManager.GetMousePos();
			bool cursorOnGui = false;
			foreach(Elements obj in _elementsList)
			{
				if(obj is IHitTest hit && hit.IsCursorInArea(mousePos)) cursorOnGui = true;
				if(obj is RollDownList list) list.UpdateEntries(inputManager);
				obj.Update(inputManager);
			}
			return cursorOnGui;
		}

		public void Draw()
		{
			_spriteBatch.Begin(blendState: BlendState.AlphaBlend,samplerState: SamplerState.PointClamp);
			foreach(Elements obj in _elementsList)
			{
				obj.Draw(_spriteBatch);
				if(obj is RollDownList list) list.DrawEntries(_spriteBatch);
			}
			_spriteBatch.End();
		}

		public void AddElement(Elements element)
		{
			_elementsList.Add(element);
			_elementsList.Sort((a,b) => a.Zindex.CompareTo(b.Zindex));
			if(element is Panel panel) _panels.Add(panel);
		}

		public void ShowPanel(Panel panel)
		{
			bool show = !panel.Visible;
			foreach(Panel p in _panels) p.Visible = false;
			if(show)
			{
				panel.Synchronize();
				panel.Visible = true;
			}
		}

		public void LoadModel(String path)
		{
			(Vector3[],int[],Vector3[]) mesh = _converter.Load(path);
			if(mesh.Item1 == null)
			{
				Console.WriteLine("Failed to load model");
				return;
			}
			_originalPoints = mesh.Item1;
			_originalIndices = mesh.Item2;
			_originalNormals = mesh.Item3;
			_randomized = false;
			SetScale(1f);
			Console.WriteLine("Opened file");
			Console.WriteLine(path);
		}

		public void SetColor(Color color)
		{
			_modelColor = color;
			_entity?.ZmienKolor(color);
		}

		public void SetScale(float value)
		{
			_scale = value;
			RefreshModel();
		}

		public void Randomize()
		{
			_randomized = true;
			RefreshModel();
		}

		public void Reset()
		{
			_randomized = false;
			_scale = 1f;
			_modelColor = Color.Gray;
			RefreshModel();
		}

		void RefreshModel()
		{
			if(_originalPoints == null) return;
			Vector3[] points = new Vector3[_originalPoints.Length];
			float amplitude = 0f;
			if(_randomized)
			{
				Vector3 min = new (float.MaxValue,float.MaxValue,float.MaxValue);
				Vector3 max = new (float.MinValue,float.MinValue,float.MinValue);
				foreach(Vector3 p in _originalPoints)
				{
					min = Vector3.Min(min,p);
					max = Vector3.Max(max,p);
				}
				amplitude = (max - min).Length() * 0.2f;
			}
			for(int i = 0; i < _originalPoints.Length; i++)
			{
				Vector3 p = _originalPoints[i];
				if(_randomized)
				{
					p += new Vector3(
						(float)(_random.NextDouble() - 0.5) * amplitude,
						(float)(_random.NextDouble() - 0.5) * amplitude,
						(float)(_random.NextDouble() - 0.5) * amplitude
					);
				}
				points[i] = p * _scale;
			}
			_sceneManager.ClearEntities();
			Entity next = new (points,_originalIndices,_originalNormals,_modelColor);
			_sceneManager.AddEntity(next);
			_entity = next;
		}
	}
}
