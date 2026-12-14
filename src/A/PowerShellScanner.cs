using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Management.Automation.Runspaces;
using System.Runtime.CompilerServices;
using System.Security;
using System.Threading;
using Microsoft.Win32;

namespace A;

internal sealed class PowerShellScanner : IDisposable
{
	[CompilerGenerated]
	private sealed class NestedType_6_A
	{
		public IProgress<ProgressRecord> Field_5_A;

		public PowerShell Field_6_A;

		internal void Method_14_A(object P_0, DataAddedEventArgs P_1)
		{
			Field_5_A.Report(Field_6_A.Streams.Progress[P_1.Index]);
		}

		internal void Method_15_A()
		{
			Field_6_A.BeginStop(null, null);
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_7_a
	{
		public string Field_7_A;

		internal bool Method_17_A(string P_0)
		{
			return string.Equals(P_0, Field_7_A, StringComparison.OrdinalIgnoreCase);
		}
	}

	private readonly string Field_3_A;

	private readonly Runspace Field_4_A;

	public PowerShellScanner(IProgress<int> P_0)
	{
		using (Stream stream = typeof(PowerShellScanner).Assembly.GetManifestResourceStream("detector.ps1"))
		{
			using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
			using StreamReader streamReader = new StreamReader(stream2);
			Field_3_A = streamReader.ReadToEnd();
		}
		P_0.Report(22);
		Parser.ParseInput(Field_3_A, out var _, out var errors);
		if (errors.Length != 0)
		{
			throw new InvalidDataException(errors[0].Message);
		}
		P_0.Report(55);
		Field_4_A = RunspaceFactory.CreateRunspace();
		try
		{
			Field_4_A.ApartmentState = ApartmentState.MTA;
			Field_4_A.ThreadOptions = PSThreadOptions.ReuseThread;
			Field_4_A.Open();
		}
		catch
		{
			Field_4_A.Dispose();
			throw;
		}
		P_0.Report(90);
	}

	private static string Method_8_A()
	{
		try
		{
			string text = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\User Shell Folders", "{374DE290-123F-4565-9164-39C4925E467B}", null) as string;
			if (string.IsNullOrWhiteSpace(text) || text.Length < 4 || text[1] != ':' || text[2] != '\\')
			{
				return null;
			}
			return text;
		}
		catch (SecurityException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
		catch (IOException)
		{
			return null;
		}
	}

	private static string Method_9_a()
	{
		string result = null;
		DateTime dateTime = DateTime.MinValue;
		string[] array = new string[3]
		{
			ToolkitExtractor.Method_120_A(),
			ToolkitExtractor.Method_123_B(),
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Tools")
		};
		foreach (string text in array)
		{
			string[] array2 = new string[2]
			{
				text,
				Path.Combine(text, "SrumECmd")
			};
			foreach (string text2 in array2)
			{
				try
				{
					ToolkitExtractor.Method_121_A(text2);
					if (!Directory.Exists(text2))
					{
						continue;
					}
					int num = 0;
					foreach (string item in Directory.EnumerateFiles(text2, "*NetworkUsages*.csv", SearchOption.TopDirectoryOnly))
					{
						if (++num > 256)
						{
							break;
						}
						if (!item.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						FileInfo fileInfo = new FileInfo(item);
						try
						{
							ToolkitExtractor.Method_121_A(item);
							if ((fileInfo.Attributes & (FileAttributes)4460544) == 0 && fileInfo.Length > 0 && fileInfo.Length <= 134217728 && fileInfo.LastWriteTimeUtc > dateTime)
							{
								result = item;
								dateTime = fileInfo.LastWriteTimeUtc;
							}
						}
						catch (IOException)
						{
						}
						catch (UnauthorizedAccessException)
						{
						}
					}
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (SecurityException)
				{
				}
			}
		}
		return result;
	}

	public ScanResult Method_10_A(string P_0, string P_1, bool P_2, string P_3, string P_4, IProgress<ProgressRecord> P_5, CancellationToken P_6)
	{
		PowerShell Field_6_A = PowerShell.Create();
		try
		{
			Field_6_A.Runspace = Field_4_A;
			Field_6_A.AddScript(Field_3_A, useLocalScope: true).AddParameter("CheckData", DetectionRules.Method_130_A()).AddParameter("ReportProgress")
				.AddParameter("LiveArtifacts");
			if (P_0.Length > 0)
			{
				Field_6_A.AddParameter("MinecraftProfile", new string[1] { P_0 });
			}
			if (P_1.Length > 0)
			{
				List<string> list = new List<string> { P_1 };
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
				if (string.Equals(P_1, Path.Combine(folderPath, "Downloads"), StringComparison.OrdinalIgnoreCase))
				{
					string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
					string pathRoot = Path.GetPathRoot(folderPath);
					string[] array = new string[5]
					{
						Method_8_A(),
						Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
						Path.Combine(folderPath, "OneDrive", "Desktop"),
						Path.Combine(folderPath2, "Zenith-Launcher"),
						Path.Combine(pathRoot, "Zenith")
					};
					foreach (string Field_7_A in array)
					{
						if (Directory.Exists(Field_7_A) && !list.Exists((string a) => string.Equals(a, Field_7_A, StringComparison.OrdinalIgnoreCase)))
						{
							list.Add(Field_7_A);
						}
					}
				}
				Field_6_A.AddParameter("FileRoot", list.ToArray());
			}
			if (P_2)
			{
				Field_6_A.AddParameter("LiveSysmon");
			}
			if (string.IsNullOrWhiteSpace(P_3))
			{
				P_3 = Method_9_a();
			}
			if (!string.IsNullOrWhiteSpace(P_3))
			{
				Field_6_A.AddParameter("NetworkUsageCsv", P_3);
			}
			if (P_4.Length > 0)
			{
				Field_6_A.AddParameter("JournalTraceCsv", P_4);
			}
			Field_6_A.Streams.Progress.DataAdded += delegate(object obj, DataAddedEventArgs e)
			{
				P_5.Report(Field_6_A.Streams.Progress[e.Index]);
			};
			P_6.ThrowIfCancellationRequested();
			IAsyncResult asyncResult = Field_6_A.BeginInvoke();
			PSDataCollection<PSObject> pSDataCollection;
			using (P_6.Register(delegate
			{
				Field_6_A.BeginStop(null, null);
			}))
			{
				pSDataCollection = Field_6_A.EndInvoke(asyncResult);
			}
			P_6.ThrowIfCancellationRequested();
			if (pSDataCollection.Count != 1 || pSDataCollection[0].Properties["Findings"] == null)
			{
				throw new InvalidDataException((Field_6_A.Streams.Error.Count > 0) ? Field_6_A.Streams.Error[0].ToString() : "Сканер не вернул отчёт.");
			}
			ScanResult scanResult = new ScanResult();
			Method_11_A(pSDataCollection[0], "Findings", scanResult.Field_1_A, "Status", "Family", "Source", "Path", "Evidence", "Time", "SHA256");
			Method_11_A(pSDataCollection[0], "Coverage", scanResult.Field_2_a, "State", "Source", "Detail");
			P_5.Report(new ProgressRecord(2, "Проверка", "Проверка инжекта через JMD")
			{
				PercentComplete = 94
			});
			JmdScanner.Method_115_A(scanResult, P_6);
			return scanResult;
		}
		finally
		{
			if (Field_6_A != null)
			{
				((IDisposable)Field_6_A).Dispose();
			}
		}
	}

	private static void Method_11_A(PSObject P_0, string P_1, List<string[]> P_2, params string[] q088)
	{
		foreach (object item in (IEnumerable)P_0.Properties[P_1].Value)
		{
			PSObject pSObject = PSObject.AsPSObject(item);
			string[] array = new string[q088.Length];
			for (int i = 0; i < q088.Length; i++)
			{
				array[i] = Convert.ToString(pSObject.Properties[q088[i]].Value);
			}
			P_2.Add(array);
		}
	}

	public void Dispose()
	{
		Field_4_A.Dispose();
	}
}
