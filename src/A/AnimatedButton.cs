using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace A;

internal sealed class AnimatedButton : Control
{
	internal enum NestedType_23_A
	{
		Field_90_A,
		Field_91_a,
		Field_92_B,
		Field_93_b
	}

	private readonly Timer Field_84_A = new Timer
	{
		Interval = 16
	};

	private bool Field_85_A;

	private bool Field_86_a;

	private float Field_87_A;

	[CompilerGenerated]
	private NestedType_23_A Field_88_A;

	[SpecialName]
	[CompilerGenerated]
	public NestedType_23_A Method_95_A()
	{
		return Field_88_A;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Method_96_A(NestedType_23_A P_0)
	{
		Field_88_A = P_0;
	}

	public AnimatedButton(NestedType_23_A P_0)
	{
		Method_96_A(P_0);
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.StandardClick | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.StandardDoubleClick, value: false);
		base.AccessibleRole = AccessibleRole.PushButton;
		base.TabStop = true;
		Cursor = Cursors.Hand;
		Field_84_A.Tick += delegate
		{
			float num = (Field_85_A ? 1f : 0f);
			Field_87_A += (num - Field_87_A) * 0.32f;
			if (Math.Abs(num - Field_87_A) < 0.02f)
			{
				Field_87_A = num;
				Field_84_A.Stop();
			}
			Invalidate();
		};
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		base.OnMouseEnter(e);
		Field_85_A = true;
		Field_84_A.Start();
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		Field_85_A = false;
		Field_86_a = false;
		Field_84_A.Start();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButtons.Left)
		{
			Focus();
			Field_86_a = true;
			Invalidate();
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		Field_86_a = false;
		Invalidate();
		base.OnMouseUp(e);
	}

	protected override bool IsInputKey(Keys keyData)
	{
		if (keyData != Keys.Return && keyData != Keys.Space)
		{
			return base.IsInputKey(keyData);
		}
		return true;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		if (e.KeyData == Keys.Space || e.KeyData == Keys.Return)
		{
			Field_86_a = true;
			e.Handled = true;
			Invalidate();
		}
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		base.OnKeyUp(e);
		if (e.KeyData == Keys.Space || e.KeyData == Keys.Return)
		{
			bool num = Field_86_a && Focused && base.Enabled;
			Field_86_a = false;
			e.Handled = true;
			Invalidate();
			if (num)
			{
				OnClick(EventArgs.Empty);
			}
		}
	}

	protected override void OnTextChanged(EventArgs e)
	{
		base.OnTextChanged(e);
		base.AccessibleName = Text;
		Invalidate();
	}

	protected override void OnGotFocus(EventArgs e)
	{
		base.OnGotFocus(e);
		Invalidate();
	}

	protected override void OnLostFocus(EventArgs e)
	{
		Field_86_a = false;
		base.OnLostFocus(e);
		Invalidate();
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);
		if (!base.Visible && Field_84_A != null)
		{
			Field_84_A.Stop();
			Field_86_a = (Field_85_A = false);
			Field_87_A = 0f;
		}
	}

	internal static GraphicsPath Method_109_A(RectangleF P_0, float P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		float num = Math.Min(2f * P_1, Math.Min(P_0.Width, P_0.Height));
		graphicsPath.AddArc(P_0.Left, P_0.Top, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Top, num, num, 270f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(P_0.Left, P_0.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		if (base.Parent is DecorativePanel styledControls)
		{
			styledControls.Method_84_A(e.Graphics, base.Location);
		}
		else
		{
			e.Graphics.Clear((base.Parent != null) ? base.Parent.BackColor : BackColor);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		if (base.Width < 16 || base.Height < 16)
		{
			return;
		}
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		bool flag = Method_95_A() == NestedType_23_A.Field_90_A || Method_95_A() == NestedType_23_A.Field_93_b;
		bool flag2 = Method_95_A() == NestedType_23_A.Field_91_a;
		float num = (float)base.Height / (flag2 ? 58f : ((Method_95_A() == NestedType_23_A.Field_90_A) ? 64f : 46f));
		RectangleF rectangleF = new RectangleF(5f, 3f, base.Width - 11, base.Height - 11);
		float num2 = Math.Min(rectangleF.Height * 0.37f, 16f * num);
		int num3 = (int)(Field_87_A * 23f);
		using (GraphicsPath path = Method_109_A(rectangleF, num2))
		{
			if (flag)
			{
				int num4 = (Field_86_a ? 15 : (30 + num3));
				using LinearGradientBrush brush = new LinearGradientBrush(rectangleF, Color.FromArgb(num4 + 13, num4 + 12, num4 + 13), Color.FromArgb(num4, num4, num4 + 1), 90f);
				graphics.FillPath(brush, path);
			}
			else
			{
				int num5 = (Field_86_a ? 235 : (255 - num3 / 4));
				using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(230, num5, num5, num5)))
				{
					graphics.FillPath(brush2, path);
				}
				using Pen pen = new Pen(Color.FromArgb(39 + num3 * 3, 83, 75, 67));
				graphics.DrawPath(pen, path);
			}
			if (Focused && ShowFocusCues)
			{
				using GraphicsPath path2 = Method_109_A(RectangleF.Inflate(rectangleF, 2.5f, 2.5f), num2 + 2.5f);
				using Pen pen2 = new Pen(Color.FromArgb(87, 87, 91), 1.5f);
				graphics.DrawPath(pen2, path2);
			}
		}
		Color color = (flag ? Color.White : Color.FromArgb(44, 43, 46));
		if (!base.Enabled)
		{
			color = Color.Gray;
		}
		float y = rectangleF.Top + rectangleF.Height / 2f;
		float emSize = Math.Max(12f, (float)((Method_95_A() == NestedType_23_A.Field_90_A) ? 17 : 15) * num);
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		using Font font = new Font("Segoe UI Semibold", emSize, FontStyle.Regular, GraphicsUnit.Pixel);
		using SolidBrush brush3 = new SolidBrush(color);
		using StringFormat stringFormat = StringFormat.GenericTypographic;
		stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Alignment = StringAlignment.Center;
		graphics.DrawString(Text, font, brush3, new PointF(rectangleF.Left + rectangleF.Width / 2f, y), stringFormat);
	}

	protected override void Dispose(bool q0c4)
	{
		if (q0c4)
		{
			Field_84_A.Dispose();
		}
		base.Dispose(q0c4);
	}

	[CompilerGenerated]
	private void Method_113_A(object P_0, EventArgs P_1)
	{
		float num = (Field_85_A ? 1f : 0f);
		Field_87_A += (num - Field_87_A) * 0.32f;
		if (Math.Abs(num - Field_87_A) < 0.02f)
		{
			Field_87_A = num;
			Field_84_A.Stop();
		}
		Invalidate();
	}
}
