using System;
using System.Drawing;

namespace Project
{
    public class Line
    {
        public float Xst, Yst;
        public Pen P;
        public float Xend, Yend;
        float dy, dx, m;
        public float cx, cy;
        public int speed = 10; public PointF ptS;
        public PointF ptE;
        public float Tang = 0;

        public void DrawLine(Graphics g, int camX, int camY)
        {
            g.DrawLine(P, Xst - camX, Yst - camY, Xend - camX, Yend - camY);
        }

        public void Resize(int dir)
        {
            float newLen = Xend + 10 * dir;
            if (newLen - Xst < 20)
            {
                return;
            }
            if (newLen - Xst > 500)
            {
                return;
            }
            if (newLen < 0)
            {
                return;
            }
            Xend = newLen;
            calc();
        }

        public void Rotate(float angle, Transformation trans, float groundY, float camY)
        {
            float N = Tang + angle;
            if (N > 1.5f)
            {
                return;
            }
            if (N < -1.5f)
            {
                return;
            }

            Line tempLine = new Line();

            tempLine.ptS = new PointF(ptS.X, ptS.Y);
            tempLine.ptE = new PointF(ptE.X, ptE.Y);



            tempLine = trans.Rotate(tempLine, Xst, Yst, angle);
            if (tempLine.ptE.Y < 0)
            {
                return;
            }

            if (tempLine.ptS.Y < 0)
            {
                return;
            }
            if (tempLine.ptE.X < 0)
            {
                return;
            }
            if (tempLine.ptE.Y > groundY + camY)
            {
                return;
            }
            if (tempLine.ptS.X < 0)
            {
                return;
            }
            if (tempLine.ptS.Y > groundY + camY)
            {
                return;
            }

            Tang = N;

            Line rotated = trans.Rotate(this, Xst, Yst, angle);
            ptS = rotated.ptS;
            ptE = rotated.ptE;

            Xst = ptS.X;
            Yst = ptS.Y;
            Xend = ptE.X;
            Yend = ptE.Y;

            calc();
        }

        public void calc()
        {
            dy = Yend - Yst;
            dx = Xend - Xst;
            m = dy / dx;
            cx = Xst;
            cy = Yst;

            ptS.X = Xst;
            ptS.Y = Yst;
            ptE.X = Xend;
            ptE.Y = Yend;
        }

        public bool CalcNextPoint()
        {
            if (Math.Abs(dx) > Math.Abs(dy))
            {
                if (Xst < Xend)
                {
                    cx += speed;
                    cy += m * speed;
                    if (speed > 0)
                    {
                        if (cx >= Xend) return false;
                    }
                    else
                    {
                        if (cx <= Xst) return false;
                    }
                }
                else
                {
                    cx -= speed;
                    cy -= m * speed;
                    if (speed > 0)
                    {
                        if (cx <= Xend) return false;
                    }
                    else
                    {
                        if (cx >= Xst) return false;
                    }
                }
            }
            else
            {
                if (Yst < Yend)
                {
                    cy += speed;
                    cx += 1 / m * speed;
                    if (speed > 0)
                    {
                        if (cy >= Yend) return false;
                    }
                    else
                    {
                        if (cy <= Yst) return false;
                    }
                }
                else
                {
                    cy -= speed;
                    cx -= 1 / m * speed;
                    if (speed > 0)
                    {
                        if (cy <= Yend) return false;
                    }
                    else
                    {
                        if (cy >= Yst) return false;
                    }
                }
            }
            return true;
        }
    }
}