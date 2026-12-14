using Godot;

public partial class GemVictoryMedals : Control
{
	[Export] GemVictoryMedal _childsPlayMedal;
	[Export] GemVictoryMedal _normalPlayMedal;
	[Export] GemVictoryMedal _stellarPlayMedal;

	public override void _Ready()
	{
		SetMedalVisibility();
	}

	private void SetMedalVisibility()
	{
		_childsPlayMedal.Visible = SaveDataManager.Instance.HasWonChildsPlay;
		_normalPlayMedal.Visible = SaveDataManager.Instance.HasWonNormalPlay;
		_stellarPlayMedal.Visible = SaveDataManager.Instance.HasWonStellarPlay;
	}
}
