using System;
using System.Collections.Generic;
using Emgu.CV;
using Emgu.CV.Structure;

namespace MultiMedia
{
    internal static class KMeansColorQuantizer
    {
        private const int MaxTrainingPixels = 12000;
        private const int MaxIterations = 10;

        private struct ColorPoint
        {
            public double B;
            public double G;
            public double R;

            public ColorPoint(double b, double g, double r)
            {
                B = b;
                G = g;
                R = r;
            }
        }

        public static Mat Quantize(Mat source, int requestedColorCount)
        {
            if (source == null || source.IsEmpty)
            {
                return source;
            }

            int colorCount = Math.Max(1, Math.Min(256, requestedColorCount));
            if (colorCount >= 256)
            {
                return source.Clone();
            }

            Image<Bgr, byte> sourceImage = source.ToImage<Bgr, byte>();
            byte[,,] sourceData = sourceImage.Data;

            List<ColorPoint> trainingPixels = CollectTrainingPixels(sourceData);
            if (trainingPixels.Count == 0)
            {
                return source.Clone();
            }

            colorCount = Math.Min(colorCount, trainingPixels.Count);
            List<ColorPoint> centers = InitializeCenters(trainingPixels, colorCount);
            RunKMeans(trainingPixels, centers);

            Image<Bgr, byte> resultImage = new Image<Bgr, byte>(sourceImage.Width, sourceImage.Height);
            byte[,,] resultData = resultImage.Data;

            int rows = sourceData.GetLength(0);
            int cols = sourceData.GetLength(1);

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    ColorPoint pixel = new ColorPoint(sourceData[y, x, 0], sourceData[y, x, 1], sourceData[y, x, 2]);
                    ColorPoint nearestCenter = centers[FindNearestCenter(pixel, centers)];

                    resultData[y, x, 0] = ToByte(nearestCenter.B);
                    resultData[y, x, 1] = ToByte(nearestCenter.G);
                    resultData[y, x, 2] = ToByte(nearestCenter.R);
                }
            }

            sourceImage.Dispose();
            return resultImage.Mat;
        }

        private static List<ColorPoint> CollectTrainingPixels(byte[,,] data)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            int totalPixels = rows * cols;
            int stride = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(totalPixels / (double)MaxTrainingPixels)));

            List<ColorPoint> pixels = new List<ColorPoint>();
            for (int y = 0; y < rows; y += stride)
            {
                for (int x = 0; x < cols; x += stride)
                {
                    pixels.Add(new ColorPoint(data[y, x, 0], data[y, x, 1], data[y, x, 2]));
                }
            }

            return pixels;
        }

        private static List<ColorPoint> InitializeCenters(List<ColorPoint> pixels, int colorCount)
        {
            List<ColorPoint> sortedPixels = new List<ColorPoint>(pixels);
            sortedPixels.Sort((a, b) => GetLuminance(a).CompareTo(GetLuminance(b)));

            List<ColorPoint> centers = new List<ColorPoint>();
            if (colorCount == 1)
            {
                centers.Add(sortedPixels[sortedPixels.Count / 2]);
                return centers;
            }

            for (int i = 0; i < colorCount; i++)
            {
                int index = (int)Math.Round(i * (sortedPixels.Count - 1) / (double)(colorCount - 1));
                centers.Add(sortedPixels[index]);
            }

            return centers;
        }

        private static void RunKMeans(List<ColorPoint> pixels, List<ColorPoint> centers)
        {
            int[] labels = new int[pixels.Count];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = -1;
            }

            for (int iteration = 0; iteration < MaxIterations; iteration++)
            {
                bool changed = AssignPixelsToNearestCenters(pixels, centers, labels);
                RecalculateCenters(pixels, centers, labels);

                if (!changed)
                {
                    break;
                }
            }
        }

        private static bool AssignPixelsToNearestCenters(List<ColorPoint> pixels, List<ColorPoint> centers, int[] labels)
        {
            bool changed = false;

            for (int i = 0; i < pixels.Count; i++)
            {
                int nearestCenter = FindNearestCenter(pixels[i], centers);
                if (labels[i] != nearestCenter)
                {
                    labels[i] = nearestCenter;
                    changed = true;
                }
            }

            return changed;
        }

        private static void RecalculateCenters(List<ColorPoint> pixels, List<ColorPoint> centers, int[] labels)
        {
            double[] sumB = new double[centers.Count];
            double[] sumG = new double[centers.Count];
            double[] sumR = new double[centers.Count];
            int[] counts = new int[centers.Count];

            for (int i = 0; i < pixels.Count; i++)
            {
                int centerIndex = labels[i];
                sumB[centerIndex] += pixels[i].B;
                sumG[centerIndex] += pixels[i].G;
                sumR[centerIndex] += pixels[i].R;
                counts[centerIndex]++;
            }

            for (int i = 0; i < centers.Count; i++)
            {
                if (counts[i] == 0)
                {
                    continue;
                }

                centers[i] = new ColorPoint(sumB[i] / counts[i], sumG[i] / counts[i], sumR[i] / counts[i]);
            }
        }

        private static int FindNearestCenter(ColorPoint pixel, List<ColorPoint> centers)
        {
            int bestIndex = 0;
            double bestDistance = double.MaxValue;

            for (int i = 0; i < centers.Count; i++)
            {
                double distance = GetSquaredDistance(pixel, centers[i]);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        private static double GetSquaredDistance(ColorPoint a, ColorPoint b)
        {
            double diffB = a.B - b.B;
            double diffG = a.G - b.G;
            double diffR = a.R - b.R;
            return diffB * diffB + diffG * diffG + diffR * diffR;
        }

        private static double GetLuminance(ColorPoint color)
        {
            return 0.114 * color.B + 0.587 * color.G + 0.299 * color.R;
        }

        private static byte ToByte(double value)
        {
            return (byte)Math.Max(0, Math.Min(255, Math.Round(value)));
        }
    }
}
