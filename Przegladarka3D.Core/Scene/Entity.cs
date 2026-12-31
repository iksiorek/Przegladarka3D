namespace Przegladarka3D.Core.Scene;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Entity: Object3D,IDisposable
{

	struct VertexPositionColorNormal
	{
	    public Vector3 Position;
	    public Color Color;
	    public Vector3 Normal;
	    // specjalna klasa do definicji ulozenia w pamieci VRAM GPU 
	    public readonly static VertexDeclaration VertexDeclaration = new VertexDeclaration
	    (
	        new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
	        new VertexElement(sizeof(float) * 3, VertexElementFormat.Color, VertexElementUsage.Color, 0),
	        new VertexElement(sizeof(float) * 3 + 4, VertexElementFormat.Vector3, VertexElementUsage.Normal, 0)
	    );
	}

	bool _disposed;
	Matrix _originModel;
	VertexPositionColorNormal[] _mesh;
	VertexBuffer _vertexBuffer;
	IndexBuffer _indexBuffer;
	int[] _indicies;
	Color _color;

	public Entity( Vector3[] posVerticles, int[] indicies, Vector3[] normalList, Color meshColor )
	{
		_mesh = new VertexPositionColorNormal[posVerticles.Length];
		_color = meshColor;			
		//Poprawic kiedys 
		// TODO: zainicjalizowac _mesh
		for(int i = 0; i < posVerticles.Length; i++)
		{
		    _mesh[i].Color = _color;
		    _mesh[i].Position = posVerticles[i];
		}
		for(int i = 0; i <normalList.Length;i++)
		{
		 _mesh[i].Normal = normalList[i];
		}
		for(int i = 0; i < _mesh.Length;i++)
		{
		    _mesh[i].Normal.Normalize();
		}
		_indicies = indicies;
		Pos3D = GetCenterBoundingBox() * new Vector3(-1,-1,-1);
		Rotation = new Vector3(0,0,0);
		Scale = new Vector3(1,1,1);
		_originModel = Matrix.CreateScale(Scale)*Matrix.CreateFromYawPitchRoll(Rotation.X,Rotation.Y,Rotation.Z)*Matrix.CreateTranslation(Pos3D.X,Pos3D.Y,Pos3D.Z);

    }

	public override void Update()
	{
	}

	public override void Draw(GraphicsDevice graphicsDevice, BasicEffect effect)
	{
		if(_indexBuffer == null)
		{
	    _vertexBuffer = new VertexBuffer(graphicsDevice, VertexPositionColorNormal.VertexDeclaration ,_mesh.Length, BufferUsage.WriteOnly);
	    _vertexBuffer.SetData(_mesh);
	    _indexBuffer = new IndexBuffer(graphicsDevice,IndexElementSize.ThirtyTwoBits,_indicies.Length, BufferUsage.WriteOnly);
	    _indexBuffer.SetData<int>(_indicies,0,_indicies.Length);            
		}		

		graphicsDevice.SetVertexBuffer(_vertexBuffer);
		graphicsDevice.Indices = _indexBuffer;
		effect.World = _originModel;

	    foreach (EffectPass pass in effect.CurrentTechnique.Passes)
	    {
	    pass.Apply();
	    graphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList,0,0,(_indicies.Length/3));
	    }
	}

	public void ZmienKolor(Color kolor)
	{
		_color = kolor;
		for(int i = 0; i < _mesh.Length; i++)
		{
			_mesh[i].Color = kolor;
		}
		if(_vertexBuffer != null && !_vertexBuffer.IsDisposed)
		{
			_vertexBuffer.SetData(_mesh);
		}
	}

	public Vector3 GetCenterBoundingBox()
	{
		float xMin = float.MaxValue;
		float xMax = float.MinValue;
		float yMin = float.MaxValue;
		float yMax = float.MinValue;
		float zMin = float.MaxValue;
		float zMax = float.MinValue;
		for(int i  = 0; i< _mesh.Length;i++)
		{
			if(_mesh[i].Position.X >= xMax)
			{
				xMax = _mesh[i].Position.X;					
			}
			if(_mesh[i].Position.X <= xMin)
			{
				xMin = _mesh[i].Position.X;
			}

			if(_mesh[i].Position.Y >= yMax)
			{
				yMax = _mesh[i].Position.Y;					
			}
			if(_mesh[i].Position.Y <= yMin)
			{
				yMin = _mesh[i].Position.Y;
			}

			if(_mesh[i].Position.Z >= zMax)
			{
				zMax = _mesh[i].Position.Z;					
			}
			if(_mesh[i].Position.Z <= zMin)
			{
				zMin = _mesh[i].Position.Z;
			}
		}
		return new Vector3((xMin+xMax)/2,(yMin+yMax)/2,(zMin+zMax)/2); 
	}

    public void Dispose()
    {
	    if (_disposed) return;
	    _disposed = true;

	    _vertexBuffer?.Dispose();
	    _vertexBuffer = null;

	    _indexBuffer?.Dispose();
	    _indexBuffer = null;
    }
}
