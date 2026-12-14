using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace A;

internal sealed class DecorativePanel : Control
{
	private static readonly Color Field_75_A = Color.FromArgb(34, 33, 35);

	private readonly Timer Field_76_A = new Timer
	{
		Interval = 25
	};

	private readonly Bitmap Field_77_A;

	private Bitmap Field_78_a;

	private bool Field_79_A;

	private double Field_80_A;

	private int Field_81_A;

	private string Field_82_A;

	[CompilerGenerated]
	private Image Field_83_A;

	[SpecialName]
	[CompilerGenerated]
	public Image Method_70_A()
	{
		return Field_83_A;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Method_71_A(Image P_0)
	{
		Field_83_A = P_0;
	}

	[SpecialName]
	public int Method_72_a()
	{
		return base.Width / 4;
	}

	[SpecialName]
	public int Method_73_B()
	{
		return base.Height / 2 - Method_75_A(16);
	}

	[SpecialName]
	public int Method_74_b()
	{
		return Method_75_A(320);
	}

	public int Method_75_A(int P_0)
	{
		float num = Math.Max(0.76f, Math.Min(1.25f, Math.Min((float)base.Width / 775f, (float)base.Height / 600f)));
		return (int)Math.Round((float)P_0 * num);
	}

	public DecorativePanel()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		using (Stream stream = typeof(DecorativePanel).Assembly.GetManifestResourceStream("kittens.png"))
		{
			using Image image = Image.FromStream(stream);
			Field_77_A = new Bitmap(300, 200, PixelFormat.Format32bppPArgb);
			using Graphics graphics = Graphics.FromImage(Field_77_A);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(image, new Rectangle(Point.Empty, Field_77_A.Size));
		}
		Field_76_A.Tick += delegate
		{
			double num = (double)Field_81_A - Field_80_A;
			Field_80_A = ((num < 0.24) ? ((double)Field_81_A) : (Field_80_A + num * 0.18));
			if (Field_80_A == (double)Field_81_A)
			{
				Field_76_A.Stop();
			}
			Invalidate(new Rectangle(Method_72_a() - Method_74_b() / 2, Method_73_B() - Method_75_A(33), Method_74_b(), Method_75_A(90)));
		};
	}

	public void Method_77_C()
	{
		Method_80_c();
		Field_79_A = true;
		Invalidate();
	}

	public void Method_78_A(string P_0)
	{
		Method_80_c();
		Field_82_A = P_0;
		Invalidate();
	}

	public void Method_79_a(int P_0)
	{
		if (Field_79_A && P_0 > Field_81_A)
		{
			Field_81_A = Math.Min(100, P_0);
			Field_76_A.Start();
		}
	}

	public void Method_80_c()
	{
		Field_76_A.Stop();
		Field_79_A = false;
		Field_81_A = 0;
		Field_80_A = 0.0;
		Field_82_A = null;
		Invalidate();
	}

	[SpecialName]
	public bool Method_81_D()
	{
		return Field_80_A >= 100.0;
	}

	protected override void OnSizeChanged(EventArgs e)
	{
		if (Field_78_a != null)
		{
			Field_78_a.Dispose();
			Field_78_a = null;
		}
		base.OnSizeChanged(e);
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		Method_84_A(e.Graphics, Point.Empty);
	}

	internal void Method_84_A(Graphics P_0, Point P_1)
	{
		if (base.Width < 2 || base.Height < 2)
		{
			P_0.Clear(Color.White);
			return;
		}
		if (Field_78_a == null)
		{
			Field_78_a = new Bitmap(base.Width, base.Height, PixelFormat.Format32bppPArgb);
			using Graphics graphics = Graphics.FromImage(Field_78_a);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			Method_85_A(graphics);
			Method_86_a(graphics);
			Method_89_B(graphics);
		}
		P_0.DrawImageUnscaled(Field_78_a, -P_1.X, -P_1.Y);
	}

	private void Method_85_A(Graphics P_0)
	{
		P_0.Clear(Color.White);
		int num = Math.Min(base.Width, (int)(2.1 * (double)base.Height));
		int num2 = num * 2 / 3;
		Rectangle rectangle = new Rectangle(base.Width - num, (base.Height - num2) / 2, num, num2);
		P_0.InterpolationMode = InterpolationMode.HighQualityBicubic;
		P_0.PixelOffsetMode = PixelOffsetMode.Half;
		using (ImageAttributes imageAttributes = new ImageAttributes())
		{
			imageAttributes.SetWrapMode(WrapMode.TileFlipXY);
			P_0.DrawImage(Field_77_A, rectangle, 0, 0, Field_77_A.Width, Field_77_A.Height, GraphicsUnit.Pixel, imageAttributes);
		}
		using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.White, Color.Transparent, 0f))
		{
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Positions = new float[4] { 0f, 0.29f, 0.58f, 1f },
				Colors = new Color[4]
				{
					Color.White,
					Color.FromArgb(195, Color.White),
					Color.FromArgb(43, Color.White),
					Color.FromArgb(36, Color.White)
				}
			};
			P_0.FillRectangle(linearGradientBrush, rectangle);
		}
		using (LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rectangle, Color.White, Color.Transparent, 90f))
		{
			linearGradientBrush2.InterpolationColors = new ColorBlend
			{
				Positions = new float[4] { 0f, 0.24f, 0.67f, 1f },
				Colors = new Color[4]
				{
					Color.White,
					Color.FromArgb(0, Color.White),
					Color.FromArgb(0, Color.White),
					Color.White
				}
			};
			P_0.FillRectangle(linearGradientBrush2, rectangle);
		}
		P_0.PixelOffsetMode = PixelOffsetMode.Default;
	}

	private void Method_86_a(Graphics P_0)
	{
		int num = Method_73_B() - Method_75_A(174);
		int num2 = Method_75_A(40);
		Rectangle rect = new Rectangle(Method_72_a() - num2, num - num2, num2 * 2, num2 * 2);
		if (Method_70_A() != null)
		{
			for (int num3 = 9; num3 > 0; num3--)
			{
				Rectangle rect2 = Rectangle.Inflate(rect, num3, num3);
				rect2.Offset(0, 3);
				using SolidBrush brush = new SolidBrush(Color.FromArgb(2 + (9 - num3), 86, 66, 49));
				P_0.FillEllipse(brush, rect2);
			}
			P_0.FillEllipse(Brushes.White, Rectangle.Inflate(rect, 4, 4));
			P_0.InterpolationMode = InterpolationMode.HighQualityBicubic;
			using TextureBrush textureBrush = new TextureBrush(Method_70_A(), WrapMode.Clamp);
			textureBrush.TranslateTransform(rect.Left, rect.Top);
			textureBrush.ScaleTransform((float)rect.Width / (float)Method_70_A().Width, (float)rect.Height / (float)Method_70_A().Height);
			P_0.FillEllipse(textureBrush, rect);
		}
		Method_90_A(P_0, "Frodescence Checker", Method_73_B() - Method_75_A(103), 28, FontStyle.Bold);
	}

	private static void Method_87_A(Graphics P_0, Brush P_1, float P_2, float P_3, float P_4)
	{
		float num = P_4 * 0.26f;
		P_0.FillPolygon(P_1, new PointF[8]
		{
			new PointF(P_2, P_3 - P_4),
			new PointF(P_2 + num, P_3 - num),
			new PointF(P_2 + P_4 * 0.79f, P_3),
			new PointF(P_2 + num, P_3 + num),
			new PointF(P_2, P_3 + P_4),
			new PointF(P_2 - num, P_3 + num),
			new PointF(P_2 - P_4 * 0.79f, P_3),
			new PointF(P_2 - num, P_3 - num)
		});
	}

	private static void Method_88_A(Graphics P_0, float P_1, float P_2, float P_3)
	{
		GraphicsState gstate = P_0.Save();
		try
		{
			P_0.TranslateTransform(P_1, P_2);
			P_0.ScaleTransform(P_3, P_3);
			using GraphicsPath graphicsPath = new GraphicsPath();
			using Pen pen = new Pen(Field_75_A, 1.65f);
			using Pen pen2 = new Pen(Field_75_A, 1.25f);
			using SolidBrush solidBrush = new SolidBrush(Field_75_A);
			using SolidBrush brush = new SolidBrush(Color.FromArgb(218, 207, 204));
			pen.LineJoin = LineJoin.Round;
			LineCap startCap = (pen2.EndCap = LineCap.Round);
			pen2.StartCap = startCap;
			graphicsPath.StartFigure();
			graphicsPath.AddBezier(10f, 18f, 5f, 11f, 5f, 4f, 8.5f, 3.8f);
			graphicsPath.AddBezier(8.5f, 3.8f, 12f, 3f, 15.2f, 10f, 16.3f, 15.2f);
			graphicsPath.AddBezier(16.3f, 15.2f, 18.3f, 14.7f, 21.2f, 14.7f, 23.2f, 15.1f);
			graphicsPath.AddBezier(23.2f, 15.1f, 23.5f, 8f, 26.4f, 1.4f, 30f, 2.4f);
			graphicsPath.AddBezier(30f, 2.4f, 33.8f, 3.4f, 31.9f, 12f, 29.3f, 17.4f);
			graphicsPath.AddBezier(29.3f, 17.4f, 34.2f, 20.2f, 36f, 26.1f, 33.4f, 30.6f);
			graphicsPath.AddBezier(33.4f, 30.6f, 28.5f, 38.3f, 11.4f, 38.3f, 6.6f, 30.6f);
			graphicsPath.AddBezier(6.6f, 30.6f, 4.2f, 26.8f, 5.1f, 21.5f, 10f, 18f);
			graphicsPath.CloseFigure();
			P_0.FillPath(Brushes.White, graphicsPath);
			P_0.DrawPath(pen, graphicsPath);
			P_0.FillEllipse(solidBrush, 12.2f, 22.7f, 2.65f, 3.25f);
			P_0.FillEllipse(solidBrush, 25.15f, 22.7f, 2.65f, 3.25f);
			P_0.FillEllipse(brush, 8.8f, 26.4f, 4.9f, 2.5f);
			P_0.FillEllipse(brush, 26.3f, 26.4f, 4.9f, 2.5f);
			P_0.FillEllipse(solidBrush, 18.7f, 25.5f, 2.6f, 1.9f);
			P_0.DrawBezier(pen2, 20f, 26.6f, 20f, 28.7f, 18.8f, 29.4f, 17.4f, 28.1f);
			P_0.DrawBezier(pen2, 20f, 26.6f, 20f, 28.7f, 21.2f, 29.4f, 22.6f, 28.1f);
			Method_87_A(P_0, solidBrush, 36.1f, 12.2f, 3.8f);
			Method_87_A(P_0, solidBrush, 3.4f, 16.2f, 2.4f);
		}
		finally
		{
			P_0.Restore(gstate);
		}
	}

	private void Method_89_B(Graphics P_0)
	{
		float num = Method_73_B() - Method_75_A(62);
		float num2 = Method_75_A(39);
		float num3 = Method_75_A(6);
		using Font font = new Font("Segoe UI", Math.Max(11, Method_75_A(14)), FontStyle.Regular, GraphicsUnit.Pixel);
		using Font font2 = new Font("Segoe UI", Math.Max(13, Method_75_A(16)), FontStyle.Bold, GraphicsUnit.Pixel);
		using SolidBrush brush = new SolidBrush(Color.FromArgb(86, 83, 86));
		using Pen pen = new Pen(Color.FromArgb(80, Field_75_A), 1f);
		using SolidBrush brush2 = new SolidBrush(Field_75_A);
		using StringFormat stringFormat = StringFormat.GenericTypographic;
		stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Alignment = StringAlignment.Near;
		float width = P_0.MeasureString("Автор", font, PointF.Empty, stringFormat).Width;
		float width2 = P_0.MeasureString("Doron_100", font2, PointF.Empty, stringFormat).Width;
		float num4 = num2 + num3 + width + num3 + width2;
		float num5 = (float)Method_72_a() - num4 / 2f;
		float num6 = num + (float)Method_75_A(2);
		float num7 = Method_75_A(30);
		P_0.DrawLine(pen, num5 - num3 - num7, num6, num5 - num3, num6);
		P_0.DrawLine(pen, num5 + num4 + num3 * 2f, num6, num5 + num4 + num3 * 2f + num7, num6);
		Method_88_A(P_0, num5, num - num2 / 2f, num2 / 40f);
		float num8 = num5 + num2 + num3;
		P_0.DrawString("Автор", font, brush, new PointF(num8, num6), stringFormat);
		P_0.DrawString("Doron_100", font2, brush2, new PointF(num8 + width + num3, num6), stringFormat);
	}

	private void Method_90_A(Graphics P_0, string P_1, int P_2, int P_3, FontStyle P_4)
	{
		P_0.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		using Font font = new Font("Segoe UI", Method_75_A(P_3), P_4, GraphicsUnit.Pixel);
		using SolidBrush brush = new SolidBrush(Field_75_A);
		using StringFormat format = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center
		};
		P_0.DrawString(P_1, font, brush, new PointF(Method_72_a(), P_2), format);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		if (!Field_79_A && Field_82_A == null)
		{
			return;
		}
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		int num = Method_74_b() - 12;
		int num2 = Method_72_a() - num / 2;
		if (Field_79_A)
		{
			int num3 = Method_75_A(9);
			RectangleF rectangleF = new RectangleF(num2, (float)Method_73_B() - (float)num3 / 2f, num, num3);
			using (GraphicsPath path = AnimatedButton.Method_109_A(rectangleF, (float)num3 / 2f))
			{
				using SolidBrush brush = new SolidBrush(Color.FromArgb(227, 224, 222));
				graphics.FillPath(brush, path);
			}
			if (Field_80_A > 0.0)
			{
				rectangleF.Width = (float)((double)num * Field_80_A / 100.0);
				using GraphicsPath path2 = AnimatedButton.Method_109_A(rectangleF, (float)num3 / 2f);
				using SolidBrush brush2 = new SolidBrush(Field_75_A);
				graphics.FillPath(brush2, path2);
			}
		}
		string text = (Field_79_A ? ((int)Field_80_A + "%") : ("Комплект " + Field_82_A));
		Method_90_A(graphics, text, Field_79_A ? (Method_73_B() + Method_75_A(31)) : Method_73_B(), 22, FontStyle.Bold);
	}

	protected override void Dispose(bool q0c4)
	{
		if (q0c4)
		{
			Field_76_A.Dispose();
			Field_77_A.Dispose();
			if (Field_78_a != null)
			{
				Field_78_a.Dispose();
			}
		}
		base.Dispose(q0c4);
	}

	[CompilerGenerated]
	private void Method_94_A(object P_0, EventArgs P_1)
	{
		double num = (double)Field_81_A - Field_80_A;
		Field_80_A = ((num < 0.24) ? ((double)Field_81_A) : (Field_80_A + num * 0.18));
		if (Field_80_A == (double)Field_81_A)
		{
			Field_76_A.Stop();
		}
		Invalidate(new Rectangle(Method_72_a() - Method_74_b() / 2, Method_73_B() - Method_75_A(33), Method_74_b(), Method_75_A(90)));
	}
}
