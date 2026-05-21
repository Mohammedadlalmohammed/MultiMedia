using System.Drawing.Imaging;
using System.Security.Cryptography;
using MultiMedia;
using NAudio.Wave;

namespace MultiMedia
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            //bool stop = false;
            //string audioFile = "input.wav";
            //var audioFileReader = new AudioFileReader(audioFile);
            //WaveFileWriter.CreateWaveFile("output.wav", audioFileReader);
            //using (var outputDevice = new WaveOutEvent())
            //{
            //    outputDevice.Init(audioFileReader);
            //    outputDevice.Play();
            //    while (outputDevice.PlaybackState == PlaybackState.Playing)
            //    {
            //        System.Threading.Thread.Sleep(1000);
            //    }
            //}
            //Form form = new Form();
            //Button button = new Button();
            //button.Click += (s, e) =>
            //{
            //    using (var outputDevice = new WaveOutEvent())
            //    {
            //        outputDevice.Init(audioFileReader);
            //        outputDevice.Play();
            //        while (outputDevice.PlaybackState == PlaybackState.Playing)
            //        {
            //            if (stop)
            //            {
            //                outputDevice.Stop();
            //            }
            //            System.Threading.Thread.Sleep(1000);
            //        }
            //    }
            //};
            //Button button1 = new Button();
            //button1.Click += (s, e) =>
            //{
            //    stop = true;
            //};
            //form.Controls.Add(button);
            //form.Controls.Add(button1);
            //form.ClientSize = new System.Drawing.Size(800, 600);
            //form.ShowDialog();
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());

        }
    }
}