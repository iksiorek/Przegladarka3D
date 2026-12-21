using Przegladarka3D.Core.Gui;
namespace Przegladarka3D.Core.Scene;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Entity: Object3D,IDisposable{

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
	public Entity(string modellocal, ConverterReader konwerter){
		
            var model = konwerter.STLReader(modellocal);
            _mesh = new VertexPositionColorNormal[model.Item1.Length];
            for(int i = 0; i < model.Item1.Length; i++){
                _mesh[i].Color = Color.Aqua;
                _mesh[i].Position = model.Item1[i];
            }
            for(int i = 0; i <model.Item3.Length;i++){

             _mesh[i].Normal = model.Item3[i];
            }


            for(int i = 0; i < _mesh.Length;i++){
                _mesh[i].Normal.Normalize();
            }
			_indicies = model.Item2;
			pos3d = GetCenterBoundingBox() * new Vector3(-1,-1,-1);
			rotation = new Vector3(0,0,0);
			scale = new Vector3(1,1,1);
			_originModel = Matrix.CreateScale(scale)*Matrix.CreateFromYawPitchRoll(rotation.X,rotation.Y,rotation.Z)*Matrix.CreateTranslation(pos3d.X,pos3d.Y,pos3d.Z);

    }
	public override void Update(){}
	public override void Draw(GraphicsDevice graphicsDevice, BasicEffect effect){

			if(_indexBuffer == null){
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
	public Vector3 GetCenterBoundingBox(){
		float xMin = float.MaxValue;
		float xMax = float.MinValue;
		float yMin = float.MaxValue;
		float yMax = float.MinValue;
		float zMin = float.MaxValue;
		float zMax = float.MinValue;
		for(int i  = 0; i< _mesh.Length;i++){
				if(_mesh[i].Position.X >= xMax){
					xMax = _mesh[i].Position.X;					
				}else if(_mesh[i].Position.X <= xMin){
					xMin = _mesh[i].Position.X;
				}

				if(_mesh[i].Position.Y >= yMax){
					yMax = _mesh[i].Position.Y;					
				}else if(_mesh[i].Position.Y <= yMin){
					yMin = _mesh[i].Position.Y;
				}

				if(_mesh[i].Position.Z >= zMax){
					zMax = _mesh[i].Position.Z;					
				}else if(_mesh[i].Position.Z <= zMin){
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
