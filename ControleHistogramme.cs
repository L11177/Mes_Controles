using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Mes_Controles
{
    public partial class ControleHistogramme : UserControl
    {
        private List<HistoPoint> _points = new List<HistoPoint>();

        public int MinX { get; set; } = 0;
        public int MaxX { get; set; } = 100;
        public int MinY { get; set; } = -100;
        public int MaxY { get; set; } = 100;
        public Color Trait { get; set; } = Color.Red;

        public ControleHistogramme()
        {
            InitializeComponent();
            this.BackColor = Color.White;
        }

        public void ChargerPoints(List<HistoPoint> nouvelleListe)
        {
            _points = nouvelleListe;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_points == null || _points.Count < 2) return;

            Graphics g = e.Graphics;
            Pen plume = new Pen(Trait, 2);

            for (int i = 0; i < _points.Count - 1; i++)
            {
                HistoPoint p1 = _points[i];
                HistoPoint p2 = _points[i + 1];

                float x1 = (float)(p1.X - MinX) / (MaxX - MinX) * Width;
                float x2 = (float)(p2.X - MinX) / (MaxX - MinX) * Width;

                float y1 = Height - (float)(p1.Y - MinY) / (MaxY - MinY) * Height;
                float y2 = Height - (float)(p2.Y - MinY) / (MaxY - MinY) * Height;

                g.DrawLine(plume, x1, y1, x2, y2);
            }
        }
    }
}