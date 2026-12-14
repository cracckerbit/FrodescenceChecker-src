using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace A;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		AppContext.SetSwitch("Switch.System.IO.UseLegacyPathHandling", isEnabled: false);
		AppContext.SetSwitch("Switch.System.IO.BlockLongPaths", isEnabled: false);
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		try
		{
			ResourceIntegrity.Method_2_A();
			string value = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell\\v1.0\\Modules");
			Environment.SetEnvironmentVariable("PSModulePath", value, EnvironmentVariableTarget.Process);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Проверка целостности не пройдена. Работа остановлена.\r\n" + ex.GetBaseException().Message + "\r\nПолучите новый экземпляр чекера у автора.", "Frodescence Checker", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Environment.ExitCode = 2;
			return;
		}
		using Stream stream = typeof(Program).Assembly.GetManifestResourceStream("portrait");
		using Image original = Image.FromStream(stream);
		using Bitmap bitmap = new Bitmap(original);
		using MainForm mainForm = new MainForm(bitmap);
		Application.Run(mainForm);
	}
}
