using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class Transformation
    {

        public Line Rotate(Line L, float xRef, float yRef, float theta)
        {

            L.ptS.X -= xRef;
            L.ptS.Y -= yRef;
            L.ptE.X -= xRef;
            L.ptE.Y -= yRef;

            double xn = L.ptS.X * Math.Cos(theta) - L.ptS.Y * Math.Sin(theta);
            double Yn = L.ptS.X * Math.Sin(theta) + L.ptS.Y * Math.Cos(theta);

            L.ptS.X = (float)xn;
            L.ptS.Y = (float)Yn;

            xn = L.ptE.X * Math.Cos(theta) - L.ptE.Y * Math.Sin(theta);
            Yn = L.ptE.X * Math.Sin(theta) + L.ptE.Y * Math.Cos(theta);

            L.ptE.X = (float)xn;
            L.ptE.Y = (float)Yn;


            L.ptS.X += xRef;
            L.ptS.Y += yRef;
            L.ptE.X += xRef;
            L.ptE.Y += yRef;

            L.Xst = L.ptS.X;
            L.Yst = L.ptS.Y;
            L.Xend = L.ptE.X;
            L.Yend = L.ptE.Y;

            return L;
        }
    }
}
