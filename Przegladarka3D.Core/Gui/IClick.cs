using Microsoft.Xna.Framework;

interface IHitTest
{
	bool IsCursorInArea(Vector2 mousePos);
}

interface IClick : IHitTest
{
	void OnClick();
	void NotClicked();
}

interface IHover
{
	void OnHover();
	void NotHovered();
}
