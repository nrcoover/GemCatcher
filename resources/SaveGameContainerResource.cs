using Godot;

[GlobalClass]
public partial class SaveGameContainerResource : Resource
{
	[Export] public HasPlayedGameResource HasPlayedGame { get; set; }
	[Export] public InfiniteModeResource InfiniteMode { get; set; }
	[Export] public HighScoresResource HighScore { get; set; }
}
