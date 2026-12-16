using Microsoft.Xna.Framework;

interface IClick{
	
	bool IsCursorInArea(Vector2 mousepos);
	void OnClick();
	void NotClicked();
//	void OnHover();
	
}
