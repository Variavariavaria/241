using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Godot;

namespace tryingsomething.CameraModule
{
	internal partial class DebugCam : Node3D
	{
		private bool _isActive = false;
        [Export] public float Speed { get; set; } = 10f;
		private float movingSPD = 1f;
		[Export] public float MouseSensitivity { get; set; } = 0.002f;
		[Export] public float MinPitchDegrees { get; set; } = -89f;
		[Export] public float MaxPitchDegrees { get; set; } = 89f;

		private Camera3D _camera;
		private float _yaw;
		private float _pitch;
		private bool _mouseCaptured;

		public override void _Ready()
		{
			// 1. Гарантируем наличие камеры-ребёнка
			_camera = GetNodeOrNull<Camera3D>("Camera3D");
			if (_camera == null)
			{
				_camera = new Camera3D { Name = "Camera3D" };
				AddChild(_camera);
			}
			_camera.MakeCurrent();

			// 2. Начальные углы берём из текущего поворота
			_yaw = Rotation.Y;
			_pitch = _camera.Rotation.X;

			// 3. Захватываем мышь
			CaptureMouse(true);
		}

		public override void _UnhandledInput(InputEvent @event)
		{
			// Вращение мышью
			if (@event is InputEventMouseMotion motion && _mouseCaptured)
			{
				_yaw -= motion.Relative.X * MouseSensitivity;
				_pitch -= motion.Relative.Y * MouseSensitivity;

				_pitch = Mathf.Clamp(
					_pitch,
					Mathf.DegToRad(MinPitchDegrees),
					Mathf.DegToRad(MaxPitchDegrees));

				// Yaw — на риге, pitch — на самой камере
				Rotation = new Vector3(0f, _yaw, 0f);
				_camera.Rotation = new Vector3(_pitch, 0f, 0f);
			}
			// Esc — освободить/захватить мышь
			else if (@event is InputEventKey key && key.Pressed && !key.Echo)
			{
				if (key.Keycode == Key.Escape)
					CaptureMouse(!_mouseCaptured);
			}
		}

		public override void _Process(double delta)
		{
			// Ввод в локальных осях рига (X — вправо, Z — назад)
			var input = Vector3.Zero;
			if (_isActive && Input.IsActionPressed("debug_camera_forward")) input.Z -= 1f;
			if (_isActive && Input.IsActionPressed("debug_camera_backward")) input.Z += 1f;
			if (_isActive && Input.IsActionPressed("debug_camera_left")) input.X -= 1f;
			if (_isActive && Input.IsActionPressed("debug_camera_right")) input.X += 1f;

			// Вертикаль — по мировому Vector3.Up
			var vertical = 0f;
			if (_isActive && Input.IsActionPressed("debug_camera_up")) vertical += 1f;
			if (_isActive && Input.IsActionPressed("debug_camera_down")) vertical -= 1f;

			// Нормализуем горизонтальный вектор, чтобы диагональ не была быстрее
			if (input.LengthSquared() > 0f)
				input = input.Normalized();

			if (_isActive && Input.IsActionJustPressed("debug_camera_speedup")) movingSPD += 0.1f;
			if (_isActive && Input.IsActionJustPressed("debug_camera_speeddown") && movingSPD > 1f) movingSPD -= 0.1f;

			// Yaw применяем к горизонтальной составляющей, вертикаль — мировая
			var worldDir = (Transform.Basis * input) + Vector3.Up * vertical;

			GlobalPosition += Speed * worldDir * movingSPD * (float)delta;
		}

		private void CaptureMouse(bool capture)
		{
			_mouseCaptured = capture;
			Input.MouseMode = capture
				? Input.MouseModeEnum.Captured
				: Input.MouseModeEnum.Visible;
			_isActive = capture;
        }
	}

}
