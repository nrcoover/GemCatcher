using System.Threading.Tasks;
using System.Linq;
using Godot;
using GemCatcher.utils;

public partial class Game : Node2D
{
	const int DEFAULT_POINT_VALUE = 1;

	[Export] private PackedScene _gemSpawner;
	[Export] private Camera _camera;

	// Music
	[Export] private AudioStreamPlayer _music;
	[Export] private AudioStreamPlayer _musicReversed;

	// SFX
	[Export] private AudioStreamPlayer _audioExplosion;
	[Export] private AudioStreamPlayer2D _scoreSound;
	[Export] private AudioStreamPlayer2D _hurtSound;
	[Export] private AudioStreamPlayer2D _healthIncreaseSound;

	// Commander Dialogue
	[Export] private AudioStreamPlayer2D _audioCommanderEncouragement;
	[Export] private AudioStreamPlayer2D _audioCommanderAdvanceStage1;
	[Export] private AudioStreamPlayer2D _audioCommanderAdvanceStage2;
	[Export] private AudioStreamPlayer2D _audioCommanderAdvanceStage3;
	[Export] private AudioStreamPlayer2D _audioCommanderCongratulations;

	// Computer Dialogue
	[Export] private AudioStreamPlayer _audioCommencingMission;
	[Export] private AudioStreamPlayer _audioMissionFailure;
	[Export] private AudioStreamPlayer _audioStageAdvancement;
	[Export] private AudioStreamPlayer _audioFinalStageAdvancement;
	[Export] private AudioStreamPlayer _audioMissionComplete;


	[Export] private Node2D _normalSpawnerContainer;
	[Export] private Node2D _victorySpawnerContainer;

	[Export] private GameSuccessScreen _gameVictoryScreen;

	[Export] private int _shakeIntensity;
	[Export] private float _shakeTime;

	private Tween _musicVolumeTween;

	private bool _isDying = false;
	private bool _isVictorious = false;
	private float _musicDefaultVolume;
	private int _lastPlayedAudioInt = 0;

	public override async void _Ready()
	{
		SubscribeToSignals();
		
		GameManager.Instance.ResetGame();
		InitializeVariables();

		ReturnJoyStickControlsToNavigation();

		await PlayGameStartSequenceAsync();
	}

  public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("test") && CustomDebug.IsDebugging)
		{
			// GameManager.Instance.SetGameStateVictory();
			SignalManager.Instance.EmitAdvanceStage();
		}

		if (@event.IsActionPressed("explode") 
				&& GameManager.Instance.CurrentGameState == (int)GameManager.GameState.VICTORY)
		{
			SignalManager.Instance.EmitPlayerSummonedExplosion();
		}

		if (@event.IsActionPressed("toggle-test") && CustomDebug.IsDebugging)
		{
			SaveDataManager.Instance.IsInfiniteModeUnlocked = !SaveDataManager.Instance.IsInfiniteModeUnlocked;
		}
	}

	public override void _ExitTree()
	{
		UnsubscribeFromSignals();
		GameManager.Instance.ResetGame();
		ReturnJoyStickControlsToNavigation();
	}

  private void InitializeVariables()
  {
    _musicDefaultVolume = _music.VolumeDb;
  }



#region Signals
	
	private void SubscribeToSignals()
	{
		SignalManager.Instance.InitiateDeathSequence += OnInitiateDeathSequenceAsync;
		SignalManager.Instance.Scored += OnScored;
		SignalManager.Instance.GemOffScreen += OnGemOffScreen;
		SignalManager.Instance.PlayerHurt += OnPlayerHurt;
		SignalManager.Instance.HealthRecovered += OnHealthRecovered;
		SignalManager.Instance.PowerUpSpawned += OnPowerUpSpawned;
		SignalManager.Instance.PowerUpRemoved += OnPowerUpRemoved;
		SignalManager.Instance.AdvanceStage += OnAdvanceStageAsync;
		SignalManager.Instance.GameVictory += OnGameVictory;
		SignalManager.Instance.PlayerSummonedExplosion += OnPlayerSummonedExplosion;
		SignalManager.Instance.ExitGame += OnExitGame;
	}

  private void UnsubscribeFromSignals() {
		SignalManager.Instance.InitiateDeathSequence -= OnInitiateDeathSequenceAsync;
		SignalManager.Instance.Scored -= OnScored;
		SignalManager.Instance.GemOffScreen -= OnGemOffScreen;
		SignalManager.Instance.PlayerHurt -= OnPlayerHurt;
		SignalManager.Instance.HealthRecovered -= OnHealthRecovered;
		SignalManager.Instance.PowerUpSpawned -= OnPowerUpSpawned;
		SignalManager.Instance.PowerUpRemoved -= OnPowerUpRemoved;
		SignalManager.Instance.AdvanceStage -= OnAdvanceStageAsync;
		SignalManager.Instance.GameVictory -= OnGameVictory;
		SignalManager.Instance.PlayerSummonedExplosion -= OnPlayerSummonedExplosion;
		SignalManager.Instance.ExitGame -= OnExitGame;
	}

  private async void OnInitiateDeathSequenceAsync()
	{
		if (_isDying)
		{
			return;
		}

		_isDying = true;

		KillAllTweens();
		StopMoveableObjectProcessing();
		StopAllAudio();
		
		await PlayDeathCameraShakeAsync();

		if (!IsInsideTree())
		{
			return;
		}

		await HandleDeathSequenceAsync();

		if (!IsInsideTree())
		{
			return;
		}
	}

	private async void InitiateVictorySequenceAsync()
	{
		if (_isVictorious)
		{
			return;
		}

		_isVictorious = true;

		SaveDataManager.Instance.SaveDataForSelectedDifficulty();

		// Play winning celebration sound
		_music.Stop();
		_audioExplosion.Play();
		_musicReversed.Play();

		await CreateTimerAsync(0.75f);

		_audioMissionComplete.Play();

		await CreateTimerAsync(2.5f);

		_audioCommanderCongratulations.Play();

		await CreateTimerAsync(2.0f);

		// Victory screen initates with fade-in animation
		_gameVictoryScreen.Visible = true;

		SignalManager.Instance.EmitInitiateVictorySequence();
	}

	private void OnScored(Color color)
	{
		if (_isDying)
		{
			return;
		}

		GameManager.Instance.IncrementScore(DEFAULT_POINT_VALUE, color);
		_scoreSound.Play();
	}
	
  private void OnPlayerHurt()
  {
    IncurDamage();
  }

	private void OnHealthRecovered()
  {
		if (_isDying)
		{
			return;
		}

		_healthIncreaseSound.Play();
  }

	private void OnGemOffScreen()
	{
		if (GameManager.Instance.CurrentGameState == (int)GameManager.GameState.VICTORY)
		{
			return;
		}

		GameManager.Instance.IncrementMissedGems();
		SignalManager.Instance.EmitPlayerHurt();
	}

  private void OnPowerUpSpawned()
	{
		DuckMusicVolume();
	}

  private void OnPowerUpRemoved()
	{
		ResetMusicVolume();
	}
	
	public async void OnAdvanceStageAsync()
	{
		if (_isDying || !IsInsideTree())
		{
			return;
		}

		_audioExplosion.Play();

		await PlayStageAdvancementSequenceAsync();

		// The player may have died while the sequence was awaiting.
		if (_isDying || !IsInsideTree())
		{
			return;
		}

		var isOddNumberedStage = GameManager.Instance.CurrentStage % 2 != 0;
		var isFirstStage = GameManager.Instance.CurrentStage == 1;
		if (isOddNumberedStage && !isFirstStage) 
		{
			InstantiateAdditionalGemSpawner();
		}

		ResetMusicVolume();
	}

	private void OnGameVictory()
	{
		InitiateVictorySequenceAsync();
		ManageVictoryScreenInputActivation();
	}

	private void OnPlayerSummonedExplosion()
	{
		_audioExplosion.Play();
	}

	private void OnExitGame()
	{
		HandleGameExit();
	}

#endregion



#region Input

  private void HandleGameExit()
	{
		UIInputManager.Instance.SetInputContext(
        UIInputManager.InputContext.Menu
    );
		
		GameManager.Instance.ResetGame();
		LevelManager.Instance.LoadMainMenu();
	}
	
#endregion
	


#region Audio

	private void StopAllAudio()
	{
		var audioStreams = Helper.GetAllObjectsInGroup(
			GetTree().Root,
			Constants.GroupNames.AudioStreams
		);

		foreach (Node audio in audioStreams)
		{
			if (audio.Name == "Explosion" || audio.Name == "HurtSound")
			{
				continue;
			}

			if (audio is AudioStreamPlayer player)
			{
				player.Stop();
			}
			else if (audio is AudioStreamPlayer2D player2D)
			{
				player2D.Stop();
			}
		}
	}

	private void DuckMusicVolume()
	{
		CreateMusicVolumeTween();
	}
	
	private async void ResetMusicVolume()
	{
		_music.VolumeDb = _musicDefaultVolume;
	}

	private void PlayStageAdvancementCommanderAudio()
	{
		var randomNumber = _lastPlayedAudioInt;

		while (randomNumber == _lastPlayedAudioInt)
		{
			randomNumber = Helper.GetRandomInt(1, 3);
		}

		_lastPlayedAudioInt = randomNumber;

		switch (randomNumber)
		{
			case 1:
				_audioCommanderAdvanceStage1.Play();
				break;
			case 2:
				_audioCommanderAdvanceStage2.Play();
				break;
			case 3:
				_audioCommanderAdvanceStage3.Play();
				break;
		}
	}
	
#endregion



#region Tweens

	private void KillAllTweens()
	{
		_musicVolumeTween?.Kill();
	}

	private void CreateMusicVolumeTween()
	{
		_musicVolumeTween = CreateTween();

		var tweenTime = .75f;
		var duckingPercentage = 1.35f;
		var adjustedVolume = _musicDefaultVolume * duckingPercentage;

		_musicVolumeTween.TweenProperty(
			_music,
			"volume_db",
			adjustedVolume,
			tweenTime
		).SetTrans(Tween.TransitionType.Cubic)
		.SetEase(Tween.EaseType.Out);
	}

#endregion



#region Asynchronous Tasks

	private async Task CreateTimerAsync(float timeInSeconds)
	{
		var tree = GetTree();

		if (tree == null)
		{
			return;
		}

		await ToSignal(
			tree.CreateTimer(timeInSeconds),
			SceneTreeTimer.SignalName.Timeout
		);
	}
	
	private async Task PlayGameStartSequenceAsync()
  {
		_audioCommencingMission.Play();

		await CreateTimerAsync(1.5f);

		_audioCommanderEncouragement.Play();
  }

	private async Task PlayDeathCameraShakeAsync()
	{
		var shakeTime = 2.0f;
		var minShakeIntensity = _shakeIntensity * 0.1f;
		var maxShakeIntensity = _shakeIntensity * 3;

		_camera.RampScreenShake(shakeTime, minShakeIntensity, maxShakeIntensity);

		await CreateTimerAsync(shakeTime);
	}

	private async Task PlayStageAdvancementSequenceAsync()
	{
    if (_isDying)
    {
			return;
    }

		if (GameManager.Instance.CurrentStage == GameManager.Instance.CurrentVictoryStage 
				&& !(GameManager.Instance.CurrentGameMode == (int)GameManager.GameMode.INFINITE))
		{
			_audioFinalStageAdvancement.Play();
		}
		else
		{
    	_audioStageAdvancement.Play();
		}

    await CreateTimerAsync(1.75f);

    if (_isDying || !IsInsideTree())
    {
			return;
    }

		PlayStageAdvancementCommanderAudio();
	}

	private async Task HandleDeathSequenceAsync()
	{
		SaveDataManager.Instance.SaveDataForSelectedDifficulty();

		SignalManager.Instance.EmitShowGameOverScreen();

		_audioExplosion.Play();

		await CreateTimerAsync(1.5f);

		SignalManager.Instance.EmitShowMissionFailurePanel();

		_audioMissionFailure.Play();

		await CreateTimerAsync(2.5f);

		SignalManager.Instance.EmitShowGameOverButtons();
	}

#endregion



#region Other
	
	private void IncurDamage()
	{
		_hurtSound.Play();
		_camera.ScreenShake(_shakeIntensity, _shakeTime);
	}

	private void StopMoveableObjectProcessing()
	{
		var moveables = Helper.GetAllObjectsInGroup(
			GetTree().Root,
			Constants.GroupNames.MoveableObjects
		);

		foreach (Node2D moveable in moveables.Cast<Node2D>())
		{
			if (GameManager.Instance.CurrentGameState == (int)GameManager.GameState.VICTORY && moveable is Gem)
			{
				continue;
			}

			moveable.ProcessMode = ProcessModeEnum.Disabled;
		}
	}

	private void InstantiateAdditionalGemSpawner()
	{
		if (GameManager.Instance.SelectedDifficultyMode == GameManager.GameDifficulty.CHILDSPLAY)
		{
			return;
		}

		var additionalSpawnerTimeMultiplier = 7.0f;
		var spawner = (GemSpawner)_gemSpawner.Instantiate();

		spawner.SpawnTime *= additionalSpawnerTimeMultiplier
			* GameManager.Instance.CurrentStage;

		_normalSpawnerContainer.CallDeferred("add_child", spawner);
	}



	private void ManageVictoryScreenInputActivation()
	{
		if (GameManager.Instance.CurrentGameState == (int)GameManager.GameState.VICTORY)
		{
			RemoveJoyStickControlsFromNavigation();
		}
		else
		{
			ReturnJoyStickControlsToNavigation();
		}
	}

	private void RemoveJoyStickControlsFromNavigation()
	{
		// ui_left
		RemoveSpecificJoypadAxis(Constants.UiInput.UiLeft, JoyAxis.LeftX, Constants.TargetAxisDirection.Left);
		RemoveSpecificJoypadAxis(Constants.UiInput.UiLeft, JoyAxis.RightX, Constants.TargetAxisDirection.Left);

		// ui_right
		RemoveSpecificJoypadAxis(Constants.UiInput.UiRight, JoyAxis.LeftX, Constants.TargetAxisDirection.Right);
		RemoveSpecificJoypadAxis(Constants.UiInput.UiRight, JoyAxis.RightX, Constants.TargetAxisDirection.Right);
	}

	private void ReturnJoyStickControlsToNavigation()
	{
		// ui_left
		AddSpecificJoypadAxis(Constants.UiInput.UiLeft, JoyAxis.LeftX, Constants.TargetAxisDirection.Left);
		AddSpecificJoypadAxis(Constants.UiInput.UiLeft, JoyAxis.RightX, Constants.TargetAxisDirection.Left);

		// ui_right
		AddSpecificJoypadAxis(Constants.UiInput.UiRight, JoyAxis.LeftX, Constants.TargetAxisDirection.Right);
		AddSpecificJoypadAxis(Constants.UiInput.UiRight, JoyAxis.RightX, Constants.TargetAxisDirection.Right);
	}

	// TODO: Move to helper class
	public void RemoveSpecificJoypadAxis(StringName actionName, JoyAxis targetAxis, float targetAxisValue)
	{
		if (!InputMap.HasAction(actionName))
			return;

		foreach (InputEvent inputEvent in InputMap.ActionGetEvents(actionName))
		{
			if (inputEvent is InputEventJoypadMotion joypadMotion &&
				joypadMotion.Axis == targetAxis &&
				Mathf.Sign(joypadMotion.AxisValue) == Mathf.Sign(targetAxisValue))
			{
				InputMap.ActionEraseEvent(actionName, inputEvent);
			}
		}
	}

	public void AddSpecificJoypadAxis(StringName actionName, JoyAxis targetAxis, float targetAxisValue)
	{
		if (!InputMap.HasAction(actionName))
			return;

		InputEventJoypadMotion joypadMotion = new()
		{
			Axis = targetAxis,
			AxisValue = Mathf.Sign(targetAxisValue)
		};

		InputMap.ActionAddEvent(actionName, joypadMotion);
	}

#endregion

}
