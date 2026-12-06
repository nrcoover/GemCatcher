using Godot;

public partial class GemVictoryMedal: Area2D
{
	[Export] Area2D _medalSrpite;
	[Export] float _rotationSpeed = .25f;
	[Export] string _colorHex = "FFFFFF";

	private float _audioOriginalVolume;
	private bool _isOffBottomScreen;

	public override void _Ready()
	{
		SetSpriteColor(_colorHex);
	}

	public override void _Process(double delta)
	{
		HandleRotation((float)delta);
	}

	private void SetSpriteColor(string colorHex)
	{
		_medalSrpite.Modulate = new Color(Helper.GetColorFromHexCode(colorHex));
	}

	private void HandleRotation(float delta)
	{
		Rotation += _rotationSpeed * delta;
	}
}
