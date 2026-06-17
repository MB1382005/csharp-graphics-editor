using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace Project
{
    public class ShapeOrder
    {
        public string Type;
        public int Index;

        public ShapeOrder(string type, int index)
        {
            Type = type;
            Index = index;
        }
    }

    public class AdvImg
    {
        public Rectangle Dest = new Rectangle();
        public Rectangle Src = new Rectangle();
        public Bitmap img;

        public void drawmyimg(Graphics g)
        {
            g.DrawImage(img, Dest, Src, GraphicsUnit.Pixel);
        }
    }

    public partial class Form1 : Form
    {
        Bitmap off;
        bool showHelp = false;
        public List<Line> lines = new List<Line>();
        public List<circle> circles = new List<circle>();
        public List<BezierCurve> curves = new List<BezierCurve>();
        public List<ShapeOrder> drawOrder = new List<ShapeOrder>();

        Timer T = new Timer();
        int ncurve = -1;
        int ncp = -1;
        AdvImg background = new AdvImg();

        int scrollX = 0;

        PointF CurrentPoint = new PointF();

        Keys Last;

        Transformation trans = new Transformation();
        TransformationCurve transCurve = new TransformationCurve();

        int drawingMode = 0;

        BezierCurve currentCurve = null;

        bool gotoend = false;

        Car car;

        int groundY = 800;

        public Form1()
        {
            InitializeComponent();

            this.Paint += Form1_Paint;
            this.Load += Form1_Load;
            this.KeyDown += Form1_KeyDown;
            MouseClick += Form1_MouseClick;
            T.Tick += T_Tick;
            T.Interval = 16;
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
            T.Start();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < curves.Count; i++)
            {
                int idx = curves[i].isCtrlPoint(e.X + scrollX, e.Y);

                if (idx == 1 || idx == 2)
                {
                    if (idx == 2)
                    {
                        CurrentPoint.X = curves[i].ControlPoints[2].X;
                        CurrentPoint.Y = curves[i].ControlPoints[2].Y;
                    }
                    ncurve = i;
                    ncp = idx;
                    break;
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (ncurve == -1)
                return;

            if (ncp == 1)
            {
                int newY = e.Y;

                if (newY < 0)
                {
                    newY = 0;

                }

                if (newY > groundY)
                    newY = groundY;

                curves[ncurve].ModifyCtrlPoint(1, e.X + scrollX, newY);
            }
            else if (ncp == 2)
            {
                int p0x = curves[ncurve].ControlPoints[0].X + 50;

                int newX = e.X + scrollX;

                if (newX < p0x)
                    newX = p0x;

                int oldY = curves[ncurve].ControlPoints[2].Y;

                curves[ncurve].ModifyCtrlPoint(2, newX, oldY);

                CurrentPoint.X = newX;
                CurrentPoint.Y = oldY;
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            ncurve = -1;
            ncp = -1;
        }

        void AutoScroll()
        {
            int margin = 500;

            if (gotoend && car != null && car.IsRunning)
            {
                float screenX = car.Position.X - scrollX;

                if (screenX > ClientSize.Width - margin)
                {
                    int target = (int)(car.Position.X - (ClientSize.Width - margin));
                    scrollX += (target - scrollX) / 10;
                }
            }
        }

        void AutoScrollToDrawing()
        {
            int margin = 500;

            if (CurrentPoint.X - scrollX > ClientSize.Width - margin)
            {
                scrollX = (int)(CurrentPoint.X - ClientSize.Width + margin);
            }

            if (scrollX < 0)
            {
                scrollX = 0;
            }
        }

        void Len(int dir)
        {
            if (Last == Keys.L && lines.Count > 0)
            {
                int idx = lines.Count - 1;
                lines[idx].Resize(dir);
                CurrentPoint.X = lines[idx].Xend;
                CurrentPoint.Y = lines[idx].Yend;
            }

            if (Last == Keys.O && circles.Count > 0)
            {
                int idx = circles.Count - 1;

                int oldRad = circles[idx].Rad;
                int oldYC = circles[idx].YC;

                if (circles[idx].Resize(dir))
                {
                    bool overlap = false;

                    for (int i = 0; i < circles.Count; i++)
                    {
                        if (i == idx)
                        {
                            continue;
                        }
                        if (circles[idx].Intersects(circles[i]))
                        {
                            overlap = true;
                            break;
                        }
                    }

                    if (!overlap)
                    {
                        for (int i = 0; i < curves.Count; i++)
                        {
                            for (float t = 0f; t <= 1f; t += 0.01f)
                            {
                                PointF pt = curves[i].CalcCurvePointAtTime(t);
                                float dx = pt.X - circles[idx].XC;
                                float dy = pt.Y - circles[idx].YC;
                                if (dx * dx + dy * dy < circles[idx].Rad * circles[idx].Rad)
                                {
                                    overlap = true;
                                    break;
                                }
                            }
                            if (overlap) break;
                        }
                    }

                    if (overlap)
                    {
                        circles[idx].Rad = oldRad;
                        circles[idx].YC = oldYC;
                    }
                    else
                    {
                        CurrentPoint.X = circles[idx].Org_X +
                            (circles[idx].Rad / 2);
                        CurrentPoint.Y = circles[idx].Org_Y;
                    }
                }
            }
        }

        void Rot_line(int dir)
        {
            if (Last == Keys.L && lines.Count > 0)
            {
                int idx = lines.Count - 1;

                lines[idx].Rotate(0.05f * dir, trans, groundY, 0);
                CurrentPoint.X = lines[idx].Xend;
                CurrentPoint.Y = lines[idx].Yend;
            }
        }

        void Rot_Curve(int dir)
        {
            if (Last != Keys.B || curves.Count == 0)
                return;

            int idx = curves.Count - 1;

            float angle = 0.05f * dir;

            float N = curves[idx].Tang + angle;

            if (N > 1.5f)
            {
                return;
            }
            if (N < -1.5f)
            {
                return;
            }

            BezierCurve tempCurve = transCurve.Rotate(curves[idx], curves[idx].ControlPoints[0].X,
                curves[idx].ControlPoints[0].Y, angle);

            for (int i = 0; i < tempCurve.ControlPoints.Count; i++)
            {
                Point p = tempCurve.ControlPoints[i];
                if (p.X < 0)
                {
                    return;
                }
                if (p.Y < 0)
                {
                    return;
                }
                if (p.Y > groundY)
                {
                    return;
                }
            }

            curves[idx] = tempCurve;
            curves[idx].Tang = N;

            CurrentPoint.X = curves[idx].ControlPoints[2].X;
            CurrentPoint.Y = curves[idx].ControlPoints[2].Y;
        }

        void Bdrawline(PointF P)
        {
            Line line = new Line();

            line.Xst = P.X;
            line.Yst = P.Y;
            line.Xend = P.X + 50;
            line.Yend = P.Y;
            line.P = new Pen(Color.Black, 5);
            line.calc();

            lines.Add(line);
            drawOrder.Add(new ShapeOrder("Line", lines.Count - 1));

            CurrentPoint.X = line.Xend;
            CurrentPoint.Y = line.Yend;
        }

        void drawcircle()
        {
            if (drawOrder.Count > 0 && drawOrder[drawOrder.Count - 1].Type == "Curve")
            {
                Bdrawline(CurrentPoint);
            }
            else if (Last == Keys.O && circles.Count > 0)
            {
                circle Ptr = circles[circles.Count - 1];
                CurrentPoint.X = Ptr.Org_X + (Ptr.Rad / 2) - 5;
                CurrentPoint.Y = Ptr.Org_Y;
            }

            circle Cir = new circle();
            Cir = Cir.Create(CurrentPoint.X, CurrentPoint.Y);

            if (Cir.YC - Cir.Rad < 0)
            {
                MessageBox.Show("Circle out of bounds!");
                return;
            }

            for (int i = 0; i < circles.Count; i++)
            {
                if (Cir.Intersects(circles[i]))
                {
                    MessageBox.Show("Circle Overlap!");
                    return;
                }
            }

            circles.Add(Cir);
            Circle_line();
            drawOrder.Add(new ShapeOrder("Circle", circles.Count - 1));

            CurrentPoint.X = Cir.Org_X + (Cir.Rad / 2) - 5;
            CurrentPoint.Y = Cir.Org_Y;
        }

        void Circle_line()
        {
            if (drawOrder.Count == 0)
            {
                return;
            }

            ShapeOrder last = drawOrder[drawOrder.Count - 1];

            PointF endPt;

            if (last.Type == "Circle")
            {
                circle prev = circles[last.Index];
                endPt = new PointF(prev.Org_X, prev.Org_Y);
            }
            else if (last.Type == "Line")
            {
                Line prev = lines[last.Index];
                endPt = new PointF(prev.Xend, prev.Yend);
            }
            else if (last.Type == "Curve")
            {
                BezierCurve prev = curves[last.Index];
                Point lp = prev.ControlPoints[prev.ControlPoints.Count - 1];
                endPt = new PointF(lp.X, lp.Y);
            }
            else
            {
                return;
            }

            circle newCirc = circles[circles.Count - 1];

            float distX = Math.Abs(endPt.X - newCirc.Org_X);
            float distY = Math.Abs(endPt.Y - newCirc.Org_Y);
            if (distX < 5 && distY < 5)
                return;

            Line L = new Line();
            L.Xst = endPt.X;
            L.Yst = endPt.Y;
            L.Xend = newCirc.Org_X;
            L.Yend = newCirc.Org_Y;
            L.P = new Pen(Color.Black, 5);
            L.calc();

            lines.Add(L);
            drawOrder.Add(new ShapeOrder("Line", lines.Count - 1));
        }

        void DrawBezier()
        {
            BezierCurve curve = new BezierCurve();

            Point p1 = new Point(
                (int)CurrentPoint.X,
                (int)CurrentPoint.Y);

            Point p3 = new Point(
                (int)CurrentPoint.X + 500,
                (int)CurrentPoint.Y);

            Point p2 = new Point(
                (p1.X + p3.X) / 2,
                p1.Y - 200);

            curve.SetControlPoint(p1);
            curve.SetControlPoint(p2);
            curve.SetControlPoint(p3);

            curves.Add(curve);
            drawOrder.Add(new ShapeOrder("Curve", curves.Count - 1));

            CurrentPoint.X = p3.X;
            CurrentPoint.Y = p3.Y;
        }

        void ResetAll()
        {
            lines.Clear();
            circles.Clear();
            curves.Clear();
            drawOrder.Clear();
            car = null;
            gotoend = false;

            CurrentPoint.X = 20;
            CurrentPoint.Y = 600;

            scrollX = 0;
            Last = Keys.None;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.H)
            {
                showHelp = !showHelp;
                return;
            }

            if (gotoend)
            {
                if (e.KeyCode == Keys.S)
                {
                    car.Speed += 0.1f;
                }
                if (e.KeyCode == Keys.D)
                {
                    if (car.Speed - 0.1f > 0)
                        car.Speed -= 0.1f;
                }
                return; 
            }


            if (e.KeyCode == Keys.Space)
            {
                ResetAll();
            }

            if (e.KeyCode == Keys.L)
            {
                Bdrawline(CurrentPoint);
                Last = e.KeyCode;
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.O)
            {
                drawcircle();
                Last = e.KeyCode;
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.B)
            {
                DrawBezier();
                Last = e.KeyCode;
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.Right)
            {
                Len(1);
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.Left)
            {
                Len(-1);
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.Up)
            {
                Rot_line(-1);
                Rot_Curve(-1);
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.Down)
            {
                Rot_line(1);
                Rot_Curve(1);
                AutoScrollToDrawing();
            }
            if (e.KeyCode == Keys.F5)
            {
                gotoend = true;
                scrollX = 0;
                car = new Car(lines, circles, curves, drawOrder);
                car.Speed = 2f;
                car.Start();
            }
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            DrawDubb(this.CreateGraphics());
        }

        void T_Tick(object sender, EventArgs e)
        {
            if (gotoend && car != null)
            {
                car.Update();

                if (!car.IsRunning)
                {
                    gotoend = false;
                }
            }

            AutoScroll();
            if (car != null)
            {
                Text = car.Speed.ToString();
            }

            DrawDubb(this.CreateGraphics());
        }

        void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDubb(e.Graphics);
        }

        void Form1_Load(object sender, EventArgs e)
        {
            off = new Bitmap(ClientSize.Width, ClientSize.Height);

            background.img = new Bitmap("bimg.png");

            background.Dest = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            background.Src = new Rectangle(0, 0, background.img.Width, background.img.Height);

            CurrentPoint.X = 20;
            CurrentPoint.Y = 600;
        }

        void DrawScene(Graphics g)
        {
            g.Clear(Color.SkyBlue);
            int bgW = background.img.Width;
            int bgH = background.img.Height;

            int ofX = scrollX % bgW;
            if (ofX < 0) ofX += bgW;

            for (int x = -ofX; x < ClientSize.Width; x += bgW)
            {
                g.DrawImage(background.img, x, 0);
            }

            if (showHelp)
            {
                DrawLegend(g);
            }
            else
            {
                Font hintFont = new Font("Arial", 11, FontStyle.Italic);
                g.DrawString("For Help Press H ! ", hintFont, Brushes.DarkRed, 10, 10);
            }

            for (int i = 0; i < lines.Count; i++)
            {
                lines[i].DrawLine(g, scrollX, 0);
            }

            for (int c = 0; c < circles.Count; c++)
            {
                circles[c].Drawcircle(g, scrollX, 0);
            }

            for (int i = 0; i < curves.Count; i++)
            {
                curves[i].DrawCurveWithOffset(g, -scrollX, 0);
            }

            if (drawingMode == 1 && currentCurve != null)
            {
                currentCurve.DrawCurveWithOffset(g, -scrollX, 0);
            }

            if (car != null)
            {
                car.Draw(g, scrollX);
            }

            if (!gotoend)
            {
                g.FillEllipse(
                    Brushes.Orange,
                    CurrentPoint.X - scrollX - 6,
                    CurrentPoint.Y - 6,
                    12,
                    12);
            }
        }

        void DrawLegend(Graphics g)
        {
            string[] lines_text = new string[]
            {
                "Controls:",
                "L  - Draw Line",
                "B  - Draw Curve",
                "O  - Draw Circle",
                "← → - Resize",
                "↑ ↓ - Rotate",
                "S  - Speed Up",
                "D  - Speed Down",
                "F5 - Start/Stop Simulation",
                "Space - Reset"
            };

            int x = 10;
            int y = 10;
            int padding = 8;
            int lineHeight = 22;
            int boxWidth = 200;
            int boxHeight = lines_text.Length * lineHeight + padding * 2;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                g.FillRectangle(bg, x, y, boxWidth, boxHeight);

            g.DrawRectangle(new Pen(Color.White, 1), x, y, boxWidth, boxHeight);

            Font f = new Font("Arial", 10, FontStyle.Regular);
            for (int i = 0; i < lines_text.Length; i++)
            {
                Color color = i == 0 ? Color.Yellow : Color.White;
                g.DrawString(lines_text[i], f, new SolidBrush(color),
                    x + padding, y + padding + i * lineHeight);
            }
        }

        void DrawDubb(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off);
            DrawScene(g2);
            g.DrawImage(off, 0, 0);
        }
    }
}