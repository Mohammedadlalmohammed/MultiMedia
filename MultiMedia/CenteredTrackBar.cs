using System;
using System.Drawing;
using System.Windows.Forms;

namespace MultiMedia // 🌟 تأكد أن هذا الاسم مطابق تماماً لاسم مشروعك الحالي
{
    public class CenteredTrackBar : TrackBar
    {
        public Color SelectionColor { get; set; } = Color.Red;

        public CenteredTrackBar()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.Minimum = -100;
            this.Maximum = 100;
            this.Value = 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int trackWidth = this.Width - 20;
            int trackLeft = 10;
            int trackTop = (this.Height - 6) / 2;

            e.Graphics.FillRectangle(Brushes.LightGray, trackLeft, trackTop, trackWidth, 6);

            float pixelsPerUnit = (float)trackWidth / (this.Maximum - this.Minimum);
            int centerPixelX = trackLeft + (int)((0 - this.Minimum) * pixelsPerUnit);
            int currentPixelX = trackLeft + (int)((this.Value - this.Minimum) * pixelsPerUnit);

            Rectangle fillRect = this.Value >= 0
                ? new Rectangle(centerPixelX, trackTop, currentPixelX - centerPixelX, 6)
                : new Rectangle(currentPixelX, trackTop, centerPixelX - currentPixelX, 6);

            using (Brush fillBrush = new SolidBrush(SelectionColor))
            {
                e.Graphics.FillRectangle(fillBrush, fillRect);
            }

            int thumbWidth = 14;
            e.Graphics.FillEllipse(Brushes.RoyalBlue, currentPixelX - (thumbWidth / 2), trackTop - 4, thumbWidth, thumbWidth);
        }

        protected override void OnValueChanged(EventArgs e)
        {
            base.OnValueChanged(e);
            this.Invalidate();
        }
    }
}