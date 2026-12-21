using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
namespace Przegladarka3D.Core.Scene;

public abstract class Object3D{

	protected Vector3 Pos3D;
	protected Vector3 Rotation;
	protected Vector3 Scale;
	public abstract void Draw(GraphicsDevice graphicsDevice, BasicEffect effect);
	public abstract void Update();

}
