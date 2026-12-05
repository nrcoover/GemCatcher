using System.Collections.Generic;
using Godot;

public partial class PauseMenu : Control
{
	[Export] MenuModal _pauseMenu;

	[Export] GemButton _continueButton;
	[Export] GemButton _restartButton;
	[Export] GemButton _exitButton;

	private readonly Dictionary<BaseButton, Control.MouseFilterEnum>
    _originalMouseFilters = new();

	private bool _isPaused = false;

	public override void _Ready()
	{
		SubscribeToSignals();

		ProcessMode = ProcessModeEnum.Always;

		HandleStartupUI();

		Hide();
		_pauseMenu.Show();
	}

  public override void _UnhandledInput(InputEvent @event)
  {
		if (@event.IsActionPressed("ui_cancel") && _isPaused)
		{
			HandlePausing();
			GetViewport().SetInputAsHandled();
		}

    if (@event.IsActionPressed("pause"))
		{
			if (!(GameManager.Instance.CurrentGameState == (int)GameManager.GameState.PLAYING))
			{
				return;
			}

			HandlePausing();
		}
  }

  public override void _ExitTree()
  {
    UnsubscribeFromSignals();
  }

	private void SubscribeToSignals()
	{
		UIInputManager.Instance.InputModeChanged += OnInputModeChanged;
		_continueButton.Pressed += OnContinueClicked;
		_restartButton.Pressed += OnRestartClicked;
		_exitButton.Pressed += OnExitClicked;
	}

	private void UnsubscribeFromSignals()
	{
		UIInputManager.Instance.InputModeChanged -= OnInputModeChanged;
	}

	private void OnInputModeChanged(UIInputManager.InputMode inputMode)
	{
		bool isMouseKeyboard =
			inputMode == UIInputManager.InputMode.MouseKeyboard;

		UpdateButtonMouseInteraction(isMouseKeyboard);

		if (!IsVisibleInTree())
		{
			return;
		}

		if (isMouseKeyboard)
		{
			ClearAllFocus();
			return;
		}

		if (_pauseMenu.IsVisibleInTree())
		{
			_pauseMenu.GrabInitialFocus();
			return;
		}

		if (!IsAnyControlFocused())
		{
			_continueButton.CallDeferred(Control.MethodName.GrabFocus);
		}
	}

	private void OnContinueClicked()
	{
		HandlePausing();
	}

	private void OnRestartClicked()
	{
		HandlePausing();

		SignalManager.Instance.EmitResetGame();
		GetTree().ReloadCurrentScene();
	}

	private void OnExitClicked()
	{
		HandlePausing();

		SignalManager.Instance.EmitExitGame();
	}

	private void InitializePauseMenu()
	{
		if (!_isPaused || !IsVisibleInTree())
		{
			return;
		}

		bool isGamepad =
			UIInputManager.Instance.CurrentMode ==
			UIInputManager.InputMode.Gamepad;

		if (isGamepad)
		{
			_pauseMenu.GrabInitialFocus();
		}
		else
		{
			ClearAllFocus();
			RefreshMenuMouseHover();
		}
	}

	private void HandlePausing()
	{
		TogglePaused();
		HandlePauseMenuVisibilty();
		HandleGamePausedState();

		if (_isPaused)
    {
			CallDeferred(nameof(InitializePauseMenu));
    }
    else
    {
			ClearAllFocus();
    }
	}

	private void TogglePaused()
	{
		var newPausedState = !_isPaused;
		_isPaused = newPausedState;
	}

	private void HandlePauseMenuVisibilty()
	{
		if (_isPaused)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	private void HandleGamePausedState()
	{
		if (_isPaused)
		{
			UIInputManager.Instance.SetInputContext(
				UIInputManager.InputContext.Menu
			);
		}
		else
		{
			UIInputManager.Instance.SetInputContext(
				UIInputManager.InputContext.Gameplay
			);
		}

		GetTree().Paused = _isPaused;
	}

	private void HandleStartupUI()
	{
		if (UIInputManager.Instance.CurrentMode ==
    UIInputManager.InputMode.MouseKeyboard)
		{
			CallDeferred(nameof(RefreshMenuMouseHover));
		}

		CacheOriginalMouseFilters(this);

		OnInputModeChanged(UIInputManager.Instance.CurrentMode);
	}

	private void CacheOriginalMouseFilters(Node node)
	{
		if (node is BaseButton button)
		{
			_originalMouseFilters.TryAdd(button, button.MouseFilter);
		}

		foreach (Node child in node.GetChildren())
		{
			CacheOriginalMouseFilters(child);
		}
	}

	private void UpdateButtonMouseInteraction(bool allowMouseInteraction)
	{
		foreach (var entry in _originalMouseFilters)
		{
			if (!GodotObject.IsInstanceValid(entry.Key))
			{
				continue;
			}

			entry.Key.MouseFilter = allowMouseInteraction
				? entry.Value
				: Control.MouseFilterEnum.Ignore;
		}
	}

	private void RefreshMenuMouseHover()
	{
		foreach (BaseButton button in _originalMouseFilters.Keys)
		{
			if (button is GemButton gemButton
				&& GodotObject.IsInstanceValid(gemButton)
				&& gemButton.IsVisibleInTree())
			{
				gemButton.RefreshMouseHoverState();
			}
		}
	}

	private bool IsAnyControlFocused()
	{
		Control focusedControl = GetViewport().GuiGetFocusOwner();

    return focusedControl != null
			&& IsAncestorOf(focusedControl)
			&& CanReceiveFocus(focusedControl);
	}

	private void ClearAllFocus()
	{
		GetViewport().GuiReleaseFocus();
	}

	private bool CanReceiveFocus(Control control)
	{
		if (control == null || !GodotObject.IsInstanceValid(control)
			|| (!control.IsVisibleInTree())
			|| (control.FocusMode == Control.FocusModeEnum.None)
			|| (control is BaseButton button && button.Disabled)
		)
		{
			return false;
		}

		return true;
	}
}
