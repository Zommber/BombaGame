using System.Drawing;
using System.Windows.Forms;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class MainForm : Form
    {
        private static readonly Color BG    = Color.FromArgb(10,10,10);
        private static readonly Color GREEN = Color.FromArgb(0,255,136);
        private static readonly Color RED   = Color.FromArgb(255,68,68);
        private static readonly Color DIM   = Color.FromArgb(70,70,70);

        public MainForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = BG;
            KeyPreview = true;
            KeyDown += (s,e) => { if (e.KeyCode == Keys.Escape) Application.Exit(); };
            Load += (s,e) => Build();
        }

        private void Build()
        {
            Controls.Clear();
            int W = ClientSize.Width, H = ClientSize.Height, cx = W/2;

            var lblTitulo = new Label {
                Text = Idiomas.T("titulo"),
                Font = new Font("Consolas", 34, FontStyle.Bold),
                ForeColor = GREEN, AutoSize = true };
            lblTitulo.Location = new Point(cx - lblTitulo.PreferredWidth/2, H/2 - 230);

            var lblSub = new Label {
                Text = Idiomas.T("subtitulo"),
                Font = new Font("Consolas", 11),
                ForeColor = DIM, AutoSize = true };
            lblSub.Location = new Point(cx - lblSub.PreferredWidth/2, lblTitulo.Bottom + 10);

            var lblTimer = new Label {
                Text = "60:00",
                Font = new Font("Consolas", 56, FontStyle.Bold),
                ForeColor = RED, AutoSize = true };
            lblTimer.Location = new Point(cx - lblTimer.PreferredWidth/2, lblSub.Bottom + 18);

            var sep = new Label {
                Text = new string('─', 72),
                Font = new Font("Consolas",9), ForeColor = Color.FromArgb(30,60,30), AutoSize = true };
            sep.Location = new Point(cx - sep.PreferredWidth/2, lblTimer.Bottom + 14);

            var lblN = new Label {
                Text = Idiomas.T("nombreAgente"),
                Font = new Font("Consolas", 11), ForeColor = GREEN, AutoSize = true,
                Location = new Point(cx - 220, sep.Bottom + 18) };

            var txt = new TextBox {
                Font = new Font("Consolas",15), BackColor = Color.FromArgb(20,20,20),
                ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(cx - 220, lblN.Bottom + 6),
                Size = new Size(440, 40), MaxLength = 30 };

            var btnStart = Btn(Idiomas.T("iniciarMision"), GREEN, new Size(440,46));
            btnStart.Location = new Point(cx-220, txt.Bottom+14);

            var btnRank = Btn(Idiomas.T("verRanking"), DIM, new Size(440,40));
            btnRank.Location = new Point(cx-220, btnStart.Bottom+10);

            var btnLang = Btn("🌐  " + Idiomas.Nombres[Idiomas.Actual], Color.FromArgb(100,100,100), new Size(200,34));
            btnLang.Font = new Font("Consolas",10);
            btnLang.Location = new Point(16, H-50);

            btnStart.Click += (s,e) => {
                string nombre = txt.Text.Trim();
                if (string.IsNullOrEmpty(nombre)) {
                    MessageBox.Show(Idiomas.T("ingresaNombre"), Idiomas.T("campo"), MessageBoxButtons.OK);
                    return;
                }
                Hide();
                var fj = new FormJuego(nombre);
                fj.FormClosed += (_,__) => { txt.Clear(); Show(); };
                fj.Show();
            };
            btnRank.Click += (s,e) => new FormRanking().ShowDialog(this);
            btnLang.Click += (s,e) => {
                Hide();
                var fi = new FormIdioma();
                fi.FormClosed += (_,__) => Close();
                fi.Show();
            };
            txt.KeyDown += (s,e) => { if (e.KeyCode == Keys.Enter) btnStart.PerformClick(); };

            var hint = new Label {
                Text = Idiomas.T("escSalir"), Font = new Font("Consolas",9),
                ForeColor = Color.FromArgb(40,40,40), AutoSize = true };
            hint.Location = new Point(W - hint.PreferredWidth - 16, H - 24);

            Controls.AddRange(new Control[]{lblTitulo,lblSub,lblTimer,sep,lblN,txt,btnStart,btnRank,btnLang,hint});
            txt.Select();
        }

        private Button Btn(string texto, Color color, Size size) => new Button {
            Text = texto, Font = new Font("Consolas",12,FontStyle.Bold),
            ForeColor = color, BackColor = Color.FromArgb(15,15,15),
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = color, BorderSize = 1 },
            Size = size, Cursor = Cursors.Hand };
    }
}
