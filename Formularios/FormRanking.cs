using System.Drawing;
using System.Windows.Forms;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class FormRanking : Form
    {
        static readonly Color BG=Color.FromArgb(10,10,10),GREEN=Color.FromArgb(0,255,136),DIM=Color.FromArgb(70,70,70);
        public FormRanking(){FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;BackColor=BG;Load+=(s,e)=>Build();}
        void Build()
        {
            int W=ClientSize.Width,H=ClientSize.Height,cx=W/2;
            var t=new Label{Text=Idiomas.T("rankingTitulo"),Font=new Font("Consolas",20,FontStyle.Bold),ForeColor=GREEN,AutoSize=true};
            t.Location=new Point(cx-t.PreferredWidth/2,30);
            var dgv=new DataGridView{Location=new Point(cx-400,t.Bottom+20),Size=new Size(800,H-160),
                BackgroundColor=Color.FromArgb(17,17,17),BorderStyle=BorderStyle.None,GridColor=Color.FromArgb(30,60,30),
                RowHeadersVisible=false,AllowUserToAddRows=false,AllowUserToDeleteRows=false,ReadOnly=true,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                Font=new Font("Consolas",12),ForeColor=Color.White,
                DefaultCellStyle=new DataGridViewCellStyle{BackColor=Color.FromArgb(17,17,17),ForeColor=Color.White,SelectionBackColor=Color.FromArgb(13,31,13),SelectionForeColor=GREEN},
                ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=Color.FromArgb(13,31,13),ForeColor=GREEN,Font=new Font("Consolas",11,FontStyle.Bold)},
                EnableHeadersVisualStyles=false};
            dgv.Columns.Add("p","#");dgv.Columns.Add("n",Idiomas.T("agente"));
            dgv.Columns.Add("s",Idiomas.T("puntaje"));dgv.Columns.Add("t",Idiomas.T("tiempoRestante"));
            dgv.Columns["p"].FillWeight=30;
            try{var lista=new PersistenciaJuego().CargarRanking();
                for(int i=0;i<lista.Count;i++)dgv.Rows.Add(i+1,lista[i].Nombre,lista[i].Puntaje,lista[i].TiempoFormateado);
                if(lista.Count==0)dgv.Rows.Add("—",Idiomas.T("sinRegistros"),"—","—");}
            catch{dgv.Rows.Add("—","Error","—","—");}
            var bV=new Button{Text=Idiomas.T("volver"),Font=new Font("Consolas",12,FontStyle.Bold),ForeColor=DIM,BackColor=Color.FromArgb(15,15,15),FlatStyle=FlatStyle.Flat,FlatAppearance={BorderColor=DIM,BorderSize=1},Location=new Point(cx-100,H-60),Size=new Size(200,40),Cursor=Cursors.Hand};
            bV.Click+=(_,__)=>Close();
            Controls.AddRange(new Control[]{t,dgv,bV});
        }
    }
}
