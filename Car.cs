using Project;
using System;
using System.Collections.Generic;
using System.Drawing;

public class Car
{
    public PointF Position;
    public bool IsRunning = false;

    private string CshapeT = "";
    private int cidx = 0;

    private float circleAngle = 0f;
    private float bezierT = 0f;
    private float bezierSpeed = 0.005f;
    private float circleSpeed = 2f;

    private List<Line> lines;
    private List<circle> circles;
    private List<BezierCurve> curves;
    private List<ShapeOrder> order;

    private int oidx = 0;
    public float Speed = 1f;

    private Bitmap carImage;
    private int carWidth = 80;
    private int carHeight = 60;

    private float rotationAngle = 0f;
    private PointF prevPosition;

    public Car(List<Line> lines, List<circle> circles,List<BezierCurve> curves, List<ShapeOrder> drawOrder)
    {
        this.lines = lines;
        this.circles = circles;
        this.curves = curves;
        this.order = drawOrder;

        carImage = new Bitmap("car.png");
    }

    public void Start()
    {
        oidx = 0;
        IsRunning = true;

        Cshape();

        prevPosition = Position;
    }


    private void Cshape()
    {
        if (oidx >= order.Count)
        {
            IsRunning = false;
            return;
        }

        CshapeT = order[oidx].Type;
        cidx = order[oidx].Index;

        if (CshapeT == "Line")
        {
            Line l = lines[cidx];

            //l.cx = l.Xst;
            //l.cy = l.Yst;

            l.calc();

            Position = new PointF(l.cx, l.cy);
        }
        else if (CshapeT == "Curve")
        {
            Position = curves[cidx].CalcCurvePointAtTime(0f);
        }
        else if (CshapeT == "Circle")
        {
            circleAngle = circles[cidx].startAngle;

            Position = circles[cidx].Getnextpoint(circleAngle);
        }
    }

    public void Update()
    {
        if (!IsRunning)
        {
            return;
        }

        prevPosition = Position;

        bool done = false;

        if (CshapeT == "Line")
        {
            Line l = lines[cidx];

            l.speed = (int)(10 * Speed);

            bool cont = l.CalcNextPoint();

            Position = new PointF(l.cx, l.cy);

            if (!cont)
            {
                done = true;
            }
        }
        else if (CshapeT == "Curve")
        {
            bezierT += 0.005f * Speed;

            if (bezierT >= 1f)
            {
                bezierT = 1f;
                done = true;
            }

            Position = curves[cidx].CalcCurvePointAtTime(bezierT);
        }
        else if (CshapeT == "Circle")
        {
            circleAngle += 2f * Speed;

            if (circleAngle >= circles[cidx].startAngle + 360)
            {
                circleAngle =
                    circles[cidx].startAngle + 360;

                done = true;
            }

            Position = circles[cidx].Getnextpoint(circleAngle);
        }

        float dx = Position.X - prevPosition.X;
        float dy = Position.Y - prevPosition.Y;

        if (dx != 0 || dy != 0)
        {
            rotationAngle = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
        }

        if (done)
        {
            oidx++;
            Cshape();
        }
    }
    private static Bitmap RotateImage(Bitmap img, float angle)
    {
        Bitmap bmp = new Bitmap(img.Width, img.Height);

        Graphics g = Graphics.FromImage(bmp);

        g.TranslateTransform(bmp.Width / 2f, bmp.Height / 2f);
        g.RotateTransform(angle);
        g.TranslateTransform(-bmp.Width / 2f, -bmp.Height / 2f);

        g.DrawImage(img, new Point(0, 0));

        return bmp;
    }

    public void Draw(Graphics g, int camX)
    {

        float drawX = Position.X - camX - carWidth / 2;
        float drawY = Position.Y - carHeight / 2;

        if (carImage != null)
        {
            Bitmap rotated = RotateImage(carImage, rotationAngle);

            g.DrawImage(rotated, drawX, drawY, carWidth, carHeight);
        }
    }
}