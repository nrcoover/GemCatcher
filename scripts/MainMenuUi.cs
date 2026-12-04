using System.Collections.Generic;
using GemCatcher.utils;
using Godot;

public partial class MainMenuUi : Control
{
	[Export] private Control _mainMenuControls;
	[Export] private TextureButton _playButton;
	[Export] private TextureButton _infiniteModeButton;
	[Export] private TextureButton _rulesButton;
	[Export] private TextureButton _movesButton;
	[Export] private TextureButton _quitButton;
	[Export] private TextureButton _creditsButton;
	[Export] private GemButton _highScoresButton;
	[Export] private GemButton _resetChildsPlayHighScoreButton;
	[Export] private GemButton _restoreChildsPlayHighScoreButton;
	[Export] private GemButton _resetNormalHighScoreButton;
	[Export] private GemButton _restoreNormalHighScoreButton;
	[Export] private GemButton _resetStellarHighScoreButton;
	[Export] private GemButton _restoreStellarHighScoreButton;
	[Export] private GemButton _resetAllHighScoresButton;
	[Export] private GemButton _restoreAllHighScoresButton;
	[Export] private GemButton _helloButton;
	[Export] private GemButton _thankYouButton;
	[Export] private GemButton _childsPlayModeButton;
	[Export] private GemButton _normalModeButton;
	[Export] private GemButton _stellarModeButton;
	[Export] private GemButton _infiniteChildsPlayModeButton;
	[Export] private GemButton _infiniteNormalModeButton;
	[Export] private GemButton _infiniteStellarModeButton;

	[Export] private Control _modalControls;
	[Export] private MenuModal _movesModal;
	[Export] private MenuModal _rulesModal;
	[Export] private MenuModal _creditsModal;
	[Export] private MenuModal _helloModal;
	[Export] private MenuModal _playModeModal;
	[Export] private MenuModal _infiniteModeModal;
	[Export] private MenuModal _highScoresModal;
	
	[Export] private Label _titleLayer1;
	[Export] private Label _titleLayer2;
	[Export] private Label _titleLayer3;
	[Export] private Label _titleLayer4;
	[Export] private Label _titleLayer5;
	[Export] private Label _titleLayer6;
	[Export] private Label _childsPlayHighScoreLabel;
	[Export] private Label _childsPlayStagesWonLabel;
	[Export] private Label _normalHighScoreLabel;
	[Export] private Label _normalStagesWonLabel;
	[Export] private Label _stellarHighScoreLabel;
	[Export] private Label _stellarStagesWonLabel;
	[Export] private Label _keysLabel;
	[Export] private Label _normalGameplayDescription;
	[Export] private Label _infiniteGameplayDescription;

	[Export] private Timer _titleTimer;
	[Export] private Control _titleContainer;
	[Export] private HBoxContainer _highScoreContainer;
	[Export] private HBoxContainer _normalPlayModeButtonsContainer;
	[Export] private HBoxContainer _infinitePlayModeButtonsContainer;

	[Export] private AudioStreamPlayer _thankYouAudio;

	private Dictionary<Label, Vector2> _baseScales = [];
	private Dictionary<Label, Color> _baseColors = [];

	private bool _isAnimatingTitle = false;
	private bool _isFirstAnimationRun = false;
	private bool _isDifficultySelectionActive = false;
	private bool _isCursorWithinButtonsBox = false;

	private Control _lastFocusedControl;
	private readonly Dictionary<Control, Control.FocusModeEnum> _savedFocusModes = new();
	private MenuModal _activeModal;

	private readonly Dictionary<BaseButton, Control.MouseFilterEnum>
    _originalMouseFilters = new();

	public override void _Ready()
	{
		SubscribeToSignals();

		CloseAllModals();

		HandleStartupUI();

		_isFirstAnimationRun = true;

		HandleHighScoreDisplays();
		InitializeTitleColors();
		HandleLabelTweeningAsync();
		SetThankYouButtonVisibility();
		SetHelloButtonVisibility();
		ResetThankYouButton();
		HandleInfiniteModeButtonsDisplays();
	}

	public override void _Process(double delta)
	{
		Control focused = null;

		if (UIInputManager.Instance.CurrentMode == UIInputManager.InputMode.MouseKeyboard)
		{
			focused = GetViewport().GuiGetHoveredControl();
		}
		else if (UIInputManager.Instance.CurrentMode == UIInputManager.InputMode.Gamepad)
		{
			focused = GetViewport().GuiGetFocusOwner();
		}

		if (focused != null && CustomDebug.IsDebugging)
		{
			GD.Print($"GUI FOCUS: {focused.Name}");
		}

		if (_isDifficultySelectionActive)
		{
			HandleGameDifficultyDescription(focused);
		}
	}

  public override void _UnhandledInput(InputEvent @event)
	{
		if (_activeModal != null)
		{
			return;
		}

		if (UIInputManager.Instance.CurrentMode != UIInputManager.InputMode.Gamepad)
		{
			return;
		}

		bool navigationPressed = @event.IsActionPressed("ui_up")
			|| @event.IsActionPressed("ui_down") 
			|| @event.IsActionPressed("ui_left") 
			|| @event.IsActionPressed("ui_right") 
			|| @event.IsActionPressed("ui_focus_prev") 
			|| @event.IsActionPressed("ui_focus_next");

		if (navigationPressed && !IsAnyControlFocused())
		{
			_playButton.CallDeferred(Control.MethodName.GrabFocus);
		}
	}

  public override void _ExitTree()
  {
    UnsubscribeFromSignals();
  }



#region Signals

  public void SubscribeToSignals()
	{
		SignalManager.Instance.SaveDataReset += OnSaveDataReset;
		UIInputManager.Instance.InputModeChanged += OnInputModeChanged;
		_titleTimer.Timeout += OnTitleTimeout;
		_movesModal.Closed += OnModalClosed;
		_rulesModal.Closed += OnModalClosed;
		_creditsModal.Closed += OnModalClosed;
		_helloModal.Closed += OnModalClosed;
		_playModeModal.Closed += OnModalClosed;
		_infiniteModeModal.Closed += OnModalClosed;
		_highScoresModal.Closed += OnModalClosed;
		_playButton.Pressed += OnPlayClicked;
		_rulesButton.Pressed += OnRulesClicked;
		_movesButton.Pressed += OnMovesClicked;
		_quitButton.Pressed += OnQuitClicked;
		_creditsButton.Pressed += OnCreditsClicked;
		_highScoresButton.Pressed += OnHighScoresClicked;
		_resetChildsPlayHighScoreButton.Pressed += OnResetChildsPlayHighScoreClicked;
		_restoreChildsPlayHighScoreButton.Pressed += OnRestoreChildsPlayHighScoreClicked;
		_resetNormalHighScoreButton.Pressed += OnResetNormalHighScoreClicked;
		_restoreNormalHighScoreButton.Pressed += OnRestoreNormalHighScoreClicked;
		_resetStellarHighScoreButton.Pressed += OnResetStellarHighScoreClicked;
		_restoreStellarHighScoreButton.Pressed += OnRestoreStellarHighScoreClicked;
		_resetAllHighScoresButton.Pressed += OnResetAllHighScoresClicked;
		_restoreAllHighScoresButton.Pressed += OnRestoreAllHighScoresClicked;
		_infiniteModeButton.Pressed += OnInfiniteModeClicked;
		_helloButton.Pressed += OnHelloClicked;
		_thankYouButton.Pressed += OnThankYouClicked;
		_thankYouAudio.Finished += OnThankYouAudioFinished;
		_childsPlayModeButton.Pressed += OnChildsPlayModeClicked;
		_normalModeButton.Pressed += OnNormalPlayModeClicked;
		_stellarModeButton.Pressed += OnStellarPlayModeClicked;
		_infiniteChildsPlayModeButton.Pressed += OnInfiniteChildsPlayModeClicked;
		_infiniteNormalModeButton.Pressed += OnInfiniteNormalPlayModeClicked;
		_infiniteStellarModeButton.Pressed += OnInfiniteStellarPlayModeClicked;
		_normalPlayModeButtonsContainer.MouseEntered += OnMouseEnteredButtonsContainer;
		_infinitePlayModeButtonsContainer.MouseEntered += OnMouseEnteredButtonsContainer;
		_normalPlayModeButtonsContainer.MouseExited += OnMouseExitedButtonsContainer;
		_infinitePlayModeButtonsContainer.MouseExited += OnMouseExitedButtonsContainer;
	}

	public void UnsubscribeFromSignals()
	{
		SignalManager.Instance.SaveDataReset -= OnSaveDataReset;
		UIInputManager.Instance.InputModeChanged -= OnInputModeChanged;
	}

  private void OnSaveDataReset()
  {
    HandleHighScoreDisplays();
		HandleInfiniteModeButtonsDisplays();
		SetThankYouButtonVisibility();
  }

	private void OnInputModeChanged(UIInputManager.InputMode inputMode)
	{
		bool isMouseKeyboard =
			inputMode == UIInputManager.InputMode.MouseKeyboard;

		UpdateButtonMouseInteraction(isMouseKeyboard);
		UpdateMovesModalInstructionsText(inputMode);

		if (isMouseKeyboard)
		{
			ClearAllFocus();
			return;
		}
		else
		{
			_isCursorWithinButtonsBox = false;
		}

		if (_activeModal != null)
		{
			_activeModal.GrabInitialFocus();
			return;
		}

		if (!IsAnyControlFocused())
		{
			_playButton.CallDeferred(Control.MethodName.GrabFocus);
		}
	}

  private void OnTitleTimeout()
  {
    HandleLabelTweeningAsync();
  }

	private void OnModalClosed(MenuModal modal)
	{
		if (_activeModal != modal)
		{
			return;
		}

		if (modal == _playModeModal || modal == _infiniteModeModal)
		{
			_isDifficultySelectionActive = false;
		}

		_activeModal = null;

		SetControlsFocusEnabled(_mainMenuControls, true);

		if (UIInputManager.Instance.CurrentMode == UIInputManager.InputMode.Gamepad)
		{
			RestorePreviousFocus();
		}
		else
		{
			ClearAllFocus();
		}
	}

#endregion



#region Button Signals

	private void OnPlayClicked()
  {
		_isDifficultySelectionActive = true;
		OpenModal(_playModeModal);
  }

  private void OnRulesClicked()
	{
		OpenModal(_rulesModal);
	}

  private void OnMovesClicked()
	{
		OpenModal(_movesModal);
	}
	
	private void OnQuitClicked()
  {
    LevelManager.Instance.QuitGame();
  }

  private void OnCreditsClicked()
	{
		OpenModal(_creditsModal);
	}

	private void OnHighScoresClicked()
	{
		OpenModal(_highScoresModal);
	}
	
  private void OnResetChildsPlayHighScoreClicked()
  {
		// TODO: Reconfigure how Infinite mode sets various properties as available
		// GameManager.Instance.SetGameModeNormal();
		SaveDataManager.Instance.ResetChildsPlayHighScore();
  }

  private void OnRestoreChildsPlayHighScoreClicked()
  {
    SaveDataManager.Instance.RestoreChildsPlayHighScore();
  }

	private void OnResetNormalHighScoreClicked()
  {
		// GameManager.Instance.SetGameModeNormal();
		SaveDataManager.Instance.ResetNormalHighScore();
  }

  private void OnRestoreNormalHighScoreClicked()
  {
    SaveDataManager.Instance.RestoreNormalHighScore();
  }

	private void OnResetStellarHighScoreClicked()
  {
		// GameManager.Instance.SetGameModeNormal();
		SaveDataManager.Instance.ResetStellarHighScore();
  }

  private void OnRestoreStellarHighScoreClicked()
  {
    SaveDataManager.Instance.RestoreStellarHighScore();
  }

	private void OnResetAllHighScoresClicked()
  {
		// GameManager.Instance.SetGameModeNormal();
		SaveDataManager.Instance.ResetSaveData();
  }

  private void OnRestoreAllHighScoresClicked()
  {
    SaveDataManager.Instance.RestoreHighScores();
  }

	private void OnInfiniteModeClicked()
	{
		_isDifficultySelectionActive = true;
		OpenModal(_infiniteModeModal);
	}

	private void OnChildsPlayModeClicked()
	{
		GameManager.Instance.SetGameDifficultyMode(
			GameManager.GameDifficulty.CHILDSPLAY
		);

		PlayNormalMode();
	}

	private void OnNormalPlayModeClicked()
	{
		GameManager.Instance.SetGameDifficultyMode(
			GameManager.GameDifficulty.NORMAL
		);

		PlayNormalMode();
	}

	private void OnStellarPlayModeClicked()
	{
		GameManager.Instance.SetGameDifficultyMode(
			GameManager.GameDifficulty.STELLAR
		);

		PlayNormalMode();
	}

	private void OnInfiniteChildsPlayModeClicked()
	{
		GameManager.Instance.SetGameDifficultyMode(
			GameManager.GameDifficulty.CHILDSPLAY
		);

		PlayInfiniteMode();
	}

	private void OnInfiniteNormalPlayModeClicked()
	{
		GameManager.Instance.SetGameDifficultyMode(
			GameManager.GameDifficulty.NORMAL
		);
		
		PlayInfiniteMode();
	}

	private void OnInfiniteStellarPlayModeClicked()
	{
		GameManager.Instance.SetGameDifficultyMode(
			GameManager.GameDifficulty.STELLAR
		);
		
		PlayInfiniteMode();
	}

	private void OnHelloClicked()
	{
		OpenModal(_helloModal);
	}

	private void OnThankYouClicked()
	{
		CloseAllModals();

		_thankYouButton.DisableButton();
		_thankYouAudio.Play();
	}

	private void OnThankYouAudioFinished()
	{
		ResetThankYouButton();
	}

	private void OnMouseEnteredButtonsContainer()
	{
		_isCursorWithinButtonsBox = true;
	}

	private void OnMouseExitedButtonsContainer()
	{
		_isCursorWithinButtonsBox = false;
	}

#endregion



#region Utilities
	
	private void CloseAllModals()
	{
		_rulesModal.Visible = false;
		_movesModal.Visible = false;
		_creditsModal.Visible = false;
		_helloModal.Visible = false;
		_playModeModal.Visible = false;
		_infiniteModeModal.Visible = false;
		_highScoresModal.Visible = false;
	}

	private void PlayNormalMode()
	{
		GameManager.Instance.SetGameModeNormal();
		SaveDataManager.Instance.MarkGameAsPlayed();
		LevelManager.Instance.LoadGame();
	}

	private void PlayInfiniteMode()
	{
		GameManager.Instance.SetGameModeInfinite();
		LevelManager.Instance.LoadGame();
	}

	private void InitializeTitleColors()
	{
		StoreLabelDefaults(_titleLayer1, Constants.CustomColors.PurplePastelle);
		StoreLabelDefaults(_titleLayer2, Constants.CustomColors.BluePastelle);
		StoreLabelDefaults(_titleLayer3, Constants.CustomColors.GreenPastelle);
		StoreLabelDefaults(_titleLayer4, Constants.CustomColors.YellowPastelle);
		StoreLabelDefaults(_titleLayer5, Constants.CustomColors.OrangePastelle);
		StoreLabelDefaults(_titleLayer6, Constants.CustomColors.RedPastelle);
	}

	private void StoreLabelDefaults(Label label, string colorHex)
	{
		label.Modulate = new Color(colorHex);

		_baseScales[label] = label.Scale;
		_baseColors[label] = label.Modulate;
	}
	
  private void HandleHighScoreDisplays()
  {
    HandleChildsPlayScoreDisplay();
		HandleNormalScoreDisplay();
		HandleStellarScoreDisplay();
  }

	private void HandleChildsPlayScoreDisplay()
	{
		int highScoreChildsPlay = SaveDataManager.Instance.HighScoreChildsPlay;
		int stagesWonChildsPlay = GetStagesWonFromScore(highScoreChildsPlay);

		_childsPlayHighScoreLabel.Text = $"High Score: {highScoreChildsPlay}";
		_childsPlayStagesWonLabel.Text = $"Stages Won: {stagesWonChildsPlay}";
	}

	private void HandleNormalScoreDisplay()
	{
		int highScoreNormal = SaveDataManager.Instance.HighScoreNormal;
		int stagesWonNormal = GetStagesWonFromScore(highScoreNormal);

		_normalHighScoreLabel.Text = $"High Score: {highScoreNormal}";
		_normalStagesWonLabel.Text = $"Stages Won: {stagesWonNormal}";
	}

	private void HandleStellarScoreDisplay()
	{
		int highScoreStellar = SaveDataManager.Instance.HighScoreStellar;
		int stagesWonStellar = GetStagesWonFromScore(highScoreStellar);

		_stellarHighScoreLabel.Text = $"High Score: {highScoreStellar}";
		_stellarStagesWonLabel.Text = $"Stages Won: {stagesWonStellar}";
	}

	private int GetStagesWonFromScore(int score)
	{
		return score / GameManager.STAGE_ADVANCEMENT_INCREMENTOR;
	}

	private void HandleInfiniteModeButtonsDisplays()
	{
		if (SaveDataManager.Instance.IsInfiniteModeUnlocked)
		{
			ShowInfiniteModeButton();
		}
		else
		{
			HideInfiniteModeButton();
		}

		HandleInfiniteModeModalButtonsVisibility();
	}
	
	private void HandleInfiniteModeModalButtonsVisibility()
	{
		if (SaveDataManager.Instance.HasWonStellarPlay)
		{
			_infiniteChildsPlayModeButton.EnableButton();
			_infiniteNormalModeButton.EnableButton();
			_infiniteStellarModeButton.EnableButton();
		}
		else if (SaveDataManager.Instance.HasWonNormalPlay)
		{
			_infiniteChildsPlayModeButton.EnableButton();
			_infiniteNormalModeButton.EnableButton();
			_infiniteStellarModeButton.DisableButton();
		}
		else if (SaveDataManager.Instance.HasWonChildsPlay)
		{
			_infiniteChildsPlayModeButton.EnableButton();
			_infiniteNormalModeButton.DisableButton();
			_infiniteStellarModeButton.DisableButton();
		}
		else
		{
			_infiniteChildsPlayModeButton.DisableButton();
			_infiniteNormalModeButton.DisableButton();
			_infiniteStellarModeButton.DisableButton();
		}
	}

	private void HideInfiniteModeButton()
	{
		_infiniteModeButton.Hide();
	}

	private void ShowInfiniteModeButton()
	{
		_infiniteModeButton.Show();
	}

	private void SetThankYouButtonVisibility()
	{
		_thankYouButton.Visible = SaveDataManager.Instance.IsInfiniteModeUnlocked;
	}

	private void SetHelloButtonVisibility()
	{
		_helloButton.Visible = SaveDataManager.Instance.HasPlayedGame;
	}

	private void ResetThankYouButton()
	{
		_thankYouButton.EnableButton();
	}

#endregion



#region Async Operations
		
  private async void HandleLabelTweeningAsync()
	{
		if (_isFirstAnimationRun)
		{
			await ToSignal(GetTree().CreateTimer(2.0f), SceneTreeTimer.SignalName.Timeout);
			_isFirstAnimationRun = false;
			_titleTimer.Start();
		}
		
		if (_isAnimatingTitle) return;

		_isAnimatingTitle = true;

		var labels = _titleContainer.GetChildren();

		float delayBetweenLabels = 0.16f;

		foreach (Node node in labels)
		{
			if (node is Label label)
			{
				CreateColorScaleTween(label);

				await ToSignal(
					GetTree().CreateTimer(delayBetweenLabels),
					SceneTreeTimer.SignalName.Timeout
				);
			}
		}

		var reverseLabels = new Godot.Collections.Array<Node>(labels);
		reverseLabels.RemoveAt(reverseLabels.Count - 1);
		reverseLabels.Reverse();

		foreach (Node node in reverseLabels)
		{
			if (node is Label label)
			{
				CreateColorScaleTween(label);

				await ToSignal(
					GetTree().CreateTimer(delayBetweenLabels),
					SceneTreeTimer.SignalName.Timeout
				);
			}
		}

		_isAnimatingTitle = false;
	}

#endregion



#region Tweens
	
	private void CreateColorScaleTween(Label label)
	{
		float tweenTime = 0.22f;
		float scaleMultiplier = 1.015f;

		Vector2 originalScale = _baseScales[label];
		Color originalColor = _baseColors[label];
		Color flashColor = originalColor.Lightened(0.45f);

		Tween tween = CreateTween();

		tween.SetParallel(true);

		tween.TweenProperty(
			label,
			PropertyName.Modulate.ToString(),
			flashColor,
			tweenTime
		).SetTrans(Tween.TransitionType.Sine)
		.SetEase(Tween.EaseType.Out);

		tween.TweenProperty(
			label,
			PropertyName.Scale.ToString(),
			originalScale * scaleMultiplier,
			tweenTime
		).SetTrans(Tween.TransitionType.Sine)
		.SetEase(Tween.EaseType.Out);

		tween.SetParallel(false);

		tween.TweenProperty(
			label,
			PropertyName.Modulate.ToString(),
			originalColor,
			tweenTime
		).SetTrans(Tween.TransitionType.Sine)
		.SetEase(Tween.EaseType.InOut);

		tween.Parallel().TweenProperty(
			label,
			PropertyName.Scale.ToString(),
			originalScale,
			tweenTime
		).SetTrans(Tween.TransitionType.Sine)
		.SetEase(Tween.EaseType.InOut);
	}

#endregion



#region Handle UI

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

	private void HandleFocusControl()
	{
		_playButton.CallDeferred(MethodName.GrabFocus);
	}

	private void HandleGameDifficultyDescription(Control control)
	{
		if (control is not TextureButton && _isCursorWithinButtonsBox)
		{
			return;
		}

		if (control == _childsPlayModeButton)
		{
			_normalGameplayDescription.Text = Constants.DifficultyDescription.ChildsPlay;
		}
		else if (control == _normalModeButton)
		{
			_normalGameplayDescription.Text = Constants.DifficultyDescription.Normal;
		}
		else if (control == _stellarModeButton)
		{
			_normalGameplayDescription.Text = Constants.DifficultyDescription.Stellar;
		}
		else if (control == _infiniteChildsPlayModeButton)
		{
			_infiniteGameplayDescription.Text = Constants.DifficultyDescription.ChildsPlayInfinite;
		}
		else if (control == _infiniteNormalModeButton)
		{
			_infiniteGameplayDescription.Text = Constants.DifficultyDescription.NormalInfinite;
		}
		else if (control == _infiniteStellarModeButton)
		{
			_infiniteGameplayDescription.Text = Constants.DifficultyDescription.StellarInfinite;
		}
		else
		{
			_normalGameplayDescription.Text = Constants.DifficultyDescription.Default;
			_infiniteGameplayDescription.Text = Constants.DifficultyDescription.Default;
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

	public void OpenModal(MenuModal modal)
	{
		if (_activeModal != null)
		{
			return;
		}

		_lastFocusedControl = GetViewport().GuiGetFocusOwner();

		_activeModal = modal;

		SetControlsFocusEnabled(_mainMenuControls, false);

		modal.Open();
	}

	private void SetControlsFocusEnabled(Node root, bool enabled)
	{
		foreach (Node child in root.GetChildren())
		{
			if (child is Control control)
			{
				if (!enabled)
				{
					if (control.FocusMode != Control.FocusModeEnum.None)
					{
						_savedFocusModes[control] = control.FocusMode;
						control.FocusMode = Control.FocusModeEnum.None;
					}
				}
				else if (_savedFocusModes.TryGetValue(control, out var originalMode))
				{
					control.FocusMode = originalMode;
					_savedFocusModes.Remove(control);
				}
			}

			if (child.GetChildCount() > 0)
			{
				SetControlsFocusEnabled(child, enabled);
			}
		}
	}

	private void RestorePreviousFocus()
	{
		if (CanReceiveFocus(_lastFocusedControl))
		{
			_lastFocusedControl.CallDeferred(Control.MethodName.GrabFocus);
		}
		else
		{
			_playButton.CallDeferred(Control.MethodName.GrabFocus);
		}

		_lastFocusedControl = null;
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

	private void UpdateMovesModalInstructionsText(UIInputManager.InputMode inputMode)
	{
		var mouseKeyboardMoves = 
			"W-A-S-D Keys"
			+ "\n"
			+ "\nShift Key"
			+ "\n"
			+ "\nP Key"
			+ "\n"
			+ "\nMouse";

		var gamepadMoves =
			"Left Stick (LS), Right Stick (RS)"
			+ "\n"
			+ "\nLeft Trigger (LT), Right Trigger (RT)"
			+ "\n"
			+ "\nMenu (Start) Button"
			+ "\n"
			+ "\nD-Pad or LS and RS";

		if (inputMode == UIInputManager.InputMode.MouseKeyboard)
		{
			_keysLabel.Text = mouseKeyboardMoves;
		}
		else if (inputMode == UIInputManager.InputMode.Gamepad)
		{
			_keysLabel.Text = gamepadMoves;
		}
		else
		{
			_keysLabel.Text = mouseKeyboardMoves;
		}
	}

#endregion
}
