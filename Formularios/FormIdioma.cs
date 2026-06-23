using System.Drawing;
using System.Windows.Forms;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class FormIdioma : Form
    {
        private static readonly Color BG    = Color.FromArgb(10,10,10);
        private static readonly Color GREEN = Color.FromArgb(0,255,136);
        private static readonly Color DIM   = Color.FromArgb(60,60,60);

        public FormIdioma()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = BG;
            this.KeyPreview = true;
            this.KeyDown += (s,e) => { if (e.KeyCode == Keys.Escape) Application.Exit(); };
            this.Load += (s,e) => Build();
        }

        private void Build()
        {
            int W = ClientSize.Width, H = ClientSize.Height, cx = W/2;

            var lbl = new Label {
                Text = "⬡  " + Idiomas.T("seleccionarIdioma"),
                Font = new Font("Consolas", 18, FontStyle.Bold),
                ForeColor = GREEN, AutoSize = true };
            lbl.Location = new Point(cx - lbl.PreferredWidth/2, H/2 - 220);

            var sep = new Label {
                Text = new string('─', 60),
                Font = new Font("Consolas",9), ForeColor = DIM, AutoSize = true };
            sep.Location = new Point(cx - sep.PreferredWidth/2, lbl.Bottom + 14);

            Controls.AddRange(new Control[]{ lbl, sep });

            int btnW = 240, btnH = 44, cols = 4;
            int startX = cx - (cols * btnW + (cols-1)*12)/2;
            int row = 0, col = 0;
            foreach (var kv in Idiomas.Nombres)
            {
                string codigo = kv.Key;
                var btn = new Button {
                    Text = kv.Value,
                    Font = new Font("Consolas", 13, FontStyle.Bold),
                    ForeColor = GREEN,
                    BackColor = Color.FromArgb(15,15,15),
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(btnW, btnH),
                    Location = new Point(startX + col*(btnW+12), sep.Bottom + 24 + row*(btnH+12)),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(0,80,40);
                btn.FlatAppearance.BorderSize = 1;
                btn.MouseEnter += (s,e) => { btn.FlatAppearance.BorderColor = GREEN; };
                btn.MouseLeave += (s,e) => { btn.FlatAppearance.BorderColor = Color.FromArgb(0,80,40); };
                btn.Click += (s,e) => {
                    Idiomas.SetIdioma(codigo);
                    this.Hide();
                    var mf = new MainForm();
                    mf.FormClosed += (_,__) => this.Close();
                    mf.Show();
                };
                Controls.Add(btn);
                col++;
                if (col >= cols) { col = 0; row++; }
            }

            var hint = new Label {
                Text = Idiomas.T("escSalir"),
                Font = new Font("Consolas",9), ForeColor = DIM, AutoSize = true };
            hint.Location = new Point(W - hint.PreferredWidth - 16, H - 24);
            Controls.Add(hint);
        }
    }
}
