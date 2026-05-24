using System;
using System.Drawing;

namespace MultiMedia
{
    internal class color_conversion
    {
        public static void ColorToHsv(Color color, out double hue, out double saturation, out double value)
        {
            int max = Math.Max(color.R, Math.Max(color.G, color.B));
            int min = Math.Min(color.R, Math.Min(color.G, color.B));

            hue = color.GetHue();
            saturation = (max == 0) ? 0 : 1d - (1d * min / max);
            value = max / 255d;
        }

        public static void ColorToCmyk(int r, int g, int b, out double c, out double m, out double y, out double k)
        {
            double rPrime = r / 255.0;
            double gPrime = g / 255.0;
            double bPrime = b / 255.0;

            k = 1.0 - Math.Max(rPrime, Math.Max(gPrime, bPrime));

            if (k == 1.0)
            {
                c = 0;
                m = 0;
                y = 0;
            }
            else
            {
                c = (1.0 - rPrime - k) / (1.0 - k);
                m = (1.0 - gPrime - k) / (1.0 - k);
                y = (1.0 - bPrime - k) / (1.0 - k);
            }
        }

        public static Color CMYKtoRGB(double c, double m, double y, double k)
        {
            int r = (int)(255 * (1 - c) * (1 - k));
            int g = (int)(255 * (1 - m) * (1 - k));
            int b = (int)(255 * (1 - y) * (1 - k));

            return Color.FromArgb(r, g, b);
        }

        public static Color HSVtoRGB(double h, double s, double v)
        {
            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60.0) % 2 - 1));
            double m = v - c;

            double r = 0;
            double g = 0;
            double b = 0;

            if (h >= 0 && h < 60)
            {
                r = c;
                g = x;
                b = 0;
            }
            else if (h >= 60 && h < 120)
            {
                r = x;
                g = c;
                b = 0;
            }
            else if (h >= 120 && h < 180)
            {
                r = 0;
                g = c;
                b = x;
            }
            else if (h >= 180 && h < 240)
            {
                r = 0;
                g = x;
                b = c;
            }
            else if (h >= 240 && h < 300)
            {
                r = x;
                g = 0;
                b = c;
            }
            else
            {
                r = c;
                g = 0;
                b = x;
            }

            int R = (int)((r + m) * 255);
            int G = (int)((g + m) * 255);
            int B = (int)((b + m) * 255);

            return Color.FromArgb(R, G, B);
        }
    }
}
