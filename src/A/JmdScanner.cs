using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace A;

internal static class JmdScanner
{
	[CompilerGenerated]
	private sealed class NestedType_25_A
	{
		public object Field_95_A;

		public string Field_96_A;

		public StringBuilder Field_97_A;

		public TaskCompletionSource<bool> Field_98_A;

		public DataReceivedEventHandler Field_99_A;

		public TaskCompletionSource<bool> Field_100_a;

		internal void Method_117_A(object P_0, DataReceivedEventArgs P_1)
		{
			if (P_1.Data == null)
			{
				return;
			}
			lock (Field_95_A)
			{
				string text = Method_114_A(P_1.Data);
				if (text == "Code80" || (text == "Code50" && Field_96_A != "Code80"))
				{
					Field_96_A = text;
				}
				Field_97_A.AppendLine(P_1.Data);
				if (Field_97_A.Length > 16384)
				{
					Field_97_A.Remove(0, Field_97_A.Length - 16384);
				}
			}
		}

		internal void Method_118_a(object P_0, DataReceivedEventArgs P_1)
		{
			if (P_1.Data == null)
			{
				Field_98_A.TrySetResult(result: true);
			}
			else
			{
				Field_99_A(P_0, P_1);
			}
		}

		internal void Method_119_B(object P_0, DataReceivedEventArgs P_1)
		{
			if (P_1.Data == null)
			{
				Field_100_a.TrySetResult(result: true);
			}
			else
			{
				Field_99_A(P_0, P_1);
			}
		}
	}

	private const string Field_94_A = "6126EC2196800528CDB34123840B3F8AE7ECAE6E317CC470E9F9BEA4917F9EBB";

	internal static string Method_114_A(string P_0)
	{
		string input = Regex.Replace(P_0, "\\x1B\\[[0-?]*[ -/]*[@-~]", "");
		int num = 0;
		foreach (Match item in Regex.Matches(input, "(?<![\\p{L}\\p{N}])(?:code|код)\\s*[:=\\-]?\\s*[\\[(]?\\s*(80|50|10)(?![\\p{L}\\p{N}])", RegexOptions.IgnoreCase))
		{
			num = Math.Max(num, int.Parse(item.Groups[1].Value));
		}
		if (num > 0)
		{
			return "Code" + num;
		}
		if (!Regex.IsMatch(input, "\\bNo javaw\\.exe processes found\\b", RegexOptions.IgnoreCase))
		{
			return "Unknown";
		}
		return "NoJava";
	}

	public static void Method_115_A(ScanResult P_0, CancellationToken P_1)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Tools", "jmd.exe");
		if (!File.Exists(text))
		{
			text = Path.Combine(folderPath, "OneDrive", "Desktop", "Tools", "jmd.exe");
		}
		if (!File.Exists(text))
		{
			text = Path.Combine(ToolkitExtractor.Method_120_A(), "Omega", "jmd.exe");
		}
		if (!File.Exists(text))
		{
			text = Path.Combine(ToolkitExtractor.Method_123_B(), "Omega", "jmd.exe");
		}
		if (!File.Exists(text))
		{
			P_0.Field_2_a.Add(new string[3]
			{
				"Unavailable",
				"JMD",
				"В папке Tools нет jmd.exe."
			});
			return;
		}
		try
		{
			P_1.ThrowIfCancellationRequested();
			ToolkitExtractor.Method_121_A(text);
			using FileStream inputStream = File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read);
			using SHA256 sHA = SHA256.Create();
			if (BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "") != "6126EC2196800528CDB34123840B3F8AE7ECAE6E317CC470E9F9BEA4917F9EBB")
			{
				throw new IOException("Версия jmd.exe отличается от присланной.");
			}
			using Process process = Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				WorkingDirectory = Environment.SystemDirectory
			});
			StringBuilder Field_97_A = new StringBuilder();
			object Field_95_A = new object();
			TaskCompletionSource<bool> Field_98_A = new TaskCompletionSource<bool>();
			TaskCompletionSource<bool> Field_100_a = new TaskCompletionSource<bool>();
			string Field_96_A = null;
			DataReceivedEventHandler Field_99_A = delegate(object obj, DataReceivedEventArgs e)
			{
				if (e.Data == null)
				{
					return;
				}
				lock (Field_95_A)
				{
					string text3 = Method_114_A(e.Data);
					if (text3 == "Code80" || (text3 == "Code50" && Field_96_A != "Code80"))
					{
						Field_96_A = text3;
					}
					Field_97_A.AppendLine(e.Data);
					if (Field_97_A.Length > 16384)
					{
						Field_97_A.Remove(0, Field_97_A.Length - 16384);
					}
				}
			};
			process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
			{
				if (e.Data == null)
				{
					Field_98_A.TrySetResult(result: true);
				}
				else
				{
					Field_99_A(sender, e);
				}
			};
			process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
			{
				if (e.Data == null)
				{
					Field_100_a.TrySetResult(result: true);
				}
				else
				{
					Field_99_A(sender, e);
				}
			};
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			process.StandardInput.Close();
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				bool flag;
				while (!(flag = process.WaitForExit(100)))
				{
					P_1.ThrowIfCancellationRequested();
					if (stopwatch.ElapsedMilliseconds > 30000)
					{
						break;
					}
				}
				P_1.ThrowIfCancellationRequested();
				if (flag)
				{
					Task.WaitAll(new Task[2] { Field_98_A.Task, Field_100_a.Task }, 1200);
				}
				string text2;
				lock (Field_95_A)
				{
					text2 = Field_96_A ?? Method_114_A(Field_97_A.ToString());
				}
				if (text2 == "Code80" || text2 == "Code50")
				{
					P_0.Field_1_A.Add(new string[7]
					{
						(text2 == "Code80") ? "JmdConfirmed" : "JmdPossible",
						"JMD",
						"JMD",
						text,
						text2,
						"",
						""
					});
				}
				if (text2 == "NoJava")
				{
					P_0.Field_2_a.Add(new string[3]
					{
						"Unavailable",
						"JMD",
						"JMD не нашёл работающий javaw.exe."
					});
				}
				else if (!flag && text2 != "Code80" && text2 != "Code50")
				{
					P_0.Field_2_a.Add(new string[3]
					{
						"Partial",
						"JMD",
						"JMD не завершил проверку за 30 секунд."
					});
				}
				else if (text2 == "Unknown")
				{
					P_0.Field_2_a.Add(new string[3]
					{
						"Partial",
						"JMD",
						"JMD не вернул распознанный код."
					});
				}
				else
				{
					P_0.Field_2_a.Add(new string[3]
					{
						"Read",
						"JMD",
						text2
					});
				}
			}
			finally
			{
				if (!process.HasExited)
				{
					try
					{
						process.Kill();
						process.WaitForExit(1000);
					}
					catch (InvalidOperationException)
					{
					}
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			P_0.Field_2_a.Add(new string[3]
			{
				"Unavailable",
				"JMD",
				ex3.GetBaseException().Message
			});
		}
	}
}
