public static partial class Constants
{
  public static class UiInput
  {
    public static readonly string UiLeft = "ui_left";
    public static readonly string UiRight = "ui_right";
    public static readonly string UiUp = "ui_up";
    public static readonly string UiDown = "ui_down";
  }

  public static class TargetAxisDirection
  {
    public static readonly float Left = -1.0f;
    public static readonly float Right = 1.0f;
  }

  public static class Animations
  {
    public static class BoostFuel
    {
      public static readonly string Reset = "RESET";
      public static readonly string FuelWarningLevel1 = "yellow_warning_level_1";
      public static readonly string FuelWarningLevel2 = "yellow_warning_level_2";
      public static readonly string FuelWarningLevel3 = "yellow_warning_level_3";
      public static readonly string YellowRefueling = "yellow_refueling";
      public static readonly string EndLowFuelWarning = "end-low-fuel-warning";
      public static readonly string FlashingWarning = "flashing_warning";
    }

    public static class Paddle
    {
      public static readonly string Reset = "RESET";
      public static readonly string FlashYellow = "flash-yellow";
      public static readonly string FlashRedFast = "flash-red-fast";
    }
    
    public static class GameUi
    {
      public static readonly string Reset = "RESET";
      public static readonly string Fadeout = "fade-out";
    }

    public static class GameSuccessScreen
    {
      public static readonly string Reset = "RESET";
      public static readonly string FadeIn = "fade-in";
      public static readonly string ShowButtons = "show-buttons";
      public static readonly string ShowSuccessPanel = "show-success-panel";
    }

    public static class SpinningBackdrop
    {
      public static readonly string Reset = "RESET";
      public static readonly string FadeIn = "fade-in";
    }
  }

  public static class CustomColors
  {
    // Basic Colors
    public static readonly string White = "FFFFFF";
    public static readonly string AplhaInvisible = "FFFFFF00";
    public static readonly string DisabledGray = "949494";

    // Pastelle Colors
    public static readonly string RedPastelle = "FF8888";
    public static readonly string OrangePastelle = "FFCC88";
    public static readonly string YellowPastelle = "FFFF88";
    public static readonly string GreenPastelle = "88FF88";
    public static readonly string BlueLightPastelle = "88FFFF";
    public static readonly string BluePastelle = "88CCFF";
    public static readonly string BlueDarkPastelle = "8888FF";
    public static readonly string PurplePastelle = "CC88FF";
    public static readonly string PinkPastelle = "FF88FF";
    public static readonly string TealPastelle = "88FFCC";
    public static readonly string MintPastelle = "AAFFCC";
    public static readonly string PeachPastelle = "FFAA99";
    public static readonly string LavenderPastelle = "DDAAFF";
    public static readonly string CoralPastelle = "FF99BB";

    // Metallic Pastelle Colors
    public static readonly string BronzePastelle = "CC9966";
    public static readonly string SilverPastelle = "CCCCCC";
    public static readonly string GoldPastelle = "FFD700";

    // Bright Colors
    public static readonly string RedBright = "FF0000";
    public static readonly string OrangeBright = "FF8000";
    public static readonly string YellowBright = "FFFF00";
    public static readonly string GreenBright = "00FF00";
    public static readonly string BlueLightBright = "00FFFF";
    public static readonly string BlueBright = "0080FF";
    public static readonly string BlueDarkBright = "0000FF";
    public static readonly string PurpleBright = "8000FF";
    public static readonly string PinkBright = "FF00FF";

    // Muted Colors
    public static readonly string RedMuted = "AA5555";
    public static readonly string OrangeMuted = "AA7755";
    public static readonly string YellowMuted = "AAAA55";
    public static readonly string GreenMuted = "55AA55";
    public static readonly string BlueLightMuted = "55AAAA";
    public static readonly string BlueMuted = "5577AA";
    public static readonly string BlueDarkMuted = "5555AA";
    public static readonly string PurpleMuted = "7755AA";
    public static readonly string PinkMuted = "AA55AA";
  }

  public static class GroupNames
  {
    public static readonly string MoveableObjects = "Moveable Objects";
    public static readonly string AudioStreams = "Audio Streams";
    public static readonly string PaddleAudio = "Paddle Audio";
  }

  public static class GameState
  {
    public static readonly string Playing = "Playing";
    public static readonly string Dead = "Dead";
    public static readonly string Victory = "Victory";
  }

  public static class GameMode
  {
    public static readonly string Normal = "Normal";
    public static readonly string Infinite = "Infinite";
  }

  public static class Controls
  {
    public static readonly string Boost = "boost";
    public static readonly string ControllerBoostLeft = "controller-boost-left";
    public static readonly string ControllerBoostRight = "controller-boost-right";
  }

  public static class DifficultyDescription
  {
    public static readonly string Default = "Please hover over a button\nto learn about it's mode.";
    public static readonly string ChildsPlay = "Survive 8 stages of falling gems from a single gem spawner. Gem speed and frequency increase over time.";
    public static readonly string Normal = "Survive 10 stages of falling gems from ever-increasing gem spawners. Gem speed and frequency increase over time.";
    public static readonly string Stellar = "Survive 12 stages of falling gems from ever-increasing gem spawners. Gem speed and frequency increase more quickly over time.";
    public static readonly string ChildsPlayInfinite = "Survive infinite stages of falling gems from a single gem spawner. Gem speed and frequency increase over time.";
    public static readonly string NormalInfinite = "Survive infinite stages of falling gems from ever-increasing gem spawners. Gem speed and frequency increase over time.";
    public static readonly string StellarInfinite = "Survive infinite stages of falling gems from ever-increasing gem spawners. Gem speed and frequency increase more quickly over time.";
  }
}
