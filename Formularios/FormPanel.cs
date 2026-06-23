using System;
using System.Drawing;
using System.Windows.Forms;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class FormPanel : Form
    {
        static readonly Color BG=Color.FromArgb(10,10,10),GREEN=Color.FromArgb(0,255,136),RED=Color.FromArgb(255,68,68),DIM=Color.FromArgb(70,70,70);
        readonly string _codigo, _nombre;
        readonly int _puntaje;
        readonly TimeSpan _tiempo;

        public FormPanel(string codigo, int puntaje, TimeSpan tiempo, string nombre)
        { _codigo=codigo;_puntaje=puntaje;_tiempo=tiempo;_nombre=nombre;
          FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;BackColor=BG;Load+=(s,e)=>Build(); }

        void Build()
        {
            int W=ClientSize.Width,H=ClientSize.Height,cx=W/2;
            var lT=new Label{Text="⚠  "+Idiomas.T("codigoDes").Replace(":",""),Font=new Font("Consolas",22,FontStyle.Bold),ForeColor=RED,AutoSize=true};
            lT.Location=new Point(cx-lT.PreferredWidth/2,H/2-220);

            var lS=new Label{Text=Idiomas.T("bombaDesact")+" "+Idiomas.T("desactivar"),Font=new Font("Consolas",11),ForeColor=DIM,AutoSize=true};
            lS.Location=new Point(cx-lS.PreferredWidth/2,lT.Bottom+10);

            // Mostrar dígitos
            int bSz=80;
            int ox=cx-(_codigo.Length*(bSz+12))/2;
            for(int i=0;i<_codigo.Length;i++){
                var b=new Label{Text=_codigo[i].ToString(),Font=new Font("Consolas",32,FontStyle.Bold),
                    ForeColor=GREEN,BackColor=Color.FromArgb(13,31,13),AutoSize=false,
                    TextAlign=ContentAlignment.MiddleCenter,BorderStyle=BorderStyle.FixedSingle,
                    Location=new Point(ox+i*(bSz+12),lS.Bottom+24),Size=new Size(bSz,bSz)};
                Controls.Add(b);}

            var display=new Label{Text="",Font=new Font("Consolas",32,FontStyle.Bold),ForeColor=Color.White,
                BackColor=Color.FromArgb(20,20,20),BorderStyle=BorderStyle.FixedSingle,
                TextAlign=ContentAlignment.MiddleRight,AutoSize=false,
                Location=new Point(cx-180,lS.Bottom+130),Size=new Size(360,56)};

            // Teclado numérico
            int bW=70,bH=54,bGap=8,kx=cx-((3*bW+2*bGap)/2),ky=display.Bottom+14;
            var rows=new[]{new[]{7,8,9},new[]{4,5,6},new[]{1,2,3}};
            foreach(var row in rows){
                int ri=Array.IndexOf(rows,row);
                foreach(int d in row){
                    int dd=d,ci=Array.IndexOf(row,d);
                    var b=new Button{Text=dd.ToString(),Font=new Font("Consolas",15,FontStyle.Bold),
                        ForeColor=Color.White,BackColor=Color.FromArgb(25,25,25),FlatStyle=FlatStyle.Flat,
                        Location=new Point(kx+ci*(bW+bGap),ky+ri*(bH+bGap)),Size=new Size(bW,bH),Cursor=Cursors.Hand};
                    b.FlatAppearance.BorderColor=Color.FromArgb(0,80,40);
                    b.Click+=(_,__)=>{if(display.Text.Length<_codigo.Length)display.Text+=dd;};
                    Controls.Add(b);}}
            var b0=new Button{Text="0",Font=new Font("Consolas",15,FontStyle.Bold),ForeColor=Color.White,BackColor=Color.FromArgb(25,25,25),FlatStyle=FlatStyle.Flat,Location=new Point(kx+bW+bGap,ky+3*(bH+bGap)),Size=new Size(bW,bH),Cursor=Cursors.Hand};
            b0.FlatAppearance.BorderColor=Color.FromArgb(0,80,40);b0.Click+=(_,__)=>{if(display.Text.Length<_codigo.Length)display.Text+="0";};
            var bDel=new Button{Text="⌫",Font=new Font("Consolas",15,FontStyle.Bold),ForeColor=RED,BackColor=Color.FromArgb(25,25,25),FlatStyle=FlatStyle.Flat,Location=new Point(kx+2*(bW+bGap),ky+3*(bH+bGap)),Size=new Size(bW,bH),Cursor=Cursors.Hand};
            bDel.FlatAppearance.BorderColor=RED;bDel.Click+=(_,__)=>{if(display.Text.Length>0)display.Text=display.Text[..^1];};

            var lbFb=new Label{Font=new Font("Consolas",12,FontStyle.Bold),AutoSize=true,Location=new Point(cx-200,ky+4*(bH+bGap)+14)};
            var bDes=new Button{Text=Idiomas.T("desactivar"),Font=new Font("Consolas",14,FontStyle.Bold),
                ForeColor=RED,BackColor=Color.FromArgb(15,15,15),FlatStyle=FlatStyle.Flat,
                Location=new Point(cx-160,ky+4*(bH+bGap)+56),Size=new Size(320,52),Cursor=Cursors.Hand};
            bDes.FlatAppearance.BorderColor=RED;bDes.FlatAppearance.BorderSize=2;
            bDes.Click+=(_,__)=>{
                if(display.Text==_codigo){
                    var fv=new FormVictoria(_nombre,_puntaje,_tiempo);fv.FormClosed+=(__,___)=>Close();fv.Show();Hide();}
                else{lbFb.Text=Idiomas.T("codigoInc");lbFb.ForeColor=RED;lbFb.Location=new Point(cx-lbFb.PreferredWidth/2,ky+4*(bH+bGap)+14);display.Text="";}};

            Controls.AddRange(new Control[]{lT,lS,display,b0,bDel,lbFb,bDes});
        }
    }
}
