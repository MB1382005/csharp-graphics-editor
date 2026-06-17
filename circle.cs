using System;
using System.Drawing;

public class circle
{
    public int Rad;
    public int XC;
    public int YC;
    public float thRadian;
    public float st = 270, end = 630;
    public float startAngle = 270;
    public int Org_X;
    public int Org_Y;

    public circle Create(float Org_X, float Org_Y, int R = 100)
    {
        circle c = new circle();
        c.Rad = R;

        c.Org_X = (int)Org_X;
        c.Org_Y = (int)Org_Y;

        c.XC = (int)Org_X;
        c.YC = (int)Org_Y - R;

        float angle = (float)(Math.Atan2(Org_Y - c.YC, Org_X - c.XC) * 180 / Math.PI);

        c.startAngle = angle;
        c.st = angle;
        c.end = angle + 360;
        return c;
    }

    public void Drawcircle(Graphics g, int camX, int camY)
    {
        for (float i = st; i <= end; i += 1.0f)
        {
            PointF p = Getnextpoint(i);
            g.FillEllipse(Brushes.DarkRed, p.X - camX, p.Y - camY, 5, 5);
        }
    }
    public bool InCircle(float x, float y)
    {
        float dx = x - XC;
        float dy = y - YC;
        
        return dx * dx + dy * dy < Rad * Rad;
    }
    public bool Resize(int dir)
    {
        int newRad = Rad + 10 * dir;

        if (newRad < 100)
            return false;

        if (newRad > 300)
            return false;

        int newYC = Org_Y - newRad;

        if (newYC - newRad < 0)
            return false;

        Rad = newRad;

        XC = Org_X;
        YC = newYC;

        return true;
    }
    // d=\sqrt{(x_2-x_1)^2+(y_2-y_1)^2}
public bool Intersects(circle other)
    {
        float dx = XC - other.XC;
        float dy = YC - other.YC;

        float dist =  (float)Math.Sqrt(dx * dx + dy * dy);

        return dist < (Rad + other.Rad);
    }
    public PointF Getnextpoint(float theta)
    {
        PointF p = new PointF();
        thRadian = (float)(theta * Math.PI) / 180;
        p.X = Rad * (float)Math.Cos(thRadian) + XC;
        p.Y = Rad * (float)Math.Sin(thRadian) + YC;
        return p;
    }
}