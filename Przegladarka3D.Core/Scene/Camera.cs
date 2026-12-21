using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
namespace Przegladarka3D.Core.Scene;
public class Camera{
	
    public Vector3 CamTarget{get;set;}
    public Vector3 CamPosition{get;set;}
    public Matrix ProjectionMatrix{get;set;}
    public Matrix ViewMatrix{get;set;}
	public float ArcballSensitivity = 3f;
	public float zoomSensitivity = 2f;

    Vector3 _startDirection;
	float _radius;
	Quaternion _orientation = Quaternion.Identity;
	Quaternion _baseOrientation;
	Vector2 _dragStart;
	bool _dragging;

	public Camera()
	{
	    CamTarget = new Vector3(0f,0f,0f);
        CamPosition = new Vector3(0f,0f,500f);
		Vector3 startOffset = CamPosition - CamTarget;
		_startDirection = Vector3.Normalize(startOffset);
		_radius = startOffset.Length();
		_baseOrientation = _orientation;
		UpdateView();
	}
	public void CreatePerspectiveFOV(float angle,GraphicsDevice gd, float nearPlane, float farPlane)
	{
            ProjectionMatrix = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(angle),gd.Viewport.AspectRatio,nearPlane,farPlane);
		
	}

	private void UpdateView()
	{
		CamPosition = CamTarget + Vector3.Transform(_startDirection * _radius, _orientation);
		Vector3 up = Vector3.Transform(Vector3.Up, _orientation);
		ViewMatrix = Matrix.CreateLookAt(CamPosition, CamTarget, up);
	}

	public void BeginArcball(Vector2 mouse)
	{
		if(_dragging) return;
		_dragging = true;
		_dragStart = mouse;
		_baseOrientation = _orientation;
	}

	public void UpdateArcball(Vector2 mouse, int width, int height)
	{
		if (!_dragging || width <= 1 || height <= 1) return;
		Quaternion drag = GetArcballDelta(_dragStart, mouse, width, height);

		_orientation = Quaternion.Normalize(_baseOrientation * drag);
		UpdateView();
	}

	public void EndArcball()
	{
		_dragging = false;
	}

	private Vector3 ProjectToSphere(Vector2 mousePos, int width, int height)
	{
	    float scale = (Math.Min(width, height) - 1f) / ArcballSensitivity;
		float x = (2f * mousePos.X - width + 1f) / scale;
		float y = (height - 1f - 2f * mousePos.Y) / scale;

		float radial2 = x * x + y * y;
		const float radius2 = 1f;
		float z = (2f * radial2 <= radius2) ? -MathF.Sqrt(radius2 - radial2) : -(radius2 * 0.5f) / MathF.Sqrt(radial2);

		return Vector3.Normalize(new Vector3(x, y, z));
	}

	public Quaternion GetArcballDelta(Vector2 fromMouse, Vector2 toMouse, int width, int height)
	{
	    Vector3 v1 = ProjectToSphere(fromMouse, width, height);
	    Vector3 v2 = ProjectToSphere(toMouse, width, height);

	    Vector3 axis = Vector3.Cross(v1, v2);
		axis.Z = -axis.Z; 
	    if (axis.LengthSquared() < 1e-12f)
	        return Quaternion.Identity;

		float cosTheta = MathHelper.Clamp(
			Vector3.Dot(v1, v2) / (v1.Length() * v2.Length()), -1f, 1f);
	    float angle = MathF.Acos(cosTheta);
	    return Quaternion.CreateFromAxisAngle(Vector3.Normalize(axis), angle);
	}

	public void Zoom(float val)
	{
		_radius = MathHelper.Clamp(_radius - val/zoomSensitivity, 5f, 900f);
		UpdateView();
	}
}
