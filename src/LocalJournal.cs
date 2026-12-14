using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

public static class LocalJournal
{
	public sealed class JavaPrefetch
	{
		public string[] JarPaths { get; set; }

		public DateTime? LastRunUtc { get; set; }
	}

	public sealed class Entry
	{
		public string Name { get; set; }

		public string ParentId { get; set; }

		public uint Reason { get; set; }

		public long Usn { get; set; }

		public DateTime Time { get; set; }
	}

	private const int PrefetchLimit = 8388608;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DeviceIoControl(SafeFileHandle handle, uint operation, byte[] input, int inputSize, byte[] output, int outputSize, out int returned, IntPtr overlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetFileInformationByHandleEx(SafeFileHandle handle, int information, byte[] output, uint size);

	[DllImport("ntdll.dll")]
	private static extern int RtlGetCompressionWorkSpaceSize(ushort format, out uint bufferSize, out uint fragmentSize);

	[DllImport("ntdll.dll")]
	private static extern int RtlDecompressBufferEx(ushort format, byte[] result, uint resultSize, byte[] source, uint sourceSize, out uint written, IntPtr workspace);

	public static JavaPrefetch ReadJavaPrefetch(string path)
	{
		byte[] array;
		using (FileStream fileStream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			long length = fileStream.Length;
			if (length < 8 || length > 8388608)
			{
				throw new InvalidDataException("Недопустимый размер Prefetch.");
			}
			array = binaryReader.ReadBytes((int)length);
			if (array.Length != length)
			{
				throw new InvalidDataException("Запись Prefetch изменилась во время чтения.");
			}
		}
		if (array[0] == 77 && array[1] == 65 && array[2] == 77)
		{
			if (array[3] != 4)
			{
				throw new InvalidDataException("Неподдерживаемый тип сжатия Prefetch.");
			}
			uint num = BitConverter.ToUInt32(array, 4);
			if (num < 136 || num > 8388608 || RtlGetCompressionWorkSpaceSize(4, out var bufferSize, out var fragmentSize) != 0 || (bufferSize == 0 && fragmentSize == 0) || bufferSize > 8388608 || fragmentSize > 8388608)
			{
				throw new InvalidDataException("Не удалось подготовить чтение сжатого Prefetch.");
			}
			byte[] array2 = new byte[array.Length - 8];
			Buffer.BlockCopy(array, 8, array2, 0, array2.Length);
			array = new byte[num];
			IntPtr intPtr = Marshal.AllocHGlobal((int)Math.Max(bufferSize, fragmentSize));
			try
			{
				if (RtlDecompressBufferEx(4, array, num, array2, (uint)array2.Length, out var written, intPtr) != 0 || written != num)
				{
					throw new InvalidDataException("Не удалось распаковать Prefetch.");
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		if (array.Length < 136 || BitConverter.ToUInt32(array, 4) != 1094927187 || BitConverter.ToUInt32(array, 12) != array.Length)
		{
			throw new InvalidDataException("Неверный заголовок Prefetch.");
		}
		uint num2 = BitConverter.ToUInt32(array, 0);
		if (num2 != 17 && num2 != 23 && num2 != 26 && num2 != 30 && num2 != 31)
		{
			throw new InvalidDataException("Версия Prefetch не поддерживается.");
		}
		string a = Encoding.Unicode.GetString(array, 16, 60).Split(default(char))[0];
		if (!string.Equals(a, "java.exe", StringComparison.OrdinalIgnoreCase) && !string.Equals(a, "javaw.exe", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException("Запись Prefetch относится к другой программе.");
		}
		uint num3 = BitConverter.ToUInt32(array, 100);
		uint num4 = BitConverter.ToUInt32(array, 104);
		if (num3 < 136 || num3 % 2 != 0 || num4 % 2 != 0 || (ulong)((long)num3 + (long)num4) > (ulong)array.Length)
		{
			throw new InvalidDataException("Некорректный список файлов Prefetch.");
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array3 = Encoding.Unicode.GetString(array, (int)num3, (int)num4).Split(default(char));
		foreach (string text in array3)
		{
			if (text.Length <= 32767 && text.EndsWith(".jar", StringComparison.OrdinalIgnoreCase))
			{
				hashSet.Add(text);
			}
		}
		JavaPrefetch javaPrefetch = new JavaPrefetch
		{
			JarPaths = new List<string>(hashSet).ToArray()
		};
		int startIndex = ((num2 == 17) ? 120 : 128);
		long num5 = BitConverter.ToInt64(array, startIndex);
		if (num5 > 0 && num5 <= 2650467743999999999L)
		{
			javaPrefetch.LastRunUtc = DateTime.FromFileTimeUtc(num5);
		}
		return javaPrefetch;
	}

	public static bool IsCloudItem(string path)
	{
		using SafeFileHandle safeFileHandle = CreateFile(path, 128u, 7u, IntPtr.Zero, 3u, 35651584u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		byte[] array = new byte[8];
		if (!GetFileInformationByHandleEx(safeFileHandle, 9, array, (uint)array.Length))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return (BitConverter.ToUInt32(array, 4) & 0xFFFF0FFFu) == 2415919130u;
	}

	public static string DirectoryId(string path)
	{
		using SafeFileHandle safeFileHandle = CreateFile(path.TrimEnd('\\'), 128u, 7u, IntPtr.Zero, 3u, 33554432u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		byte[] array = new byte[24];
		if (!GetFileInformationByHandleEx(safeFileHandle, 18, array, (uint)array.Length))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return BitConverter.ToString(array, 8, 16);
	}

	public static IEnumerable<Entry> Read(string volume)
	{
		if (volume.Length != 2 || !char.IsLetter(volume[0]) || volume[1] != ':')
		{
			throw new ArgumentException("Ожидалась буква тома.");
		}
		using SafeFileHandle safeFileHandle = CreateFile("\\\\.\\" + volume, 2147483648u, 7u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		byte[] array = new byte[128];
		if (!DeviceIoControl(safeFileHandle, 590068u, null, 0, array, array.Length, out var returned, IntPtr.Zero))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		if (returned < 24)
		{
			throw new InvalidOperationException("Неполный заголовок журнала USN.");
		}
		long val = BitConverter.ToInt64(array, 8);
		long num = BitConverter.ToInt64(array, 16);
		long num2 = Math.Max(val, num - 33554432);
		byte[] array2 = new byte[40];
		byte[] array3 = new byte[65536];
		Buffer.BlockCopy(BitConverter.GetBytes(48896u), 0, array2, 8, 4);
		Buffer.BlockCopy(array, 0, array2, 32, 8);
		while (num2 < num)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array2, 0, 8);
			if (!DeviceIoControl(safeFileHandle, 590011u, array2, array2.Length, array3, array3.Length, out returned, IntPtr.Zero))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			if (returned < 8)
			{
				throw new InvalidOperationException("Неполный блок журнала USN.");
			}
			long num3 = BitConverter.ToInt64(array3, 0);
			int num4;
			for (int i = 8; i + 8 <= returned; i += num4)
			{
				num4 = BitConverter.ToInt32(array3, i);
				if (num4 < 8 || num4 > returned - i)
				{
					throw new InvalidOperationException("Повреждённая длина записи USN.");
				}
				int num5 = BitConverter.ToUInt16(array3, i + 4);
				int num6 = ((num5 == 3) ? 16 : 0);
				if ((num5 == 2 || num5 == 3) && num4 >= 60 + num6)
				{
					int num7 = BitConverter.ToUInt16(array3, i + 56 + num6);
					int num8 = BitConverter.ToUInt16(array3, i + 58 + num6);
					long num9 = BitConverter.ToInt64(array3, i + 32 + num6);
					if (num7 > 0 && num7 % 2 == 0 && num8 >= 60 + num6 && num8 + num7 <= num4 && num9 > 0 && num9 <= 2650467743999999999L)
					{
						byte[] array4 = new byte[16];
						Buffer.BlockCopy(array3, i + 16 + ((num5 == 3) ? 8 : 0), array4, 0, (num5 == 3) ? 16 : 8);
						yield return new Entry
						{
							Name = Encoding.Unicode.GetString(array3, i + num8, num7),
							ParentId = BitConverter.ToString(array4),
							Usn = BitConverter.ToInt64(array3, i + 24 + num6),
							Reason = BitConverter.ToUInt32(array3, i + 40 + num6),
							Time = DateTime.FromFileTimeUtc(num9)
						};
					}
				}
			}
			if (num3 > num2)
			{
				num2 = num3;
				continue;
			}
			yield break;
		}
	}
}
