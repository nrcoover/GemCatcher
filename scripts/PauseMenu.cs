using Godot;

public partial class PauseMenu : Control
{
	[Export] MenuModal _pauseMenu;

	[Export] GemButton _continueButton;
	[Export] GemButton _restartButton;
	[Export] GemButton _exitButton;

	private bool _isPaused = false;

	public override void _Ready()
	{
		SubscribeToSignals();

		Hide();
		_pauseMenu.Show();
	}

  public override void _UnhandledInput(InputEvent @event)
  {
		if (@event.IsActionPressed("ui_cancel"))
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

	private void SubscribeToSignals()
	{
		_continueButton.Pressed += OnContinueClicked;
		_restartButton.Pressed += OnRestartClicked;
		_exitButton.Pressed += OnExitClicked;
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

	private void HandlePausing()
	{
		TogglePaused();
		HandlePauseMenuVisibilty();
		HandleGamePausedState();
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
}
