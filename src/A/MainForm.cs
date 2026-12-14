using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management.Automation;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A;

internal sealed class MainForm : Form
{
	[Serializable]
	[CompilerGenerated]
	private sealed class NestedType_10_a
	{
		public static readonly NestedType_10_a Field_40_A = new NestedType_10_a();

		public static Func<string> Field_41_A;

		public static Predicate<string[]> Field_42_A;

		public static Predicate<string[]> Field_43_a;

		internal string Method_43_A()
		{
			return ToolkitExtractor.Method_122_a();
		}

		internal bool Method_44_A(string[] P_0)
		{
			if (!(P_0[0] == "Partial"))
			{
				return P_0[0] == "Unavailable";
			}
			return true;
		}

		internal bool Method_45_a(string[] P_0)
		{
			if (P_0[1] == "SRUM")
			{
				return P_0[0] == "Unavailable";
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_11_B
	{
		public string Field_44_A;

		public MainForm Field_45_A;

		internal async void Method_47_A(object P_0, EventArgs P_1)
		{
			await Field_45_A.Method_29_a(Field_44_A);
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_13_b
	{
		public Func<List<string[]>> Field_50_A;

		public MainForm Field_51_A;

		internal void Method_51_A(object P_0, DataGridViewCellValueEventArgs P_1)
		{
			List<string[]> list = Field_50_A();
			if (P_1.RowIndex >= 0 && P_1.RowIndex < list.Count)
			{
				string[] array = list[P_1.RowIndex];
				if (array.Length == 7)
				{
					P_1.Value = ((P_1.ColumnIndex == 0) ? Method_24_a(array) : ((P_1.ColumnIndex == 1) ? array[3] : Method_26_B(array)));
				}
				else if (P_1.ColumnIndex == 2)
				{
					P_1.Value = array[0];
				}
			}
		}

		internal void Method_52_A(object P_0, DataGridViewCellToolTipTextNeededEventArgs P_1)
		{
			List<string[]> list = Field_50_A();
			if (P_1.RowIndex >= 0 && P_1.RowIndex < list.Count && list[P_1.RowIndex].Length == 7)
			{
				P_1.ToolTipText = ((P_1.ColumnIndex == 2) ? Method_26_B(list[P_1.RowIndex]) : list[P_1.RowIndex][3]);
			}
		}

		internal void Method_53_A(object P_0, DataGridViewCellEventArgs P_1)
		{
			List<string[]> list = Field_50_A();
			if (P_1.RowIndex >= 0 && P_1.RowIndex < list.Count && list[P_1.RowIndex].Length == 7)
			{
				Field_51_A.Method_28_b(list[P_1.RowIndex]);
			}
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_14_C
	{
		public HashSet<string> Field_52_A;

		internal bool Method_55_A(string[] P_0)
		{
			if (!Method_23_A(P_0))
			{
				return false;
			}
			if ((P_0[0] == "KnownSample" || P_0[0] == "VerifiedClientContent") && P_0[3].Length > 0)
			{
				return Field_52_A.Add(P_0[3]);
			}
			return true;
		}

		internal bool Method_56_a(string[] P_0)
		{
			if (!Method_23_A(P_0))
			{
				if (P_0[0] == "Review" && Field_52_A.Contains(P_0[3]))
				{
					if (!(P_0[2] == "File name") && !(P_0[2] == "JAR metadata") && !(P_0[2] == "Windows metadata") && !(P_0[2] == "Everything size rules"))
					{
						return !(P_0[2] == "PE header");
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_15_c
	{
		public MainForm Field_53_A;

		public CancellationToken Field_54_A;

		public string Field_55_A;

		public Progress<string> Field_56_A;

		internal void Method_58_A(string P_0)
		{
			if (Field_53_A.Field_32_A && !Field_53_A.IsDisposed && Field_53_A.Field_35_A.Token == Field_54_A && !Field_54_A.IsCancellationRequested)
			{
				Field_53_A.Field_13_A.Text = P_0;
			}
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_16_D
	{
		public string Field_57_A;

		public NestedType_15_c Field_58_A;

		internal List<string> Method_60_A()
		{
			return ToolkitExtractor.Method_124_A(Field_58_A.Field_55_A, Field_57_A, Field_58_A.Field_56_A, Field_58_A.Field_54_A);
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_17_d
	{
		public MainForm Field_59_A;

		public Progress<ProgressRecord> Field_60_A;

		internal void Method_62_A(ProgressRecord P_0)
		{
			if (Field_59_A.Field_32_A && !Field_59_A.IsDisposed && !Field_59_A.Field_35_A.IsCancellationRequested && !Field_59_A.Field_34_B)
			{
				Field_59_A.Field_19_A.Method_79_a(P_0.PercentComplete);
				Field_59_A.Field_13_A.Text = P_0.StatusDescription;
			}
		}

		internal void Method_63_A(int P_0)
		{
			if (Field_59_A.Field_32_A && !Field_59_A.IsDisposed && !Field_59_A.Field_34_B)
			{
				Field_59_A.Field_19_A.Method_79_a(P_0 / 10);
			}
		}
	}

	[CompilerGenerated]
	private sealed class NestedType_18_E
	{
		public Progress<int> Field_61_A;

		public NestedType_17_d Field_62_A;

		internal ScanResult Method_65_A()
		{
			using PowerShellScanner powerShellScanner = new PowerShellScanner(Field_61_A);
			return powerShellScanner.Method_10_A(Field_62_A.Field_59_A.Field_8_A, Field_62_A.Field_59_A.Field_9_a, true, "", "", Field_62_A.Field_60_A, Field_62_A.Field_59_A.Field_35_A.Token);
		}
	}

	private readonly string Field_8_A = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");

	private readonly string Field_9_a = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

	private readonly AnimatedButton Field_10_A = new AnimatedButton(AnimatedButton.NestedType_23_A.Field_90_A)
	{
		Name = "StartScan",
		TabIndex = 0
	};

	private readonly AnimatedButton Field_11_a = new AnimatedButton(AnimatedButton.NestedType_23_A.Field_92_B)
	{
		Name = "StopAction",
		Text = "Остановить"
	};

	private readonly AnimatedButton[] Field_12_A = new AnimatedButton[3];

	private readonly Label Field_13_A = new Label
	{
		BackColor = Color.Transparent,
		AutoEllipsis = true,
		UseMnemonic = false
	};

	private readonly LinkLabel Field_14_A = new LinkLabel
	{
		BackColor = Color.Transparent,
		Text = "Открыть папку",
		TextAlign = ContentAlignment.MiddleCenter
	};

	private readonly ToolTip Field_15_A = new ToolTip();

	private string Field_16_B;

	private readonly Label Field_17_a = new Label();

	private readonly TableLayoutPanel Field_18_A = new TableLayoutPanel();

	private readonly DecorativePanel Field_19_A = new DecorativePanel
	{
		Dock = DockStyle.Fill
	};

	private readonly FlowLayoutPanel Field_20_A = new FlowLayoutPanel
	{
		Dock = DockStyle.Fill,
		WrapContents = false,
		BackColor = Color.White
	};

	private List<string[]> Field_21_A = new List<string[]>();

	private List<string[]> Field_22_a = new List<string[]>();

	private readonly DataGridView Field_23_A = new DataGridView();

	private readonly DataGridView Field_24_a = new DataGridView();

	private readonly Label Field_25_B = new Label();

	private readonly Label Field_26_b = new Label();

	private readonly TableLayoutPanel Field_27_a = new TableLayoutPanel
	{
		Dock = DockStyle.Fill,
		ColumnCount = 2,
		RowCount = 2
	};

	private readonly Color Field_28_A = Color.FromArgb(28, 30, 35);

	private readonly Color Field_29_a = Color.White;

	private readonly Color Field_30_B = Color.FromArgb(79, 85, 96);

	private ScanResult Field_31_A = new ScanResult();

	private bool Field_32_A;

	private bool Field_33_a;

	private bool Field_34_B;

	private CancellationTokenSource Field_35_A;

	public MainForm(Image P_0)
	{
		Field_19_A.Method_71_A(P_0);
		Field_19_A.AccessibleName = "Frodescence Checker · Автор Doron_100";
		Text = "Frodescence Checker";
		base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		base.StartPosition = FormStartPosition.CenterScreen;
		MinimumSize = new Size(640, 490);
		base.ClientSize = new Size(900, 600);
		DoubleBuffered = true;
		Font = new Font("Segoe UI", 9f);
		BackColor = Field_29_a;
		ForeColor = Field_28_A;
		Field_18_A.Dock = DockStyle.Fill;
		Field_18_A.Padding = new Padding(24, 16, 24, 16);
		Field_18_A.ColumnCount = 1;
		Field_18_A.RowCount = 4;
		Field_18_A.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		int[] array = new int[3] { 64, 48, 28 };
		foreach (int num in array)
		{
			Field_18_A.RowStyles.Add(new RowStyle(SizeType.Absolute, num));
		}
		Field_18_A.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		base.Controls.Add(Field_18_A);
		base.Controls.Add(Field_19_A);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			WrapContents = false
		};
		flowLayoutPanel.Controls.Add(new PictureBox
		{
			Image = P_0,
			SizeMode = PictureBoxSizeMode.Zoom,
			Size = new Size(46, 46),
			Margin = new Padding(0, 4, 14, 0)
		});
		Field_17_a.Text = "Frodescence Checker";
		Field_17_a.AutoSize = true;
		Field_17_a.Font = new Font("Segoe UI", 21f, FontStyle.Bold);
		Field_17_a.Margin = new Padding(0, 5, 0, 0);
		flowLayoutPanel.Controls.Add(Field_17_a);
		Field_18_A.Controls.Add(flowLayoutPanel, 0, 0);
		Field_10_A.Click += async delegate
		{
			if (Field_34_B)
			{
				Method_20_A(false);
			}
			else
			{
				await Method_30_B();
			}
		};
		Field_11_a.Click += delegate
		{
			Field_35_A.Cancel();
			Field_11_a.Enabled = false;
			Field_13_A.Text = "Остановка…";
		};
		Field_19_A.Controls.Add(Field_11_a);
		Field_14_A.Visible = false;
		Field_14_A.LinkClicked += delegate
		{
			if (Field_16_B == null)
			{
				return;
			}
			try
			{
				ToolkitExtractor.Method_121_A(Field_16_B);
				if (!Directory.Exists(Field_16_B))
				{
					throw new IOException("Папка Tools недоступна.");
				}
				Process.Start(new ProcessStartInfo(Field_16_B)
				{
					UseShellExecute = true
				});
			}
			catch (IOException ex)
			{
				Field_13_A.Text = ex.Message;
			}
			catch (UnauthorizedAccessException ex2)
			{
				Field_13_A.Text = ex2.Message;
			}
			catch (Win32Exception ex3)
			{
				Field_13_A.Text = ex3.Message;
			}
		};
		Field_19_A.Controls.Add(Field_14_A);
		Field_18_A.Controls.Add(Field_20_A, 0, 1);
		Field_13_A.Name = "ScanStatus";
		Field_13_A.ForeColor = Field_30_B;
		Field_13_A.TextAlign = ContentAlignment.MiddleCenter;
		Field_27_a.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		Field_27_a.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		Field_27_a.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
		Field_27_a.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		Method_19_A(0, Field_25_B, Field_23_A, () => Field_21_A);
		Method_19_A(1, Field_26_b, Field_24_a, () => Field_22_a);
		Field_18_A.Controls.Add(Field_27_a, 0, 3);
		string[] array2 = new string[3]
		{
			"Beta",
			"Omega",
			"Gamma"
		};
		for (int num2 = 0; num2 < Field_12_A.Length; num2++)
		{
			string Field_44_A = array2[num2];
			Field_12_A[num2] = new AnimatedButton(AnimatedButton.NestedType_23_A.Field_91_a)
			{
				Text = "Утилиты " + Field_44_A,
				Name = "Tools" + Field_44_A,
				TabIndex = num2 + 1
			};
			Field_12_A[num2].AccessibleDescription = "Сохранить набор программ " + Field_44_A + " в папку Tools";
			Field_12_A[num2].Click += async delegate
			{
				await Method_29_a(Field_44_A);
			};
			Field_19_A.Controls.Add(Field_12_A[num2]);
		}
		Field_19_A.Resize += delegate
		{
			Method_22_A();
		};
		Method_20_A(false);
	}

	private void Method_19_A(int P_0, Label P_1, DataGridView P_2, Func<List<string[]>> P_3)
	{
		P_1.Dock = DockStyle.Fill;
		P_1.BackColor = Color.FromArgb(30, 31, 36);
		P_1.ForeColor = ((P_0 == 0) ? Color.FromArgb(255, 87, 94) : Color.FromArgb(255, 215, 64));
		P_1.Padding = new Padding(12, 0, 8, 0);
		P_1.Font = new Font(Font.FontFamily, 12f, FontStyle.Bold);
		P_1.TextAlign = ContentAlignment.MiddleLeft;
		P_1.Margin = new Padding(8, 0, 8, 0);
		P_2.Dock = DockStyle.Fill;
		P_2.Margin = new Padding(8, 0, 8, 0);
		P_2.ReadOnly = true;
		P_2.VirtualMode = true;
		bool allowUserToAddRows = (P_2.AllowUserToDeleteRows = false);
		P_2.AllowUserToAddRows = allowUserToAddRows;
		P_2.RowHeadersVisible = false;
		P_2.MultiSelect = false;
		P_2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		P_2.BackgroundColor = Field_29_a;
		P_2.BorderStyle = BorderStyle.None;
		P_2.EnableHeadersVisualStyles = false;
		P_2.GridColor = Color.FromArgb(224, 228, 234);
		P_2.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
		P_2.DefaultCellStyle.BackColor = Field_29_a;
		P_2.DefaultCellStyle.ForeColor = Color.Black;
		P_2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 235, 243);
		P_2.DefaultCellStyle.SelectionForeColor = Color.Black;
		P_2.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
		P_2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 248);
		P_2.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
		P_2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		P_2.RowTemplate.Height = Math.Max(56, P_2.Font.Height * 3 + 8);
		P_2.Columns.Add("Finding", "Файл / служба");
		P_2.Columns.Add("Path", "Путь");
		P_2.Columns.Add("Reason", "Причина");
		P_2.Columns[0].FillWeight = 96f;
		P_2.Columns[1].FillWeight = 82f;
		P_2.Columns[2].FillWeight = 150f;
		P_2.Columns[2].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
		foreach (DataGridViewColumn column in P_2.Columns)
		{
			column.SortMode = DataGridViewColumnSortMode.NotSortable;
		}
		P_2.CellValueNeeded += delegate(object obj, DataGridViewCellValueEventArgs e)
		{
			List<string[]> list = P_3();
			if (e.RowIndex >= 0 && e.RowIndex < list.Count)
			{
				string[] array = list[e.RowIndex];
				if (array.Length == 7)
				{
					e.Value = ((e.ColumnIndex == 0) ? Method_24_a(array) : ((e.ColumnIndex == 1) ? array[3] : Method_26_B(array)));
				}
				else if (e.ColumnIndex == 2)
				{
					e.Value = array[0];
				}
			}
		};
		P_2.CellToolTipTextNeeded += delegate(object obj, DataGridViewCellToolTipTextNeededEventArgs e)
		{
			List<string[]> list = P_3();
			if (e.RowIndex >= 0 && e.RowIndex < list.Count && list[e.RowIndex].Length == 7)
			{
				e.ToolTipText = ((e.ColumnIndex == 2) ? Method_26_B(list[e.RowIndex]) : list[e.RowIndex][3]);
			}
		};
		P_2.CellDoubleClick += delegate(object obj, DataGridViewCellEventArgs e)
		{
			List<string[]> list = P_3();
			if (e.RowIndex >= 0 && e.RowIndex < list.Count && list[e.RowIndex].Length == 7)
			{
				Method_28_b(list[e.RowIndex]);
			}
		};
		Field_27_a.Controls.Add(P_1, P_0, 0);
		Field_27_a.Controls.Add(P_2, P_0, 1);
	}

	private void Method_20_A(bool P_0)
	{
		Field_34_B = P_0;
		SuspendLayout();
		Field_18_A.Visible = P_0;
		Field_14_A.Visible = false;
		Field_19_A.Visible = !P_0;
		Field_10_A.Text = (P_0 ? "Новая проверка" : "Scan");
		Field_10_A.Method_96_A(P_0 ? AnimatedButton.NestedType_23_A.Field_93_b : AnimatedButton.NestedType_23_A.Field_90_A);
		Field_13_A.Text = "";
		if (P_0)
		{
			Field_17_a.Text = "Результаты проверки";
			Field_10_A.Size = new Size(194, 42);
			Field_10_A.Visible = true;
			Field_20_A.Controls.Add(Field_10_A);
			Field_13_A.Dock = DockStyle.Fill;
			Field_18_A.Controls.Add(Field_13_A, 0, 2);
		}
		else
		{
			Field_13_A.Dock = DockStyle.None;
			Field_19_A.Controls.Add(Field_13_A);
			Field_19_A.Controls.Add(Field_10_A);
			Method_21_a(true);
		}
		ResumeLayout(performLayout: true);
		Field_10_A.Select();
	}

	private void Method_21_a(bool P_0)
	{
		Field_10_A.Visible = P_0;
		AnimatedButton[] field_12_A = Field_12_A;
		for (int i = 0; i < field_12_A.Length; i++)
		{
			field_12_A[i].Visible = P_0;
		}
		Field_11_a.Visible = !P_0;
		Field_11_a.Enabled = true;
		if (P_0)
		{
			Field_19_A.Method_80_c();
		}
		Method_22_A();
		if (!P_0)
		{
			Field_11_a.Select();
		}
		Field_19_A.Refresh();
	}

	private void Method_22_A()
	{
		if (!Field_34_B && Field_10_A.Parent == Field_19_A)
		{
			int num = Field_19_A.Method_72_a();
			int num2 = Field_19_A.Method_74_b();
			int x = num - num2 / 2;
			int y = Field_19_A.Method_73_B() - Field_19_A.Method_75_A(32);
			Field_10_A.SetBounds(x, y, num2, Field_19_A.Method_75_A(64));
			int num3 = Field_10_A.Bottom + Field_19_A.Method_75_A(7);
			for (int i = 0; i < Field_12_A.Length; i++)
			{
				Field_12_A[i].SetBounds(x, num3, num2, Field_19_A.Method_75_A(58));
				num3 = Field_12_A[i].Bottom + Field_19_A.Method_75_A(4);
			}
			int num4 = (Field_11_a.Visible ? (Field_19_A.Method_73_B() + Field_19_A.Method_75_A(51)) : (num3 + Field_19_A.Method_75_A(4)));
			int num5 = Math.Min(2 * num - 16, Field_19_A.Method_75_A(402));
			Field_13_A.SetBounds(num - num5 / 2, num4, num5, Field_19_A.Method_75_A(Field_11_a.Visible ? 58 : 32));
			Field_14_A.SetBounds(num - num5 / 2, num4 + Field_19_A.Method_75_A(32), num5, Field_19_A.Method_75_A(24));
			int num6 = Field_19_A.Method_75_A(182);
			Field_11_a.SetBounds(num - num6 / 2, Field_19_A.Method_73_B() + Field_19_A.Method_75_A(121), num6, Field_19_A.Method_75_A(46));
		}
	}

	private static bool Method_23_A(string[] P_0)
	{
		if (P_0[0] == "PolicyModListed" || P_0[0] == "PolicyServiceDisabled" || P_0[0] == "JmdConfirmed")
		{
			return true;
		}
		if (P_0[0] == "RecentRecycleCleanup" || P_0[0] == "RecentUsnDeleteCommand" || P_0[0] == "RecentShellBagsCleanup")
		{
			return true;
		}
		if (P_0[0] == "VerifiedClientContent" && P_0[6].Length > 0)
		{
			return true;
		}
		if (P_0[0] == "KnownSample" && P_0[6].Length > 0)
		{
			string text = P_0[1];
			if (text != null)
			{
				switch (text.Length)
				{
				case 9:
				{
					char c = text[0];
					if (c != 'E')
					{
						if (c != 'S' || !(text == "SystemDLC"))
						{
							break;
						}
					}
					else if (!(text == "Expensive"))
					{
						break;
					}
					goto IL_0187;
				}
				case 6:
					if (!(text == "Zenith"))
					{
						break;
					}
					goto IL_0187;
				case 5:
					if (!(text == "Delta"))
					{
						break;
					}
					goto IL_0187;
				case 4:
					if (!(text == "Mhub"))
					{
						break;
					}
					goto IL_0187;
				case 8:
					if (!(text == "Doomsday"))
					{
						break;
					}
					goto IL_0187;
				case 15:
					if (!(text == "Extended Hitbox"))
					{
						break;
					}
					goto IL_0187;
				case 7:
					if (!(text == "CatLean"))
					{
						break;
					}
					goto IL_0187;
				case 11:
					{
						if (!(text == "NexonClient"))
						{
							break;
						}
						goto IL_0187;
					}
					IL_0187:
					return true;
				}
			}
		}
		if (P_0[6].Length > 0)
		{
			if (!(P_0[0] == "ExecutionObserved") && !(P_0[0] == "ModuleLoadObserved"))
			{
				return P_0[0] == "KnownSampleRemoteThread";
			}
			return true;
		}
		return false;
	}

	private static string Method_24_a(string[] P_0)
	{
		string text = P_0[3].TrimEnd('\\', '/');
		if (text.Length == 0)
		{
			return "Системное событие";
		}
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num >= 0)
		{
			return text.Substring(num + 1);
		}
		int num2 = text.IndexOf(" · ", StringComparison.Ordinal);
		if (num2 < 0)
		{
			return text;
		}
		return text.Substring(num2 + 3);
	}

	private static string Method_25_A(string P_0)
	{
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 11:
				switch (P_0[0])
				{
				case 'K':
					if (!(P_0 == "KnownSample"))
					{
						break;
					}
					return "Известный образец";
				case 'U':
					if (!(P_0 == "Unavailable"))
					{
						break;
					}
					return "Недоступен";
				}
				break;
			case 6:
				if (!(P_0 == "Review"))
				{
					break;
				}
				return "Ручная проверка";
			case 17:
				if (!(P_0 == "ExecutionObserved"))
				{
					break;
				}
				return "Запуск";
			case 18:
				if (!(P_0 == "ModuleLoadObserved"))
				{
					break;
				}
				return "Загрузка модуля";
			case 23:
				if (!(P_0 == "KnownSampleRemoteThread"))
				{
					break;
				}
				return "Удалённый поток";
			case 16:
				if (!(P_0 == "DeletionObserved"))
				{
					break;
				}
				return "Удаление";
			case 15:
				if (!(P_0 == "DeletionCluster"))
				{
					break;
				}
				return "Группа удалений";
			case 4:
				if (!(P_0 == "Read"))
				{
					break;
				}
				return "Прочитан";
			case 7:
				if (!(P_0 == "Partial"))
				{
					break;
				}
				return "Частично";
			case 12:
				if (!(P_0 == "NotRequested"))
				{
					break;
				}
				return "Не выбран";
			}
		}
		return P_0;
	}

	private static string Method_26_B(string[] P_0)
	{
		string text = P_0[0];
		if (text != null)
		{
			switch (text.Length)
			{
			case 18:
				switch (text[9])
				{
				case 'S':
					if (!(text == "CandidateScriptDns"))
					{
						break;
					}
					return "Python запросил домен из образца";
				case 'J':
					if (!(text == "CandidateJavaTrace"))
					{
						break;
					}
					return "След связанного JAR в записи Java";
				case 'd':
					if (!(text == "ModuleLoadObserved"))
					{
						break;
					}
					return "Подтверждена загрузка известного модуля";
				}
				break;
			case 15:
				switch (text[9])
				{
				case 'S':
					if (!(text == "CandidateScript"))
					{
						break;
					}
					return "Подозрительный код Python в файле";
				case 'M':
					if (!(text == "CandidateModule"))
					{
						break;
					}
					return "Загрузка модуля с совпавшим содержимым";
				case 'L':
					if (!(text == "PolicyModListed"))
					{
						break;
					}
					return "Мод из списка запрещённых загружен";
				case 'e':
					if (!(text == "PrefetchRenamed"))
					{
						break;
					}
					return "Переименование файла Prefetch";
				}
				break;
			case 21:
				switch (text[0])
				{
				case 'C':
					if (!(text == "CandidateScriptInline"))
					{
						break;
					}
					return "Подозрительный код в команде Python";
				case 'P':
					if (!(text == "PolicyServiceDisabled"))
					{
						break;
					}
					return "Проверяемая служба отключена";
				case 'V':
					if (!(text == "VerifiedClientContent"))
					{
						break;
					}
					return "Файл подтверждён проверкой содержимого";
				}
				break;
			case 19:
				switch (text[1])
				{
				case 'a':
					if (!(text == "CandidateScriptPath"))
					{
						break;
					}
					return "Python запускался с путём к этому файлу";
				case 'y':
					if (!(text == "PythonAfterElevated"))
					{
						break;
					}
					return "Python после Minecraft и повышенного запуска";
				case 'r':
					if (!(text == "PrefetchTimeChanged"))
					{
						break;
					}
					return "Изменено время создания файла Prefetch";
				}
				break;
			case 16:
				switch (text[11])
				{
				case 'c':
					if (!(text == "CandidatePackage"))
					{
						break;
					}
					return "Подозрительный архив · совпали три компонента";
				case 'o':
					if (!(text == "CandidateProcess"))
					{
						break;
					}
					return "Запуск файла с совпавшим содержимым";
				case 'r':
					if (!(text == "CandidateJarPath"))
					{
						break;
					}
					return "Java запускала архив по этому пути";
				}
				break;
			case 17:
				switch (text[0])
				{
				case 'C':
					if (!(text == "CandidateActivity"))
					{
						break;
					}
					return "Связанный процесс создал удалённый поток";
				case 'E':
					if (!(text == "ExecutionObserved"))
					{
						break;
					}
					return "Подтверждён запуск известного образца";
				case 'P':
					if (!(text == "PolicyNamedClient"))
					{
						break;
					}
					if (P_0[2] == "Файл известного клиента")
					{
						return "Имя клиента и формат файла совпали";
					}
					if (P_0[1] == "Delta")
					{
						return P_0[4];
					}
					return "Запрещённый клиент опознан по содержимому файла";
				}
				break;
			case 20:
				switch (text[0])
				{
				case 'R':
					if (!(text == "RecentRecycleCleanup"))
					{
						break;
					}
					return "Недавнее массовое удаление из корзины";
				case 'P':
					if (!(text == "PythonAfterMinecraft"))
					{
						break;
					}
					return "Python запущен после Minecraft";
				}
				break;
			case 22:
				switch (text[6])
				{
				case 'U':
					if (!(text == "RecentUsnDeleteCommand"))
					{
						break;
					}
					return "Недавно запущена команда удаления журнала USN";
				case 'S':
					if (!(text == "RecentShellBagsCleanup"))
					{
						break;
					}
					return "Недавно удалён корневой раздел ShellBags";
				case 'e':
					if (!(text == "ElevatedAfterMinecraft"))
					{
						break;
					}
					return "Запуск с повышенными правами после Minecraft";
				case 'c':
					if (!(text == "PrefetchReparseChanged"))
					{
						break;
					}
					return "В Prefetch изменена точка перенаправления";
				}
				break;
			case 11:
				switch (text[0])
				{
				case 'J':
					if (!(text == "JmdPossible"))
					{
						break;
					}
					return "JMD Code50 · возможный инжект";
				case 'K':
					if (!(text == "KnownSample"))
					{
						break;
					}
					if (!Method_23_A(P_0))
					{
						return "Известный файл на диске · проверьте назначение";
					}
					return "Найден подтверждённый запрещённый файл";
				}
				break;
			case 13:
				if (!(text == "CandidateFile"))
				{
					break;
				}
				return "Подозрительный файл · совпало содержимое";
			case 23:
				if (!(text == "KnownSampleRemoteThread"))
				{
					break;
				}
				return "Известный образец создал удалённый поток";
			case 12:
				if (!(text == "JmdConfirmed"))
				{
					break;
				}
				return "JMD Code80 · обнаружены признаки инжекта";
			case 25:
				if (!(text == "PrefetchAttributesChanged"))
				{
					break;
				}
				return "Изменены атрибуты или время файла Prefetch";
			}
		}
		if (P_0[0] == "DeletionObserved" || P_0[0] == "DeletionTimeUnverified" || P_0[0] == "DeletionCluster")
		{
			return "Обнаружена запись об удалении";
		}
		if (P_0[0] == "JournalChanged")
		{
			return "Изменился идентификатор журнала NTFS";
		}
		if (P_0[2] == "Журналы Windows")
		{
			return "Зафиксирована очистка журнала событий";
		}
		if (P_0[2] == "Журнал NTFS" && P_0[4].StartsWith("Имя похоже", StringComparison.Ordinal))
		{
			return "В журнале есть след удаления записи";
		}
		if (P_0[2].StartsWith("SRUM", StringComparison.Ordinal))
		{
			return "Записана сетевая активность программы";
		}
		if (P_0[2] == "Prefetch")
		{
			return "Найден след запуска в Prefetch";
		}
		if (P_0[2].StartsWith("PCA", StringComparison.Ordinal) || P_0[2].StartsWith("BAM", StringComparison.Ordinal) || P_0[2].StartsWith("DAM", StringComparison.Ordinal) || P_0[2] == "Sysmon 1")
		{
			return "Найдена запись о запуске программы";
		}
		if (P_0[2] == "Sysmon 7")
		{
			return "Записана загрузка модуля";
		}
		if (P_0[2] == "Sysmon 8")
		{
			return "Записано создание удалённого потока";
		}
		if (P_0[2] == "Журнал NTFS")
		{
			return "Зафиксировано изменение файла в NTFS";
		}
		if (P_0[2] == "PE header")
		{
			return "Исполняемый файл имеет другое расширение";
		}
		if (P_0[2] == "ZIP entry")
		{
			return "Внутри архива · " + P_0[4];
		}
		if (P_0[2] == "Shortcut name")
		{
			return "Совпало имя ярлыка";
		}
		if (P_0[2] == "Cloud name")
		{
			return "Совпало имя облачного файла";
		}
		if (P_0[2] == "JAR metadata" || P_0[2] == "Windows metadata")
		{
			return "Совпали метаданные файла";
		}
		if (P_0[2] == "DLL strings" || P_0[2] == "JAR structure")
		{
			return "Совпали признаки внутри файла";
		}
		if (P_0[2] == "Everything size rules")
		{
			if (!P_0[4].StartsWith("Точный размер"))
			{
				return "Совпал размер файла";
			}
			return P_0[4];
		}
		if (P_0[4].StartsWith("Name matched: ", StringComparison.Ordinal))
		{
			return "Совпадение по имени";
		}
		return "Требуется ручная проверка";
	}

	private void Method_27_a()
	{
		DataGridView field_23_A = Field_23_A;
		int rowCount = (Field_24_a.RowCount = 0);
		field_23_A.RowCount = rowCount;
		HashSet<string> Field_52_A = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Field_21_A = Field_31_A.Field_1_A.FindAll(delegate(string[] P_0)
		{
			if (!Method_23_A(P_0))
			{
				return false;
			}
			return (!(P_0[0] == "KnownSample") && !(P_0[0] == "VerifiedClientContent")) || P_0[3].Length <= 0 || Field_52_A.Add(P_0[3]);
		});
		Field_22_a = Field_31_A.Field_1_A.FindAll((string[] P_0) => !Method_23_A(P_0) && (!(P_0[0] == "Review") || !Field_52_A.Contains(P_0[3]) || (!(P_0[2] == "File name") && !(P_0[2] == "JAR metadata") && !(P_0[2] == "Windows metadata") && !(P_0[2] == "Everything size rules") && !(P_0[2] == "PE header"))));
		Field_25_B.Text = "К бану · " + Field_21_A.Count;
		Field_26_b.Text = "Ручная проверка · " + Field_22_a.Count;
		if (Field_21_A.Count == 0)
		{
			Field_21_A.Add(new string[1] { "Оснований не найдено" });
		}
		if (Field_22_a.Count == 0)
		{
			Field_22_a.Add(new string[1] { "Находок нет" });
		}
		Field_23_A.RowCount = Field_21_A.Count;
		Field_24_a.RowCount = Field_22_a.Count;
		Field_23_A.ClearSelection();
		Field_24_a.ClearSelection();
	}

	private void Method_28_b(string[] P_0)
	{
		List<string> list = new List<string>
		{
			Method_26_B(P_0),
			"Источник: " + P_0[2]
		};
		if (P_0[0] == "PolicyNamedClient" || P_0[0] == "VerifiedClientContent" || P_0[0] == "KnownSample" || P_0[0].StartsWith("Candidate", StringComparison.Ordinal) || P_0[2] == "Хронология Sysmon" || P_0[0] == "PrefetchTimeChanged" || P_0[0] == "RecentRecycleCleanup" || P_0[0] == "RecentUsnDeleteCommand" || P_0[0] == "RecentShellBagsCleanup")
		{
			list.Add(P_0[4]);
		}
		if (P_0[3].Length > 0)
		{
			list.Add("Путь: " + P_0[3]);
		}
		if (P_0[5].Length > 0)
		{
			list.Add("Время: " + P_0[5]);
		}
		if (P_0[3].Length >= 3 && P_0[3][1] == ':' && P_0[3][2] == '\\')
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string[] item in Field_31_A.Field_1_A)
			{
				if (!(item[2] == P_0[2]) && string.Equals(item[3], P_0[3], StringComparison.OrdinalIgnoreCase))
				{
					hashSet.Add(item[2] + " · " + ((item[5].Length > 0) ? item[5] : Method_26_B(item)));
					if (hashSet.Count == 5)
					{
						break;
					}
				}
			}
			if (hashSet.Count > 0)
			{
				list.Add("");
				list.Add("Другие записи по этому пути");
				list.AddRange(hashSet);
			}
		}
		MessageBox.Show(this, string.Join(Environment.NewLine, list), Method_24_a(P_0));
	}

	private async Task Method_29_a(string P_0)
	{
		if (Field_32_A)
		{
			return;
		}
		Field_32_A = true;
		Field_35_A = new CancellationTokenSource();
		CancellationToken Field_54_A = Field_35_A.Token;
		Field_19_A.Method_78_A(P_0);
		Field_14_A.Visible = false;
		Field_16_B = null;
		Field_15_A.SetToolTip(Field_13_A, null);
		Method_21_a(false);
		Field_13_A.Text = "Подготовка комплекта " + P_0 + "…";
		Progress<string> Field_56_A = new Progress<string>(delegate(string text)
		{
			if (Field_32_A && !base.IsDisposed && Field_35_A.Token == Field_54_A && !Field_54_A.IsCancellationRequested)
			{
				Field_13_A.Text = text;
			}
		});
		try
		{
			string Field_57_A = await Task.Run(() => ToolkitExtractor.Method_122_a(), Field_54_A);
			Field_16_B = Path.Combine(Field_57_A, P_0);
			List<string> list = await Task.Run(() => ToolkitExtractor.Method_124_A(P_0, Field_57_A, Field_56_A, Field_54_A));
			Field_13_A.Text = ((list.Count == 0) ? ("Сохранено в " + Field_57_A) : "Часть утилит сохранить не удалось");
			Field_15_A.SetToolTip(Field_13_A, (list.Count == 0) ? Field_57_A : string.Join(Environment.NewLine, list));
		}
		catch (OperationCanceledException)
		{
			Field_13_A.Text = "Сохранение остановлено. Готовые файлы остались в Tools.";
		}
		catch (Exception ex2)
		{
			Field_13_A.Text = "Ошибка сохранения — " + ex2.GetBaseException().Message;
		}
		finally
		{
			Field_32_A = false;
			Field_35_A.Dispose();
			Method_21_a(true);
			Field_14_A.Visible = Field_16_B != null && Directory.Exists(Field_16_B);
			if (Field_33_a)
			{
				Close();
			}
		}
	}

	private async Task Method_30_B()
	{
		if (Field_32_A)
		{
			return;
		}
		Field_32_A = true;
		Field_35_A = new CancellationTokenSource();
		Field_19_A.Method_77_C();
		Field_14_A.Visible = false;
		Field_15_A.SetToolTip(Field_13_A, null);
		Field_31_A = new ScanResult();
		Field_13_A.Text = "Запуск сканера…";
		Method_21_a(false);
		Progress<ProgressRecord> Field_60_A = new Progress<ProgressRecord>(delegate(ProgressRecord P_0)
		{
			if (Field_32_A && !base.IsDisposed && !Field_35_A.IsCancellationRequested && !Field_34_B)
			{
				Field_19_A.Method_79_a(P_0.PercentComplete);
				Field_13_A.Text = P_0.StatusDescription;
			}
		});
		try
		{
			Progress<int> Field_61_A = new Progress<int>(delegate(int P_0)
			{
				if (Field_32_A && !base.IsDisposed && !Field_34_B)
				{
					Field_19_A.Method_79_a(P_0 / 10);
				}
			});
			Field_31_A = await Task.Run(delegate
			{
				using PowerShellScanner powerShellScanner = new PowerShellScanner(Field_61_A);
				return powerShellScanner.Method_10_A(Field_8_A, Field_9_a, true, "", "", Field_60_A, Field_35_A.Token);
			});
			Field_19_A.Method_79_a(100);
			while (!Field_19_A.Method_81_D())
			{
				await Task.Delay(32, Field_35_A.Token);
			}
			await Task.Delay(180, Field_35_A.Token);
			Field_19_A.Method_80_c();
			List<string[]> list = Field_31_A.Field_2_a.FindAll((string[] P_0) => P_0[0] == "Partial" || P_0[0] == "Unavailable");
			int count = list.Count;
			List<string> list2 = new List<string>();
			foreach (string[] item2 in list)
			{
				string item = item2[1] + " · " + Method_25_A(item2[0]) + " · " + item2[2];
				if (item2[1] == "SRUM")
				{
					list2.Insert(0, item);
				}
				else if (list2.Count < 8)
				{
					list2.Add(item);
				}
			}
			Method_20_A(true);
			Field_13_A.Text = ((count == 0) ? "Проверка завершена" : ("Проверка завершена · ограничения источников: " + count));
			if (list.Exists((string[] P_0) => P_0[1] == "SRUM" && P_0[0] == "Unavailable"))
			{
				Field_13_A.Text += " · SRUM недоступен";
			}
			Field_15_A.SetToolTip(Field_13_A, string.Join(Environment.NewLine, list2));
			Method_27_a();
		}
		catch (Exception ex)
		{
			Method_20_A(false);
			Field_13_A.Text = (Field_35_A.IsCancellationRequested ? "Проверка остановлена" : ("Ошибка проверки · " + ex.GetBaseException().Message));
		}
		finally
		{
			Field_32_A = false;
			Field_35_A.Dispose();
			if (Field_33_a)
			{
				Close();
			}
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (Field_32_A && e.CloseReason == CloseReason.UserClosing)
		{
			e.Cancel = true;
			Field_33_a = true;
			Field_35_A.Cancel();
		}
		base.OnFormClosing(e);
	}

	protected override void Dispose(bool q0c4)
	{
		if (q0c4)
		{
			Field_15_A.Dispose();
		}
		base.Dispose(q0c4);
	}

	[CompilerGenerated]
	private async void Method_33_A(object P_0, EventArgs P_1)
	{
		if (Field_34_B)
		{
			Method_20_A(false);
		}
		else
		{
			await Method_30_B();
		}
	}

	[CompilerGenerated]
	private void Method_34_a(object P_0, EventArgs P_1)
	{
		Field_35_A.Cancel();
		Field_11_a.Enabled = false;
		Field_13_A.Text = "Остановка…";
	}

	[CompilerGenerated]
	private void Method_35_A(object P_0, LinkLabelLinkClickedEventArgs P_1)
	{
		if (Field_16_B == null)
		{
			return;
		}
		try
		{
			ToolkitExtractor.Method_121_A(Field_16_B);
			if (!Directory.Exists(Field_16_B))
			{
				throw new IOException("Папка Tools недоступна.");
			}
			Process.Start(new ProcessStartInfo(Field_16_B)
			{
				UseShellExecute = true
			});
		}
		catch (IOException ex)
		{
			Field_13_A.Text = ex.Message;
		}
		catch (UnauthorizedAccessException ex2)
		{
			Field_13_A.Text = ex2.Message;
		}
		catch (Win32Exception ex3)
		{
			Field_13_A.Text = ex3.Message;
		}
	}

	[CompilerGenerated]
	private List<string[]> Method_36_b()
	{
		return Field_21_A;
	}

	[CompilerGenerated]
	private List<string[]> Method_37_C()
	{
		return Field_22_a;
	}

	[CompilerGenerated]
	private void Method_38_B(object P_0, EventArgs P_1)
	{
		Method_22_A();
	}
}
