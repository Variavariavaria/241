using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;

namespace ZAI.ConsoleModule
{
	internal partial class ConsoleInstance : Control
	{
		private string _logText = "";
		public static ConsoleInstance Instance { get; private set; }
		public override void _Ready()
		{
			Instance = this;
			Visible = false;

			Log("Console backend initialized successfully");
		}
		public void Log(string message)
		{
			_logText += message + "\n";
		}
		public void LogError(string message)
		{
			_logText += $"[color=salmon]{message}[/color]\n";
		}
		public string getLogs()
		{
			return _logText;
		}
	}
}
