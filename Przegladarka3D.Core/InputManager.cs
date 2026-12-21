using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
namespace Przegladarka3D.Core;

public enum MouseButton{ Left, Middle, Right, X1, X2 }

public class InputManager{
	KeyboardState _currentKeyboard;
	KeyboardState _previousKeyboard;
	MouseState _currentMouseState;	
	MouseState _previousMouseState;	

	public InputManager(){
		_currentMouseState = Mouse.GetState();
		_previousMouseState = _currentMouseState;
	}
	public void Update(GameTime gameTime){
		_previousKeyboard = _currentKeyboard;
        _currentKeyboard = Keyboard.GetState();
		_previousMouseState = _currentMouseState;
		_currentMouseState = Mouse.GetState();
	}

	static ButtonState StateOf(MouseState state, MouseButton button){
		return button switch{
			MouseButton.Left   => state.LeftButton,
			MouseButton.Middle => state.MiddleButton,
			MouseButton.Right  => state.RightButton,
			MouseButton.X1     => state.XButton1,
			MouseButton.X2     => state.XButton2,
			_                  => ButtonState.Released
		};
	}

	// sprawdzenie danego przycisku
	public bool GetButtonMouseState(MouseButton buttonMouse){
		return StateOf(_currentMouseState, buttonMouse) == ButtonState.Pressed;
	}
	public bool IsMouseCliked(MouseButton buttonMouse){
		return StateOf(_currentMouseState, buttonMouse) == ButtonState.Pressed && StateOf(_previousMouseState, buttonMouse) == ButtonState.Released;
	}

	public Vector2 GetDeltaMouseXY(){
				return new Vector2((_currentMouseState.X - _previousMouseState.X),(_currentMouseState.Y - _previousMouseState.Y));
	}
	public int GetMouseScrollDelta(){
		return _currentMouseState.ScrollWheelValue-_previousMouseState.ScrollWheelValue;
	}
	public Vector2 GetMousePos(){
		return new Vector2(_currentMouseState.X,_currentMouseState.Y);
	}

	public bool IsKeyDown(Keys key){
	        return _currentKeyboard.IsKeyDown(key);
	    }

    public bool IsKeyPressed(Keys key){
	        return _currentKeyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);
	    }
}
