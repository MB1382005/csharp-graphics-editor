using Project;
using System;
using System.Drawing;

namespace Project
{
    public class TransformationCurve
    {
        public BezierCurve Rotate(
       BezierCurve curve,
       float xRef,
       float yRef,
       float th)
        {
            BezierCurve rotated = new BezierCurve();

            for (int i = 0; i < curve.ControlPoints.Count; i++)
            {
                rotated.ControlPoints.Add(
                    new Point(
                        curve.ControlPoints[i].X,
                        curve.ControlPoints[i].Y));
            }

            double cos = Math.Cos(th);
            double sin = Math.Sin(th);

            for (int i = 1; i < rotated.ControlPoints.Count; i++)
            {
                Point p = rotated.ControlPoints[i];

                double x = p.X - xRef;
                double y = p.Y - yRef;

                double xn = x * cos - y * sin;
                double yn = x * sin + y * cos;

                p.X = (int)(xn + xRef);
                p.Y = (int)(yn + yRef);

                rotated.ControlPoints[i] = p;
            }

            return rotated;
        }
    }
}