using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace A;

internal static class ResourceIntegrity
{
	internal static void Method_2_A()
	{
		Method_3_A("detector.ps1", "2504baf396853227976b9126b0673a5562d476610417926173b619fbc9cde7fb");
		Method_3_A("portrait", "1411abf5a1ab451a4a5c44899d4330ccc7d1387d3c72a0c233a067edd018c86f");
		Method_3_A("kittens.png", "21b6e63a9a73946db795f835a8a9e0412a28824774bbc4aeada86d710b04ff19");
		Method_3_A("toolkits.zip", "c806f34e8352cc6da84c2dd0dea7074afd66449421e94c1250c40e5dbf18371e");
	}

	private static void Method_3_A(string P_0, string P_1)
	{
		using Stream stream = typeof(ResourceIntegrity).Assembly.GetManifestResourceStream(P_0);
		using SHA256 sHA = SHA256.Create();
		if (stream == null || !string.Equals(P_1, BitConverter.ToString(sHA.ComputeHash(stream)).Replace("-", ""), StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException("Изменён или отсутствует ресурс " + P_0 + ".");
		}
	}

	internal static void Method_4_A(Hashtable P_0, string P_1)
	{
		List<string> list = new List<string>();
		foreach (string key in P_0.Keys)
		{
			list.Add(key);
		}
		list.Sort(StringComparer.Ordinal);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in list)
		{
			Method_5_A(stringBuilder, item);
			Method_5_A(stringBuilder, P_0[item]);
		}
		using SHA256 sHA = SHA256.Create();
		string b = BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder.ToString()))).Replace("-", "");
		if (!string.Equals(P_1, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException("Нарушена целостность таблицы проверок.");
		}
	}

	private static void Method_5_A(StringBuilder P_0, object P_1)
	{
		if (P_1 is string)
		{
			string text = (string)P_1;
			P_0.Append('s').Append(Encoding.UTF8.GetByteCount(text).ToString(CultureInfo.InvariantCulture)).Append(':')
				.Append(text);
			return;
		}
		if (P_1 is int)
		{
			P_0.Append('i').Append(((int)P_1).ToString(CultureInfo.InvariantCulture)).Append(';');
			return;
		}
		if (P_1 is Array)
		{
			P_0.Append('[');
			foreach (object item in (Array)P_1)
			{
				Method_5_A(P_0, item);
			}
			P_0.Append(']');
			return;
		}
		throw new InvalidDataException("Недопустимый формат таблицы проверок.");
	}
}
