using Godot;

public partial class SaveDataManager : Node
{
	private const string SAVE_DATA_FILE_PATH = "user://gemCadetSaveFile.res";
	private const int DEFAULT_SCORE = 0;

	public static SaveDataManager Instance { get; private set; }

	private int _highScoreChildsPlay = DEFAULT_SCORE;
	private int _highScoreChildsPlayRestore = DEFAULT_SCORE;

	private int _highScoreNormal = DEFAULT_SCORE;
	private int _highScoreNormalRestore = DEFAULT_SCORE;

	private int _highScoreStellar = DEFAULT_SCORE;
	private int _highScoreStellarRestore = DEFAULT_SCORE;

	private bool _isInfiniteModeUnlocked = false;
	private bool _hasPlayedGame = false;
	private bool _hasWonChildsPlay = false;
	private bool _hasWonNormalPlay = false;
	private bool _hasWonStellarPlay = false;

	public int HighScoreChildsPlay
	{
		get
		{
			return _highScoreChildsPlay;
		}
		set
		{
			value = Mathf.Max(0, value);

			if (value > _highScoreChildsPlay)
			{
				_highScoreChildsPlay = value;

				if (value > _highScoreChildsPlayRestore)
				{
					_highScoreChildsPlayRestore = value;
				}

				SaveDataToFile();
			}
		}
	}

	public int HighScoreNormal
	{
		get
		{
			return _highScoreNormal;
		}
		set
		{
			value = Mathf.Max(0, value);

			if (value > _highScoreNormal)
			{
				_highScoreNormal = value;

				if (value > _highScoreNormalRestore)
				{
					_highScoreNormalRestore = value;
				}

				SaveDataToFile();
			}
		}
	}

	public int HighScoreStellar
	{
		get
		{
			return _highScoreStellar;
		}
		set
		{
			value = Mathf.Max(0, value);

			if (value > _highScoreStellar)
			{
				_highScoreStellar = value;

				if (value > _highScoreStellarRestore)
				{
					_highScoreStellarRestore = value;
				}

				SaveDataToFile();
			}
		}
	}

	public int HighScoreChildsPlayRestore
	{
		get
		{
			return _highScoreChildsPlayRestore;
		}
		set
		{
			value = Mathf.Max(0, value);

			if (value > _highScoreChildsPlayRestore)
			{
				_highScoreChildsPlayRestore = value;
				SaveDataToFile();
			}
		}
	}

	public int HighScoreNormalRestore
	{
		get
		{
			return _highScoreNormalRestore;
		}
		set
		{
			value = Mathf.Max(0, value);

			if (value > _highScoreNormalRestore)
			{
				_highScoreNormalRestore = value;
				SaveDataToFile();
			}
		}
	}

	public int HighScoreStellarRestore
	{
		get
		{
			return _highScoreStellarRestore;
		}
		set
		{
			value = Mathf.Max(0, value);

			if (value > _highScoreStellarRestore)
			{
				_highScoreStellarRestore = value;
				SaveDataToFile();
			}
		}
	}

	public bool IsInfiniteModeUnlocked
	{
		get
		{
			return _isInfiniteModeUnlocked;
		}
		set
		{
			{
				_isInfiniteModeUnlocked = value;
				SaveDataToFile();
			}
		}
	}

	public bool HasPlayedGame
	{
		get
		{
			return _hasPlayedGame;
		}
		set
		{
			{
				_hasPlayedGame = value;
				SaveDataToFile();
			}
		}
	}

	public bool HasWonChildsPlay
	{
		get
		{
			return _hasWonChildsPlay;
		}
		set
		{
			{
				_hasWonChildsPlay = value;
				SaveDataToFile();
			}
		}
	}

	public bool HasWonNormalPlay
	{
		get
		{
			return _hasWonNormalPlay;
		}
		set
		{
			{
				_hasWonNormalPlay = value;
				SaveDataToFile();
			}
		}
	}

	public bool HasWonStellarPlay
	{
		get
		{
			return _hasWonStellarPlay;
		}
		set
		{
			{
				_hasWonStellarPlay = value;
				SaveDataToFile();
			}
		}
	}

	public override void _Ready()
	{
		Instance = this;
		LoadDataFromFile();
	}

	public void SaveDataForSelectedDifficulty()
	{
		var selectedDifficulty = GameManager.Instance.SelectedDifficultyMode;

		switch (selectedDifficulty)
		{
			case GameManager.GameDifficulty.CHILDSPLAY:
				HighScoreChildsPlay = GameManager.Instance.CurrentScore;
				break;

			case GameManager.GameDifficulty.NORMAL:
				HighScoreNormal = GameManager.Instance.CurrentScore;
				break;

			case GameManager.GameDifficulty.STELLAR:
				HighScoreStellar = GameManager.Instance.CurrentScore;
				break;
		}
	}

	public void ResetSaveData()
	{
		ResetChildsPlayHighScore(false);
		ResetNormalHighScore(false);
		ResetStellarHighScore(false);

		_isInfiniteModeUnlocked = false;

		SaveDataToFile();
		SignalManager.Instance.EmitSaveDataResetSignal();
	}

	public void ResetChildsPlayHighScore(bool triggerSave = true)
	{
		_highScoreChildsPlay = DEFAULT_SCORE;

		if (triggerSave)
		{
			SaveDataToFile();
			SignalManager.Instance.EmitSaveDataResetSignal();
		}
	}

	public void ResetNormalHighScore(bool triggerSave = true)
	{
		_highScoreNormal = DEFAULT_SCORE;

		if (triggerSave)
		{
			SaveDataToFile();
			SignalManager.Instance.EmitSaveDataResetSignal();
		}
	}

	public void ResetStellarHighScore(bool triggerSave = true)
	{
		_highScoreStellar = DEFAULT_SCORE;

		if (triggerSave)
		{
			SaveDataToFile();
			SignalManager.Instance.EmitSaveDataResetSignal();
		}
	}

	public void RestoreHighScores()
	{
		RestoreChildsPlayHighScore(false);
		RestoreNormalHighScore(false);
		RestoreStellarHighScore(false);

		SaveDataToFile();
		SignalManager.Instance.EmitSaveDataResetSignal();
	}

	public void RestoreChildsPlayHighScore(bool triggerSave = true)
	{
		_highScoreChildsPlay = _highScoreChildsPlayRestore;

		if (triggerSave)
		{
			SaveDataToFile();
			SignalManager.Instance.EmitSaveDataResetSignal();
		}
	}

	public void RestoreNormalHighScore(bool triggerSave = true)
	{
		_highScoreNormal = _highScoreNormalRestore;
		
		if (triggerSave)
		{
			SaveDataToFile();
			SignalManager.Instance.EmitSaveDataResetSignal();
		}
	}

	public void RestoreStellarHighScore(bool triggerSave = true)
	{
		_highScoreStellar = _highScoreStellarRestore;

		if (triggerSave)
		{
			SaveDataToFile();
			SignalManager.Instance.EmitSaveDataResetSignal();
		}
	}

	public void MarkGameAsPlayed()
	{
		HasPlayedGame = true;
	}

	public void MarkChildsPlayWon()
	{
		HasWonChildsPlay = true;
	}

	public void MarkNormalPlayWon()
	{
		HasWonNormalPlay = true;
	}

	public void MarkStellarPlayWon()
	{
		HasWonStellarPlay = true;
	}

	private void SaveDataToFile()
	{
		var hasPlayedGameResource = new GameActivityResource
		{
			HasPlayedGame = _hasPlayedGame,
			HasWonChildsPlay = _hasWonChildsPlay,
			HasWonNormalPlay = _hasWonNormalPlay,
			HasWonStellarPlay = _hasWonStellarPlay
		};

		var highScoresResource = new HighScoresResource
		{
			HighScoreChildsPlay = _highScoreChildsPlay,
			HighScoreChildsPlayRestore = _highScoreChildsPlayRestore,
			HighScoreNormal = _highScoreNormal,
			HighScoreNormalRestore = _highScoreNormalRestore,
			HighScoreStellar = _highScoreStellar,
			HighScoreStellarRestore = _highScoreStellarRestore
		};

		var isInfiniteModeUnlockedResource = new InfiniteModeResource
		{
			IsInfiniteModeUnlocked = _isInfiniteModeUnlocked
		};

		var containerResource = new SaveGameContainerResource
		{
			GameActivity = hasPlayedGameResource,
			InfiniteMode = isInfiniteModeUnlockedResource,
			HighScore = highScoresResource
		};

		ResourceSaver.Save(containerResource, SAVE_DATA_FILE_PATH);
	}

	private void LoadDataFromFile()
	{
		if (!ResourceLoader.Exists(SAVE_DATA_FILE_PATH))
		{
			return;
		}

		var saveData = ResourceLoader.Load<SaveGameContainerResource>(SAVE_DATA_FILE_PATH);

		if (saveData == null)
		{
			return;
		}

		var gameActivityResource = saveData.GameActivity;
		var highScoreResource = saveData.HighScore;
		var isInfiniteModeUnlockedResource = saveData.InfiniteMode;

		if (gameActivityResource != null)
		{
			_hasPlayedGame = gameActivityResource.HasPlayedGame;
			_hasWonChildsPlay = gameActivityResource.HasWonChildsPlay;
			_hasWonNormalPlay = gameActivityResource.HasWonNormalPlay;
			_hasWonStellarPlay = gameActivityResource.HasWonStellarPlay;
		}

		if (highScoreResource != null)
		{
			_highScoreChildsPlay = highScoreResource.HighScoreChildsPlay;
			_highScoreChildsPlayRestore = highScoreResource.HighScoreChildsPlayRestore;
			_highScoreNormal = highScoreResource.HighScoreNormal;
			_highScoreNormalRestore = highScoreResource.HighScoreNormalRestore;
			_highScoreStellar = highScoreResource.HighScoreStellar;
			_highScoreStellarRestore = highScoreResource.HighScoreStellarRestore;
		}

		if (isInfiniteModeUnlockedResource != null)
		{
			_isInfiniteModeUnlocked = isInfiniteModeUnlockedResource.IsInfiniteModeUnlocked;
		}
	}
}
