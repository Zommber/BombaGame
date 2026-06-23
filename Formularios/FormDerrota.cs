using System.Drawing;
using System.Windows.Forms;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class FormDerrota : Form
    {
        static readonly Color BG=Color.FromArgb(10,10,10),RED=Color.FromArgb(255,68,68),DIM=Color.FromArgb(70,70,70);
        readonly int _mod,_pts;
        public FormDerrota(int mod,int pts){_mod=mod;_pts=pts;FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;BackColor=BG;Load+=(s,e)=>Build();}
        void Build()
        {
            int W=ClientSize.Width,H=ClientSize.Height,cx=W/2;
            var t=new Label{Text=Idiomas.T("tiempoAgotado"),Font=new Font("Consolas",30,FontStyle.Bold),ForeColor=RED,AutoSize=true};
            t.Location=new Point(cx-t.PreferredWidth/2,H/2-160);
            var i=new Label{Text=$"{Idiomas.T("moduloAlcanzado")} {_mod} {Idiomas.T("de")} 6\n{Idiomas.T("puntaje")} {_pts}",
                Font=new Font("Consolas",15),ForeColor=Color.FromArgb(160,160,160),AutoSize=true,TextAlign=ContentAlignment.MiddleCenter};
            i.Location=new Point(cx-i.PreferredWidth/2,t.Bottom+20);
            var bRe=Btn(Idiomas.T("reintentar"),RED,new Size(380,46));bRe.Location=new Point(cx-190,i.Bottom+30);
            var bM=Btn(Idiomas.T("menuPrincipal"),DIM,new Size(380,40));bM.Location=new Point(cx-190,bRe.Bottom+12);
            bRe.Click+=(_,__)=>Close();
            bM.Click+=(_,__)=>Close();
            Controls.AddRange(new Control[]{t,i,bRe,bM});
        }
        Button Btn(string t,Color c,Size sz)=>new Button{Text=t,Font=new Font("Consolas",12,FontStyle.Bold),ForeColor=c,BackColor=Color.FromArgb(15,15,15),FlatStyle=FlatStyle.Flat,FlatAppearance={BorderColor=c,BorderSize=1},Size=sz,Cursor=Cursors.Hand};
    }
}
