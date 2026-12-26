using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZAI.ConsoleModule;

namespace ZAI.ConsoleModule
{
	public partial class InGameConsole : Control
	{
		public static InGameConsole Instance { get; private set; }
        private RichTextLabel _output;
		private LineEdit _input;

        public override void _Ready()
		{
			Instance = this;
			Visible = false;

			_output = GetNode<RichTextLabel>("Panel/RichTextLabel");
			_input = GetNode<LineEdit>("Panel/LineEdit");

            _output.BbcodeEnabled = true;
			_output.ScrollFollowing = true;
			_output.SelectionEnabled = true;

			ConsoleInstance.Instance.Log("Console frontend initialized successfully");
		}

		private void ShowLogText()
		{
            _output.Text = ConsoleInstance.Instance.getLogs();
		}

        private void Toggle()
		{
			Visible = !Visible;
			if (Visible)
			{
				ShowLogText();
			}
		}
        public override void _UnhandledInput(InputEvent @event)
        {
            if (Input.IsActionJustPressed("console_open"))
            {
                Toggle();
				_input.Text = "";
                GetViewport().SetInputAsHandled();
            }
			if (Input.IsActionJustPressed("console_enter"))
			{
                _input.ReleaseFocus();
                ConsoleInstance.Instance.Log($"[color=lightblue]> {_input.Text}[/color]");
                ShowLogText();
                switch (_input.Text.ToLower())
                {
                    case "help":
                        ConsoleInstance.Instance.Log("Available commands: help, clear");
                        break;
                    default:
                        ConsoleInstance.Instance.LogError($"Unknown command: {_input.Text}. Try 'help' for available commands.");
                        break;
                }
                ShowLogText();
                _input.Text = "";
            }
        }
    }
}
