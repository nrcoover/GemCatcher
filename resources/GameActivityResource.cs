using Godot;

[GlobalClass]
public partial class GameActivityResource : Resource
{
	private bool _hasPlayedGame;
	private bool _hasWonChildsPlay;
	private bool _hasWonNormalPlay;
	private bool _hasWonStellarPlay;

	[Export]
	public bool HasPlayedGame
	{
		get
		{
			return _hasPlayedGame;
		}
		set
		{
			_hasPlayedGame = value;	
		}
	}

	[Export]
	public bool HasWonChildsPlay
	{
		get
		{
			return _hasWonChildsPlay;
		}
		set
		{
			_hasWonChildsPlay = value;	
		}
	}

	[Export]
	public bool HasWonNormalPlay
	{
		get
		{
			return _hasWonNormalPlay;
		}
		set
		{
			_hasWonNormalPlay = value;	
		}
	}
	[Export]
	public bool HasWonStellarPlay
	{
		get
		{
			return _hasWonStellarPlay;
		}
		set
		{
			_hasWonStellarPlay = value;	
		}
	}
}