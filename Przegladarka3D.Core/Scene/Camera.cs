using System;
using Microsoft.Xna.Framework;
namespace Przegladarka3D.Core.Scene;
public class Camera
{
    public Vector3 CamTarget{get;set;}
    public Vector3 CamPosition{get;set;}
    public Matrix ProjectionMatrix{get;set;}
    public Matrix ViewMatrix{get;set;}
	public float ArcballSensitivity = 3f;
	public float ZoomSensitivity = 2f;

	const float _defaultFov = 45f;
	const float _defaultNear = 1f;
	const float _defaultFar = 1000f;
	const float _defaultDistance = 500f;

    Vector3 _startDirection;
	float _radius = _defaultDistance;
	float _targetRadius = _defaultDistance;
	float _fov = _defaultFov;
	float _nearPlane = _defaultNear;
	float _farPlane = _defaultFar;
	float _aspect = 16f/9f;
	Quaternion _orientation = Quaternion.Identity;
	Quaternion _baseOrientation;
	Vector2 _dragStart;
	bool _dragging;

	public float Fov
	{
		get => _fov;
		set
		{
			_fov = MathHelper.Clamp(value,20f,120f);
			UpdateProjection();
		}
	}
	public float NearPlane
	{
		get => _nearPlane;
		set
		{
			_nearPlane = MathHelper.Clamp(value,0.1f,Math.Max(0.1f,_targetRadius - Margin(_targetRadius)));
			UpdateProjection();
		}
	}
	public float FarPlane
	{
		get => _farPlane;
		set
		{
			_farPlane = MathHelper.Clamp(value,MinFar,100000f);
			UpdateProjection();
		}
	}
	public float Distance
	{
		get => _targetRadius;
		set
		{
			_targetRadius = MathHelper.Clamp(value,10f,10000f);
			AdjustPlanes();
			_radius = _targetRadius;
			UpdateView();
		}
	}
	public Quaternion Orientation
	{
		get => _orientation;
		set
		{
			_orientation = Quaternion.Normalize(value);
			_baseOrientation = _orientation;
			UpdateView();
		}
	}
	public float MaxNear => MathF.Max(0.1f,_targetRadius - Margin(_targetRadius));
	public float MinFar => MathF.Max(_nearPlane + 1f,_targetRadius + Margin(_targetRadius));

	public Camera()
	{
	    CamTarget = new Vector3(0f,0f,0f);
        CamPosition = new Vector3(0f,0f,_defaultDistance);
		Vector3 startOffset = CamPosition - CamTarget;
		_startDirection = Vector3.Normalize(startOffset);
		_baseOrientation = _orientation;
		UpdateProjection();
		UpdateView();
	}

	public void SetAspect(float aspect)
	{
		_aspect = Math.Max(0.1f,aspect);
		UpdateProjection();
	}

	void UpdateProjection()
	{
		ProjectionMatrix = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(_fov),_aspect,_nearPlane,Math.Max(_nearPlane + 1f,_farPlane));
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
		_targetRadius = MathHelper.Clamp(_targetRadius - val/ZoomSensitivity,10f,10000f);
		AdjustPlanes();
	}

	public void UpdateZoom(float dt)
	{
		float previous = _radius;
		_radius = MathHelper.Lerp(_radius,_targetRadius,MathHelper.Clamp(dt*12f,0f,1f));
		if(MathF.Abs(_radius - _targetRadius) < 0.01f) _radius = _targetRadius;
		if(previous != _radius) UpdateView();
	}

	float Margin(float distance) => MathF.Max(10f,distance * 0.05f);

	void AdjustPlanes()
	{
		float margin = Margin(_targetRadius);
		_nearPlane = MathHelper.Clamp(_nearPlane,0.1f,Math.Max(0.1f,_targetRadius - margin));
		_farPlane = MathHelper.Clamp(_farPlane,MathF.Max(_nearPlane + 1f,_targetRadius + margin),100000f);
		UpdateProjection();
	}

	public void Reset()
	{
		_dragging = false;
		Fov = _defaultFov;
		Distance = _defaultDistance;
		NearPlane = _defaultNear;
		FarPlane = _defaultFar;
		Orientation = Quaternion.Identity;
	}
}
