using System.Threading.Tasks;
using GemCatcher.utils;
using Godot;

// TODO: Fix spacing issue on Play Modal and Infinite Play Modal;
// TODO: Gray out infinite modes based on the highest difficulty mode completed;
// TODO: Slightly decrease maximum paddle speed;
// TODO: Reassess gem speed;
// TODO: Fix Mouse Flutter on Dynamic gameplay description
// TODO: Cast black hole as grouped name for object that needs to be stopped.
// TODO: Within modals, allow close button to cycle through to top button with "next"

public partial class GameManager : Node
{
	public static GameManager Instance {get; private set;}
	
	public const int MAX_HEALTH = 5;
	const int MIN_HEALTH = 0;

	const int DEFAULT_SCORE = 0;

	const float DEFAULT_DIFFICULTY_LEVEL = 1f;
	const float DIFFICULTY_MULTIPLIER_CHILDSPLAY = 1f;
	const float DIFFICULTY_MULTIPLIER_NORMAL = 1.005f;
	const float DIFFICULTY_MULTIPLIER_STELLAR = 1.01f;
	const float MAXIMUM_DIFFICULTY = 2.75f; // Clamp at 2.5 or 2.75 difficulty

	const int DEFAULT_GAME_MODE = (int)GameMode.NORMAL;
	const int DEFAULT_GAME_STATE = (int)GameState.PLAYING;
	
	const int STARTING_STAGE = 1;
	const int DEFAULT_VICTORY_STAGE = 10;
	const int CHILDSPLAY_VICTORY_STAGE = 8;
	const int NORMAL_VICTORY_STAGE = DEFAULT_VICTORY_STAGE;
	const int STELLAR_VICTORY_STAGE = 12;
	public const int STAGE_ADVANCEMENT_INCREMENTOR = 25;


	public enum GameState
	{
		PLAYING = 0,
		DEAD = 1,
		VICTORY = 2
	}

	public enum GameMode
	{
		NORMAL = 0,
		INFINITE = 1
	}

	public enum GameDifficulty
	{
		CHILDSPLAY = 0,
		NORMAL = 1,
		STELLAR = 2,
	}

	public GameDifficulty SelectedDifficultyMode
	{
		get
		{
			return _selectedDifficultyMode;
		}
		private set
		{
			_selectedDifficultyMode = value;
		}
	}

	public int CurrentVictoryStage
	{
		get
		{
			return _currentVictoryStage;
		}
		private set
		{
			_currentVictoryStage = value;
		}
	}

	public float DifficultyLevel
	{
		get
		{
			return _difficultyLevel;
		}
		private set
		{
			_difficultyLevel = value;
		}
	}

	public int CurrentScore
	{
		get
		{
			return _currentScore;
		}
		private set
		{
			_currentScore = value;
		}
	}

	public int CurrentStage
	{
		get
		{
			return _currentStage;
		}
		private set
		{
			_currentStage = value;
		}
	}

	public int CurrentGameMode
	{
		get
		{
			return _currentGameMode;
		}
		private set
		{
			_currentGameMode = value;
		}
	}

	public int CurrentGameState
	{
		get
		{
			return _currentGameState;
		}
		private set
		{
			_currentGameState = value;
		}
	}

	public int MaxHealth {
		get
		{
			return _maxHealth;
		}
		private set
		{
			_maxHealth = MAX_HEALTH;	
		}
	}

	private GameDifficulty _selectedDifficultyMode = GameDifficulty.NORMAL;
	private float _difficultyLevel = DEFAULT_DIFFICULTY_LEVEL;
	private int _highScore = DEFAULT_SCORE;
	private int _maxHealth = MAX_HEALTH;
	private int _missedGemsCount = 0;
	private int _health = MAX_HEALTH;
	private int _currentScore = DEFAULT_SCORE;
	private int _currentStage = STARTING_STAGE;
	private int _currentGameMode = DEFAULT_GAME_MODE;
	private int _currentGameState = DEFAULT_GAME_STATE;
	private float _difficultyModeMultiplier = DIFFICULTY_MULTIPLIER_NORMAL;
	private int _currentVictoryStage = DEFAULT_VICTORY_STAGE;

	public override void _Ready()
	{
		Instance ??= this;
    SubscribeToSignals();

		SetDifficultyValues();
	}

	public override void _Process(double _delta)
	{
		CheckForGameOver();
	}

  public override void _ExitTree()
	{
		UnsubscribeFromSignals();
	}
	
#region Signals

	private void SubscribeToSignals()
	{
		SignalManager.Instance.GameOver += OnGameOver;
		SignalManager.Instance.HealthRecovered += OnHealthRecovered;
		SignalManager.Instance.ScoreIncremented += OnScoreIncremented;
		SignalManager.Instance.ResetGame += OnResetGame;
		SignalManager.Instance.GameVictory += OnGameVictory;
		SignalManager.Instance.AdvanceStage += OnAdvanceStage;
		SignalManager.Instance.SetGameDifficulty += OnSetGameDifficulty;
	}

  private void UnsubscribeFromSignals()
	{
		SignalManager.Instance.GameOver -= OnGameOver;
		SignalManager.Instance.HealthRecovered -= OnHealthRecovered;
		SignalManager.Instance.ScoreIncremented -= OnScoreIncremented;
		SignalManager.Instance.ResetGame -= OnResetGame;
		SignalManager.Instance.GameVictory -= OnGameVictory;
		SignalManager.Instance.AdvanceStage -= OnAdvanceStage;
		SignalManager.Instance.SetGameDifficulty -= OnSetGameDifficulty;
	}

  public void OnGameOver()
	{
		SignalManager.Instance.EmitInitiateDeathSequence();
	}
	
  private void OnHealthRecovered()
  {
    IncrementHealth();
  }
	
  private void OnScoreIncremented(int score, Color color)
  {
    HandleDifficultyLevel(score);
		HandleStageAdvancement(score);
		CheckForGameVictory();
		SignalManager.Instance.EmitScoreUpdated(color);
  }

	private void OnResetGame()
	{
		ResetGame();
	}

	private void OnGameVictory()
	{
		UnlockInfiniteMode();
	}

	private void OnAdvanceStage()
	{
		if (CurrentGameState != (int)GameState.VICTORY)
		{
			RestoreHealthToFullAsync();
		}
	}

	private void OnSetGameDifficulty(int gameDifficultyInt)
	{
		SelectedDifficultyMode = (GameDifficulty)gameDifficultyInt;
	}

#endregion



#region Manage Game

	public void SetGameModeNormal()
	{
		CurrentGameMode = (int)GameMode.NORMAL;
	}

	public void SetGameModeInfinite()
	{
		CurrentGameMode = (int)GameMode.INFINITE;
	}

	public void SetGameDifficultyMode(GameDifficulty difficulty)
	{
		SelectedDifficultyMode = difficulty;
	}

	public void SetCurrentVictoryStage(int stageNumber)
	{
		CurrentVictoryStage = stageNumber;
	}

	public void SetGameStatePlaying()
	{
		CurrentGameState = (int)GameState.PLAYING;
	}

	public void SetGameStateDead()
	{
		CurrentGameState = (int)GameState.DEAD;
		SignalManager.Instance.EmitGameOver();
	}

	public void SetGameStateVictory()
	{
		CurrentGameState = (int)GameState.VICTORY;
		SignalManager.Instance.EmitGameVictory();
	}

	public void ResetGame()
	{
		SetMissedGemCount(0);
		SetHealth(MAX_HEALTH);
		ResetStageCount();
		ResetScore();
		DifficultyLevel = DEFAULT_DIFFICULTY_LEVEL;
		SetGameStatePlaying();
	}

	private void SetDifficultyValues()
	{
		if (SelectedDifficultyMode == GameDifficulty.CHILDSPLAY)
		{
			DifficultyLevel = DIFFICULTY_MULTIPLIER_CHILDSPLAY;
			SetCurrentVictoryStage(CHILDSPLAY_VICTORY_STAGE);
		}
		else if (SelectedDifficultyMode == GameDifficulty.NORMAL)
		{
			DifficultyLevel = DIFFICULTY_MULTIPLIER_NORMAL;
			SetCurrentVictoryStage(NORMAL_VICTORY_STAGE);
		}
		else if (SelectedDifficultyMode == GameDifficulty.STELLAR)
		{
			DifficultyLevel = DIFFICULTY_MULTIPLIER_STELLAR;
			SetCurrentVictoryStage(STELLAR_VICTORY_STAGE);
		}
		else
		{
			DifficultyLevel = DIFFICULTY_MULTIPLIER_NORMAL;
			SetCurrentVictoryStage(NORMAL_VICTORY_STAGE);
		}
	}

	private void CheckForGameOver()
  {
		if (CurrentGameState == (int)GameState.DEAD)
		{
			return;
		}

    if (GetHealth() <= 0)
		{
			SetGameStateDead();
		}
  }

	private void CheckForGameVictory()
	{
		if ((CurrentGameMode == (int)GameMode.NORMAL) && (CurrentStage > CurrentVictoryStage))
		{
			SetGameStateVictory();
		}
	}

	private void UnlockInfiniteMode()
	{
		SaveDataManager.Instance.IsInfiniteModeUnlocked = true;
	}

#endregion



#region Manage Health

	public int GetHealth()
	{
		return _health;
	}

	private void SetHealth(int value)
	{
		if (value > MAX_HEALTH)
		{
			_health = MAX_HEALTH;
		} 
		else if (value < MIN_HEALTH) 
		{
			_health = MIN_HEALTH;
		} 
		else
		{
			_health = value;
		}
	}

	public void DecrementHealth()
	{
		SetHealth(GetHealth() - 1);
	}

	public void IncrementHealth()
	{
		SetHealth(GetHealth() + 1);
	}

	private async void RestoreHealthToFullAsync()
	{
		if (_health == MAX_HEALTH)
		{
			return;
		}

		var waitTime = 0.5f;
		await CreateTimerAsync(waitTime);

		while (_health < MAX_HEALTH)
		{
			waitTime = 0.1f;
			await CreateTimerAsync(waitTime);
			
			SignalManager.Instance.EmitHealthRecovered();
		}
	}

#endregion



#region Manage Gems

	public int GetMissedGemCount()
	{
		return _missedGemsCount; 
	}

	public void IncrementMissedGems()
	{
		SetMissedGemCount(GetMissedGemCount() + 1);
    DecrementHealth();
	}

	private void SetMissedGemCount(int value)
	{
		_missedGemsCount = Mathf.Abs(value);
	}

#endregion



#region Manage Difficulty Level

	private void HandleDifficultyLevel(int currentScore)
	{
		var difficultyIncrementer = 10;
		var isScoreDivisibleByTen = currentScore % difficultyIncrementer == 0;

		if (!isScoreDivisibleByTen)
		{
			return;
		}

		IncreaseDifficulty(currentScore);
	}

	private void IncreaseDifficulty(int currentScore)
	{
		if (CustomDebug.IsDebugging)
		{
			GD.Print("---------------NEW LOG--------------");
			GD.Print("INCREASE DIFFICUTLY COMMENSING!!!");
			GD.Print($"Current Level: {DifficultyLevel}");
			GD.Print($"Current Score: {currentScore}");
		}
		
		DifficultyLevel = (float)Mathf.Clamp(
			DifficultyLevel * _difficultyModeMultiplier
			, DEFAULT_DIFFICULTY_LEVEL
			, MAXIMUM_DIFFICULTY
		);

		if (CustomDebug.IsDebugging)
		{
			GD.Print($"Updated Level: {DifficultyLevel}");
			GD.Print($"DIFFICULTY LEVEL CHANGE COMPLETE!!!");
			GD.Print("------------------------------------");
		}

		SignalManager.Instance.EmitDifficultyIncreased();
	}

	private void HandleStageAdvancement(int score)
	{
		if (score % STAGE_ADVANCEMENT_INCREMENTOR == 0)
		{
			IncrementStage();

			if (!(CurrentGameMode == (int)GameMode.INFINITE) && CurrentStage > CurrentVictoryStage)
			{
				SetGameStateVictory();

				return;	
			}

			SignalManager.Instance.EmitAdvanceStage();
		}
	}

	private void IncrementStage()
	{
		CurrentStage ++;
	}

	private void ResetStageCount()
	{
		CurrentStage = 1;
	}

#endregion



	public void IncrementScore(int points, Color color)
	{
		CurrentScore += points;
		SignalManager.Instance.EmitScoreIncremented(CurrentScore, color);
	}

	public void ResetScore()
	{
		CurrentScore = DEFAULT_SCORE;
	}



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

#endregion

}
