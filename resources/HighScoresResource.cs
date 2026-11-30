using Godot;

[GlobalClass]
public partial class HighScoresResource : Resource
{
	private int _highScoreChildsPlay;
	private int _highScoreChildsPlayRestore;

	private int _highScoreNormal;
	private int _highScoreNormalRestore;

	private int _highScoreStellar;
	private int _highScoreStellarRestore;

	[Export]
	public int HighScoreChildsPlay
	{
		get
		{
			return _highScoreChildsPlay;
		}
		set
		{
			_highScoreChildsPlay = Mathf.Max(0, value);

			if (_highScoreChildsPlay > _highScoreChildsPlayRestore)
			{
				_highScoreChildsPlayRestore = _highScoreChildsPlay;
			}
		}
	}

	[Export]
	public int HighScoreNormal
	{
		get
		{
			return _highScoreNormal;
		}
		set
		{
			_highScoreNormal = Mathf.Max(0, value);

			if (_highScoreNormal > _highScoreNormalRestore)
			{
				_highScoreNormalRestore = _highScoreNormal;
			}
		}
	}

	[Export]
	public int HighScoreStellar
	{
		get
		{
			return _highScoreStellar;
		}
		set
		{
			_highScoreStellar = Mathf.Max(0, value);

			if (_highScoreStellar > _highScoreStellarRestore)
			{
				_highScoreStellarRestore = _highScoreStellar;
			}
		}
	}

	[Export]
	public int HighScoreChildsPlayRestore
	{
		get
		{
			return _highScoreChildsPlayRestore;
		}
		set
		{
			_highScoreChildsPlayRestore = Mathf.Max(0, value);
		}
	}

	[Export]
	public int HighScoreNormalRestore
	{
		get
		{
			return _highScoreNormalRestore;
		}
		set
		{
			_highScoreNormalRestore = Mathf.Max(0, value);
		}
	}

	[Export]
	public int HighScoreStellarRestore
	{
		get
		{
			return _highScoreStellarRestore;
		}
		set
		{
			_highScoreStellarRestore = Mathf.Max(0, value);
		}
	}
}
