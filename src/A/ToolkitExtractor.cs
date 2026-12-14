using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;

namespace A;

internal static class ToolkitExtractor
{
	private static readonly string[] Field_101_A = new string[3]
	{
		"Beta",
		"Omega",
		"Gamma"
	};

	public static string Method_120_A()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive", "Desktop", "Tools");
		if (!Directory.Exists(text))
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Tools");
		}
		return text;
	}

	internal static void Method_121_A(string P_0)
	{
		string fullPath = Path.GetFullPath(P_0);
		if (fullPath.StartsWith("\\\\", StringComparison.Ordinal))
		{
			throw new IOException("Сетевые пути недоступны.");
		}
		if (Environment.OSVersion.Platform == PlatformID.Win32NT)
		{
			DriveType driveType = new DriveInfo(Path.GetPathRoot(fullPath)).DriveType;
			if (driveType != DriveType.Fixed && driveType != DriveType.Removable)
			{
				throw new IOException("Нужен локальный диск.");
			}
		}
		Stack<string> stack = new Stack<string>();
		string text = fullPath;
		while (!string.IsNullOrEmpty(text))
		{
			stack.Push(text);
			text = Path.GetDirectoryName(text);
		}
		foreach (string item in stack)
		{
			try
			{
				FileAttributes attributes = File.GetAttributes(item);
				if ((attributes & FileAttributes.ReparsePoint) == 0)
				{
					continue;
				}
				bool flag = false;
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					try
					{
						flag = LocalJournal.IsCloudItem(item);
					}
					catch (Win32Exception)
					{
					}
				}
				if (!flag)
				{
					throw new IOException("Выберите локальную папку без перенаправлений.");
				}
				if ((attributes & FileAttributes.Directory) == 0 && (attributes & (FileAttributes)4460544) != 0)
				{
					throw new IOException("Файл недоступен локально.");
				}
			}
			catch (FileNotFoundException)
			{
				break;
			}
			catch (DirectoryNotFoundException)
			{
				break;
			}
		}
	}

	internal static string Method_122_a()
	{
		string text = Method_123_B();
		string[] array = new string[2]
		{
			Method_120_A(),
			text
		};
		foreach (string text2 in array)
		{
			try
			{
				Method_121_A(text2);
				Directory.CreateDirectory(text2);
				using (File.Create(Path.Combine(text2, Guid.NewGuid().ToString("N") + ".tmp"), 4096, FileOptions.DeleteOnClose))
				{
				}
				return text2;
			}
			catch (IOException)
			{
				if (text2 == text)
				{
					throw;
				}
			}
			catch (UnauthorizedAccessException)
			{
				if (text2 == text)
				{
					throw;
				}
			}
		}
		return text;
	}

	internal static string Method_123_B()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FrodescenceChecker", "Tools");
	}

	internal static List<string> Method_124_A(string P_0, string P_1, IProgress<string> P_2, CancellationToken P_3)
	{
		List<string> list = new List<string>();
		int num = Array.IndexOf(Field_101_A, P_0);
		if (num < 0)
		{
			throw new ArgumentException("Неизвестный комплект.");
		}
		Method_121_A(P_1);
		Directory.CreateDirectory(P_1);
		using Stream stream = typeof(ToolkitExtractor).Assembly.GetManifestResourceStream("toolkits.zip");
		using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
		foreach (ZipArchiveEntry entry in zipArchive.Entries)
		{
			string[] array = entry.FullName.Replace('\\', '/').Split('/');
			if (array.Length != 2 || array[1].Length == 0)
			{
				continue;
			}
			string text = Path.GetExtension(array[1]).ToLowerInvariant();
			if ((text != ".exe" && text != ".jar" && text != ".zip") || (array[1] == "browserdownloadsview.zip" && Environment.Is64BitOperatingSystem) || (array[1] == "browserdownloadsview-x64.zip" && !Environment.Is64BitOperatingSystem))
			{
				continue;
			}
			int num2 = Array.IndexOf(Field_101_A, array[0]);
			if (num2 < 0 || num2 > num)
			{
				continue;
			}
			P_3.ThrowIfCancellationRequested();
			try
			{
				string text2 = Path.Combine(P_1, Field_101_A[num2]);
				if (num2 == 2 && array[1] == "InjGen.exe")
				{
					text2 = Path.Combine(text2, "InjGen-v2.0");
				}
				Method_121_A(text2);
				Directory.CreateDirectory(text2);
				using Stream stream2 = entry.Open();
				if (text == ".zip")
				{
					using ZipArchive zipArchive2 = new ZipArchive(stream2, ZipArchiveMode.Read);
					ZipArchiveEntry zipArchiveEntry = Method_125_A(zipArchive2);
					P_2.Report("Сохраняется " + zipArchiveEntry.Name + "…");
					string text3 = Method_126_A(text2, zipArchiveEntry.Name);
					using Stream stream3 = zipArchiveEntry.Open();
					Method_128_A(text3, stream3, zipArchiveEntry.Length, P_3);
				}
				else
				{
					P_2.Report("Сохраняется " + array[1] + "…");
					Method_128_A(Method_126_A(text2, array[1]), stream2, entry.Length, P_3);
				}
			}
			catch (Exception ex)
			{
				Method_127_A(list, array[1], ex);
			}
		}
		return list;
	}

	private static ZipArchiveEntry Method_125_A(ZipArchive P_0)
	{
		ZipArchiveEntry zipArchiveEntry = null;
		foreach (ZipArchiveEntry entry in P_0.Entries)
		{
			if (entry.FullName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
			{
				if (entry.FullName != entry.Name || zipArchiveEntry != null || entry.FullName.IndexOfAny(new char[2] { '/', '\\' }) >= 0)
				{
					throw new InvalidDataException("В архиве ожидалась одна программа в корне.");
				}
				zipArchiveEntry = entry;
			}
		}
		if (zipArchiveEntry == null)
		{
			throw new InvalidDataException("В архиве нет программы.");
		}
		return zipArchiveEntry;
	}

	private static string Method_126_A(string P_0, string P_1)
	{
		if (string.IsNullOrWhiteSpace(P_1) || P_1 == "." || P_1 == ".." || P_1.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			throw new IOException("Недопустимое имя файла в комплекте.");
		}
		return Path.Combine(P_0, P_1);
	}

	private static void Method_127_A(List<string> P_0, string P_1, Exception P_2)
	{
		if (P_2 is OperationCanceledException)
		{
			throw P_2;
		}
		P_0.Add(P_1 + " — " + P_2.GetBaseException().Message);
	}

	private static void Method_128_A(string P_0, Stream P_1, long P_2, CancellationToken P_3)
	{
		Method_121_A(P_0);
		if (File.Exists(P_0))
		{
			using (FileStream fileStream = File.Open(P_0, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				using SHA256 sHA = SHA256.Create();
				P_3.ThrowIfCancellationRequested();
				if (fileStream.Length != P_2 || !string.Equals(BitConverter.ToString(sHA.ComputeHash(fileStream)), BitConverter.ToString(sHA.ComputeHash(P_1)), StringComparison.Ordinal))
				{
					throw new IOException("Файл отличается от комплекта. Оставлен без изменений.");
				}
				P_3.ThrowIfCancellationRequested();
				return;
			}
		}
		string text = P_0 + "." + Guid.NewGuid().ToString("N") + ".partial";
		try
		{
			using (FileStream fileStream2 = File.Open(text, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				byte[] array = new byte[65536];
				int count;
				while ((count = P_1.Read(array, 0, array.Length)) > 0)
				{
					P_3.ThrowIfCancellationRequested();
					fileStream2.Write(array, 0, count);
				}
				if (fileStream2.Length == 0L || fileStream2.Length != P_2)
				{
					throw new IOException("Файл в комплекте повреждён.");
				}
			}
			P_3.ThrowIfCancellationRequested();
			File.Move(text, P_0);
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}
}
