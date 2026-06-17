using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public class BezierCurve
    {
        public List<Point> ControlPoints;
        public float t_inc = 0.001f;
        public float Tang = 0f;
        public Color cl = Color.Red;
        public Color clr1 = Color.Blue;
        public Color ftColor = Color.Black;

        public BezierCurve()
        {
            ControlPoints = new List<Point>();
        }



         private float Factorial(int n)
        {
            float res = 1.0f;
            for (int i = 2; i <= n; i++)
                res *= i;
            return res;
        }

        private float C(int n, int i)
        {
            return Factorial(n) / (Factorial(i) * Factorial(n - i));
        }

        private double Calc_B(float t, int i)
        {
            int n = ControlPoints.Count - 1;
            return C(n, i) *
                   Math.Pow((1 - t), (n - i)) *
                   Math.Pow(t, i);
        }


        public PointF CalcCurvePointAtTime(float t)
        {
            PointF pt = new PointF();
            for (int i = 0; i < ControlPoints.Count; i++)
            {
                float B = (float)Calc_B(t, i);
                pt.X += B * ControlPoints[i].X;
                pt.Y += B * ControlPoints[i].Y;
            }
            return pt;
        }

        private void DrawControlPoints(Graphics g, float offsetX = 0, float offsetY = 0)
        {
            Font Ft = new Font("System", 10);
            for (int i = 0; i < ControlPoints.Count; i++)
            {
                g.FillEllipse(new SolidBrush(clr1),
                    ControlPoints[i].X + offsetX - 5,
                    ControlPoints[i].Y + offsetY - 5, 10, 10);

                g.DrawString("P# " + i, Ft, new SolidBrush(ftColor),
                    ControlPoints[i].X + offsetX - 15,
                    ControlPoints[i].Y + offsetY - 15);
            }
        }

        public int isCtrlPoint(int XMouse, int YMouse)
        {
            for (int i = 0; i < ControlPoints.Count; i++)
            {
                Rectangle rc = new Rectangle(
                    ControlPoints[i].X - 5,
                    ControlPoints[i].Y - 5, 10, 10);

                if (XMouse >= rc.Left && XMouse <= rc.Right &&
                    YMouse >= rc.Top && YMouse <= rc.Bottom)
                    return i;
            }
            return -1;
        }

        public void ModifyCtrlPoint(int i, int XMouse, int YMouse)
        {
            Point p = ControlPoints[i];
            p.X = XMouse;
            p.Y = YMouse;
            ControlPoints[i] = p;
        }

        public void SetControlPoint(Point pt)
        {
            ControlPoints.Add(pt);
        }

        private void DrawCurvePoints(Graphics g, float offsetX = 0, float offsetY = 0)
        {
            if (ControlPoints.Count <= 0) return;

            for (float t = 0.0f; t <= 1.0; t += t_inc)
            {
                PointF curvePoint = CalcCurvePointAtTime(t);
                g.FillEllipse(new SolidBrush(cl),
                    curvePoint.X + offsetX - 2,
                    curvePoint.Y + offsetY - 2,
                    4, 4);
            }
        }

        public void DrawCurveWithOffset(Graphics g, float offsetX, float offsetY)
        {
            DrawControlPoints(g, offsetX, offsetY);
            DrawCurvePoints(g, offsetX, offsetY);
        }
    }
}