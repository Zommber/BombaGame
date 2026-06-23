using System;
using System.Drawing;
using System.Windows.Forms;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class FormVictoria : Form
    {
        static readonly Color BG=Color.FromArgb(10,10,10),GREEN=Color.FromArgb(0,255,136),DIM=Color.FromArgb(70,70,70);
        readonly string _nombre; readonly int _puntaje; readonly TimeSpan _tiempo; bool _guardado;
        public FormVictoria(string nombre,int puntaje,TimeSpan tiempo)
        {_nombre=nombre;_puntaje=puntaje;_tiempo=tiempo;FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;BackColor=BG;Load+=(s,e)=>Build();}
        void Build()
        {
            int W=ClientSize.Width,H=ClientSize.Height,cx=W/2;
            var t=new Label{Text=Idiomas.T("bombaDesact"),Font=new Font("Consolas",30,FontStyle.Bold),ForeColor=GREEN,AutoSize=true};
            t.Location=new Point(cx-t.PreferredWidth/2,H/2-180);
            var s=new Label{Text=Idiomas.T("buenTrabajo")+", "+_nombre,Font=new Font("Consolas",14),ForeColor=DIM,AutoSize=true};
            s.Location=new Point(cx-s.PreferredWidth/2,t.Bottom+12);
            int m=(int)_tiempo.TotalMinutes,sec=_tiempo.Seconds;
            var st=new Label{Text=$"{Idiomas.T("puntajeTotal")}  {_puntaje}\n{Idiomas.T("tiempoRestFin")}  {m:D2}:{sec:D2}",
                Font=new Font("Consolas",15),ForeColor=Color.White,AutoSize=true,TextAlign=ContentAlignment.MiddleCenter};
            st.Location=new Point(cx-st.PreferredWidth/2,s.Bottom+24);
            var sep=new Label{Text=new string('─',60),Font=new Font("Consolas",9),ForeColor=Color.FromArgb(30,60,30),AutoSize=true};
            sep.Location=new Point(cx-sep.PreferredWidth/2,st.Bottom+18);
            var bG=Btn(Idiomas.T("guardarPuntaje"),GREEN,new Size(400,46));bG.Location=new Point(cx-200,sep.Bottom+16);
            var bR=Btn(Idiomas.T("ranking"),DIM,new Size(400,40));bR.Location=new Point(cx-200,bG.Bottom+10);
            var bM=Btn(Idiomas.T("menuPrincipal"),DIM,new Size(400,40));bM.Location=new Point(cx-200,bR.Bottom+10);
            bG.Click+=(_,__)=>{if(_guardado)return;try{new PersistenciaJuego().GuardarPuntaje(_nombre,_puntaje,_tiempo);_guardado=true;bG.Text=Idiomas.T("puntajeGuard");bG.Enabled=false;}catch(Exception ex){MessageBox.Show(ex.Message);}};
            bR.Click+=(_,__)=>new FormRanking().ShowDialog(this);
            bM.Click+=(_,__)=>Close();
            Controls.AddRange(new Control[]{t,s,st,sep,bG,bR,bM});
        }
        Button Btn(string t,Color c,Size sz)=>new Button{Text=t,Font=new Font("Consolas",12,FontStyle.Bold),ForeColor=c,BackColor=Color.FromArgb(15,15,15),FlatStyle=FlatStyle.Flat,FlatAppearance={BorderColor=c,BorderSize=1},Size=sz,Cursor=Cursors.Hand};
    }
}
