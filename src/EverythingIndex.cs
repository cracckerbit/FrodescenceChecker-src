using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

public sealed class EverythingIndex : NativeWindow
{
	private struct NestedType_33_A
	{
		public IntPtr Field_128_A;

		public int Field_129_A;

		public IntPtr Field_130_a;
	}

	private const int ReplyId = 2197;

	private const int CopyDataMessage = 74;

	private IntPtr indexWindow;

	private byte[] reply;

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr FindWindow(string windowClass, string title);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SendMessageTimeout(IntPtr window, int message, IntPtr sender, ref NestedType_33_A copy, int flags, int timeout, out IntPtr result);

	public static string[] Search(string query)
	{
		EverythingIndex everythingIndex = new EverythingIndex();
		string[] array = new string[3]
		{
			"_(1.5a)",
			"_(1.5)",
			""
		};
		foreach (string text in array)
		{
			everythingIndex.indexWindow = FindWindow("EVERYTHING_TASKBAR_NOTIFICATION" + text, null);
			if (everythingIndex.indexWindow != IntPtr.Zero)
			{
				break;
			}
		}
		if (everythingIndex.indexWindow == IntPtr.Zero)
		{
			throw new IOException("Окно индекса Everything недоступно.");
		}
		everythingIndex.CreateHandle(new CreateParams());
		try
		{
			byte[] array3;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				int[] obj = new int[7] { 0, 2197, 0, 0, 2001, 4, 1 };
				obj[0] = everythingIndex.Handle.ToInt32();
				int[] array2 = obj;
				foreach (int value in array2)
				{
					binaryWriter.Write(value);
				}
				binaryWriter.Write(Encoding.Unicode.GetBytes(query + "\u0000"));
				array3 = memoryStream.ToArray();
			}
			GCHandle gCHandle = GCHandle.Alloc(array3, GCHandleType.Pinned);
			try
			{
				NestedType_33_A copy = new NestedType_33_A
				{
					Field_128_A = (IntPtr)18,
					Field_129_A = array3.Length,
					Field_130_a = gCHandle.AddrOfPinnedObject()
				};
				if (SendMessageTimeout(everythingIndex.indexWindow, 74, everythingIndex.Handle, ref copy, 2, 2000, out var result) == IntPtr.Zero || result == IntPtr.Zero)
				{
					throw new IOException("Everything не принял запрос.");
				}
			}
			finally
			{
				gCHandle.Free();
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (everythingIndex.reply == null && stopwatch.ElapsedMilliseconds < 2500)
			{
				Application.DoEvents();
				Thread.Sleep(10);
			}
			if (everythingIndex.reply == null)
			{
				throw new TimeoutException("Everything не ответил на запрос.");
			}
			return Parse(everythingIndex.reply);
		}
		finally
		{
			everythingIndex.DestroyHandle();
		}
	}

	protected override void WndProc(ref Message message)
	{
		if (message.Msg == 74 && (message.WParam == indexWindow || message.WParam == IntPtr.Zero) && message.LParam != IntPtr.Zero)
		{
			NestedType_33_A nestedType_33_A = (NestedType_33_A)Marshal.PtrToStructure(message.LParam, typeof(NestedType_33_A));
			if (nestedType_33_A.Field_128_A == (IntPtr)2197 && nestedType_33_A.Field_129_A >= 20 && nestedType_33_A.Field_129_A <= 16777216 && nestedType_33_A.Field_130_a != IntPtr.Zero)
			{
				reply = new byte[nestedType_33_A.Field_129_A];
				Marshal.Copy(nestedType_33_A.Field_130_a, reply, 0, nestedType_33_A.Field_129_A);
				message.Result = (IntPtr)1;
				return;
			}
		}
		base.WndProc(ref message);
	}

	private static string[] Parse(byte[] data)
	{
		int num = BitConverter.ToInt32(data, 4);
		if (num < 0 || num > 2001 || data.Length < 20 + num * 8 || BitConverter.ToInt32(data, 12) != 4)
		{
			throw new InvalidDataException("Некорректный ответ индекса Everything.");
		}
		List<string> list = new List<string>();
		for (int i = 0; i < num; i++)
		{
			int num2 = 20 + i * 8;
			if ((BitConverter.ToInt32(data, num2) & 3) == 0)
			{
				int num3 = BitConverter.ToInt32(data, num2 + 4);
				if (num3 < 20 + num * 8 || num3 > data.Length - 6)
				{
					throw new InvalidDataException("Некорректное смещение в ответе Everything.");
				}
				int num4 = BitConverter.ToInt32(data, num3);
				if (num4 < 0 || num4 > (data.Length - num3 - 6) / 2)
				{
					throw new InvalidDataException("Некорректная длина пути Everything.");
				}
				list.Add(Encoding.Unicode.GetString(data, num3 + 4, num4 * 2));
			}
		}
		return list.ToArray();
	}
}
