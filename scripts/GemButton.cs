using Godot;

[GlobalClass]
public partial class GemButton : TextureButton
{
	[Export] public GpuParticles2D _particles;
	[Export] public float _flashSpeed = 0.35f; 
	[Export] public AudioStreamPlayer2D _sparkleSound;
    
	private Tween _flashTween;
	private Color _originalColor;

	public override void _Ready()
	{
		SubscribeToSignals();

		SetPivotPoint();
		_particles.Emitting = true;
		SetParticleEmission(false);

		_originalColor = SelfModulate;
	}

	protected virtual void SubscribeToSignals()
	{
		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
		FocusEntered += OnFocusEntered;
		FocusExited += OnFocusExited;
	}

	public void DisableButton()
	{
		KillFlashTween();

		Disabled = true;

		SelfModulate = new Color(
			Helper.GetColorFromHexCode(Constants.CustomColors.DisabledGray)
		);
	}

	public void EnableButton()
	{
		KillFlashTween();

		Disabled = false;
		SelfModulate = new Color(_originalColor);
	}

	private void OnMouseEntered()
	{
		OnFocusEntered();
	}

	private void OnMouseExited()
	{
		OnFocusExited();
	}

	private void OnFocusEntered()
	{
		SetParticleEmission(true);
		KillFlashTween();

		if (Disabled)
		{
			SelfModulate = new Color(
				Helper.GetColorFromHexCode(Constants.CustomColors.DisabledGray)
			);

			return;
		}
		
		SelfModulate = _originalColor;

		PlaySparkleSound();

		_flashTween = CreateTween();
		
		Color flashColor = _originalColor.Lightened(0.65f);
		
		_flashTween.TweenProperty(
			this,
			PropertyName.SelfModulate.ToString(),
			flashColor,
			_flashSpeed
		);

		_flashTween.TweenProperty(
			this,
			PropertyName.SelfModulate.ToString(),
			_originalColor,
			_flashSpeed
		);
							
		_flashTween.SetLoops(0); 
	}

  private void OnFocusExited()
	{
		SetParticleEmission(false);
		KillFlashTween();

		if (Disabled)
		{
			SelfModulate = new Color(
				Helper.GetColorFromHexCode(Constants.CustomColors.DisabledGray)
			);

			return;
		}
		
		_flashTween = CreateTween();

		_flashTween.TweenProperty(
			this,
			PropertyName.SelfModulate.ToString(),
			_originalColor,
			_flashSpeed
		);
	}
	
	private void SetPivotPoint()
	{
		PivotOffset = Size/2;
	}
	
	private void KillFlashTween()
	{
		if (_flashTween != null && _flashTween.IsValid())
		{
			_flashTween.Kill();
			_flashTween = null;
		}
	}

  private void SetParticleEmission(bool isVisible)
  {
    _particles.Visible = isVisible;
  }

	private void PlaySparkleSound()
	{
		_sparkleSound.Play();
	}

	public void RefreshMouseHoverState()
	{
		bool isMouseOverButton =
			GetGlobalRect().HasPoint(GetGlobalMousePosition());

		if (isMouseOverButton)
		{
			OnMouseEntered();
		}
		else
		{
			OnMouseExited();
		}
	}
}