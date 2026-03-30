using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Mes_Controles
{
    [ToolboxBitmap(typeof(BoutonColore), "IconeBouton.bmp")]
    public partial class BoutonColore : Button
    {
        private Color cGauche, cDroite;
        private int tGauche, tDroite;
        [Category("Apparence")]
        [Description("Couleur sur la gauche du bouton.")]
        public Color CouleurGauche
        {
            get { return cGauche; }
            set { cGauche = value; Invalidate(); }
        }
        [Category("Apparence")]
        [Description("Couleur sur la droite du bouton.")]
        public Color CouleurDroite
        {
            get { return cDroite; }
            set { cDroite = value; Invalidate(); }
        }
        [Category("Apparence")]
        [Description("Transparence sur la gauche du bouton.")]
        public int TransparenceGauche
        {
            get { return tGauche; }
            set
            {
                if (value < 0) tGauche = 0;
                else if (value > 255) tGauche = 255;
                else tGauche = value;
                Invalidate();
            }
        }
        [Category("Apparence")]
        [Description("Transparence sur la droite du bouton.")]
        public int TransparenceDroite
        {
            get { return tDroite; }
            set
            {
                if (value < 0) tDroite = 0;
                else if (value > 255) tDroite = 255;
                else tDroite = value;
                Invalidate();
            }
        }
        public BoutonColore()
        {
            InitializeComponent();
            cGauche = Color.LightGreen;
            cDroite = Color.DarkBlue;
            tGauche = tDroite = 64;
            Size = new Size(75, 23);
        }
        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            Bitmap bImg = new Bitmap(ClientRectangle.Width, ClientRectangle.Height);
            Graphics gr = Graphics.FromImage(bImg);
            Color cg = Color.FromArgb(TransparenceGauche, CouleurGauche);
            Color cd = Color.FromArgb(TransparenceDroite, CouleurDroite);
            gr.FillRectangle(new SolidBrush(BackColor), ClientRectangle);
            Brush br = new LinearGradientBrush(ClientRectangle, cg, cd, 0f);
            gr.FillRectangle(br, ClientRectangle);
            SizeF taille = gr.MeasureString(Text, Font);
            gr.DrawString(Text, Font, new SolidBrush(ForeColor), (ClientSize.Width - taille.Width) / 2, (ClientSize.Height - taille.Height) / 2);
            pevent.Graphics.DrawImage(bImg, new Point(0, 0));
        }
    }
}