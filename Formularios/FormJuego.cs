using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BombaGame.Modelos;
using BombaGame.Servicios;

namespace BombaGame.Formularios
{
    public class FormJuego : Form
    {
        static readonly Color BG    = Color.FromArgb(10,10,10);
        static readonly Color GREEN = Color.FromArgb(0,255,136);
        static readonly Color RED   = Color.FromArgb(255,68,68);
        static readonly Color AMBER = Color.FromArgb(255,165,0);
        static readonly Color DIM   = Color.FromArgb(70,70,70);
        static readonly Color PANEL = Color.FromArgb(17,17,17);

        readonly string _nombre;
        readonly GestorModulos _gestor = new();
        int _segundos = 900;
        int _intentos = 3;
        System.Windows.Forms.Timer _timer;

        // UI refs
        Label lblTimer, lblPuntaje, lblModNombre, lblInstruccion, lblIntentos, lblFeedback;
        Panel pnlModulo;
        Label[] lblDigitos = new Label[6];
        Button btnPista;

        public FormJuego(string nombre)
        {
            _nombre = nombre;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = BG;
            KeyPreview = true;
            KeyDown += (s,e) => { if (e.KeyCode == Keys.Escape) MostrarDerrota(); };
            Load += (s,e) => { BuildUI(); StartTimer(); LoadModulo(); };
        }

        void BuildUI()
        {
            Controls.Clear();
            int W = ClientSize.Width, H = ClientSize.Height;

            // ── TOP BAR ──────────────────────────────────────────
            var top = new Panel { BackColor=Color.FromArgb(13,31,13), Dock=DockStyle.Top, Height=58 };

            lblTimer = new Label { Text=$"{_segundos/60:D2}:{_segundos%60:D2}", Font=new Font("Consolas",26,FontStyle.Bold),
                ForeColor=RED, AutoSize=true, Location=new Point(16,12) };

            lblPuntaje = new Label { Text=Idiomas.T("puntaje")+" 0",
                Font=new Font("Consolas",13), ForeColor=GREEN, AutoSize=true };
            lblPuntaje.Location = new Point(W/2 - 80, 18);

            var lblAg = new Label { Text=Idiomas.T("agente")+": "+_nombre,
                Font=new Font("Consolas",11), ForeColor=DIM, AutoSize=true };
            lblAg.Location = new Point(W - lblAg.PreferredWidth - 16, 20);

            top.Controls.AddRange(new Control[]{lblTimer, lblPuntaje, lblAg});

            // ── MODULO HEADER ─────────────────────────────────────
            lblModNombre = new Label { Font=new Font("Consolas",14,FontStyle.Bold),
                ForeColor=GREEN, AutoSize=true, Location=new Point(24,70) };

            lblInstruccion = new Label { Font=new Font("Consolas",11),
                ForeColor=Color.FromArgb(160,160,160), AutoSize=true, Location=new Point(24,96) };

            lblIntentos = new Label { Font=new Font("Consolas",11), ForeColor=AMBER,
                AutoSize=true, Location=new Point(24,118) };

            // ── PANEL MÓDULO (área central dinámica) ──────────────
            pnlModulo = new Panel {
                BackColor=PANEL,
                Location=new Point(24, 146),
                Size=new Size(W-48, H-300),
                BorderStyle=BorderStyle.FixedSingle
            };

            // ── FEEDBACK ──────────────────────────────────────────
            lblFeedback = new Label { Font=new Font("Consolas",12,FontStyle.Bold),
                ForeColor=GREEN, AutoSize=false,
                Location=new Point(24, H-148),
                Size=new Size(W-48-200, 60) };

            // ── PISTA BUTTON ──────────────────────────────────────
            btnPista = Btn(Idiomas.T("pista"), AMBER, new Size(180,36));
            btnPista.Location = new Point(W-204, H-148);
            btnPista.Click += (s,e) => MostrarPista();

            // ── CÓDIGO DÍGITOS ────────────────────────────────────
            var lblCodTxt = new Label { Text=Idiomas.T("codigoDes"),
                Font=new Font("Consolas",9), ForeColor=DIM, AutoSize=true,
                Location=new Point(24, H-80) };

            for (int i=0; i<6; i++)
            {
                lblDigitos[i] = new Label {
                    Text="[ _ ]", Font=new Font("Consolas",16,FontStyle.Bold),
                    ForeColor=DIM, AutoSize=true,
                    Location=new Point(24 + i*110, H-58) };
                Controls.Add(lblDigitos[i]);
            }

            Controls.AddRange(new Control[]{
                top, lblModNombre, lblInstruccion, lblIntentos,
                pnlModulo, lblFeedback, btnPista, lblCodTxt });
        }

        void LoadModulo()
        {
            var m = _gestor.Actual();
            if (m == null) return;
            _intentos = 3;
            lblFeedback.Text = "";
            lblModNombre.Text = $"◈  {Idiomas.T("modulo")} {_gestor.IndiceActual+1} {Idiomas.T("de")} {_gestor.Total}  —  {Idiomas.T(m.NombreClave)}";
            lblInstruccion.Text = Idiomas.T(m.InstruccionClave);
            ActualizarIntentos();
            ActualizarDigitos();
            BuildModuloPanel(m);
        }

        void BuildModuloPanel(ModuloBase m)
        {
            pnlModulo.Controls.Clear();
            switch (m)
            {
                case ModuloCables mc:   BuildCables(mc); break;
                case ModuloBotones mb:  BuildBotones(mb); break;
                case ModuloPatron mp:   BuildPatron(mp); break;
                case ModuloTeclado mt:  BuildTeclado(mt); break;
                case ModuloSimbolos ms: BuildSimbolos(ms); break;
                case ModuloFrecuencia mf: BuildFrecuencia(mf); break;
            }
        }

        // ════════════════════════════════════════════════════════
        //  MÓDULO CABLES
        // ════════════════════════════════════════════════════════
        void BuildCables(ModuloCables mc)
        {
            int W = pnlModulo.Width, H = pnlModulo.Height;
            var cortados = new List<int>();

            // Instrucción visual
            var instrLbl = new Label {
                Text = Idiomas.T("cablesDetalle"),
                Font = new Font("Consolas",11), ForeColor=Color.FromArgb(180,180,180),
                AutoSize=true, Location=new Point(20,18) };
            pnlModulo.Controls.Add(instrLbl);

            int startY = 80, gap = (H - 120) / mc.Cables.Count;
            var cableControls = new List<Panel>();

            for (int i=0; i < mc.Cables.Count; i++)
            {
                var cable = mc.Cables[i];
                int idx = i;
                int cy = startY + i*gap;

                // Panel cable visual
                var pCable = new Panel {
                    Location=new Point(W/2-260, cy),
                    Size=new Size(520, 38),
                    BackColor=Color.Transparent };
                cableControls.Add(pCable);

                // Etiqueta número
                var lblNum = new Label {
                    Text = $"{i+1}.", Font=new Font("Consolas",13,FontStyle.Bold),
                    ForeColor=DIM, AutoSize=true, Location=new Point(0,8) };

                // Cable visual (línea de color)
                var pLine = new Panel {
                    Location=new Point(36, 14),
                    Size=new Size(340, 10),
                    BackColor=cable.ColorVisual };

                // Etiqueta color
                var lblColor = new Label {
                    Text=ColorCableTexto(cable.Color), Font=new Font("Consolas",11),
                    ForeColor=cable.ColorVisual, AutoSize=true,
                    Location=new Point(388, 8) };

                // Botón cortar
                var btnC = new Button {
                    Text=Idiomas.T("cortar"), Font=new Font("Consolas",9,FontStyle.Bold),
                    ForeColor=RED, BackColor=Color.FromArgb(15,15,15),
                    FlatStyle=FlatStyle.Flat,
                    Location=new Point(460, 4), Size=new Size(60,30),
                    Cursor=Cursors.Hand };
                btnC.FlatAppearance.BorderColor = RED;

                btnC.Click += (s,e) => {
                    if (cable.Cortado) return;
                    cable.Cortado = true;
                    pLine.BackColor = Color.FromArgb(40,40,40);
                    // línea de corte visual
                    pLine.BackgroundImage = null;
                    var lbSlash = new Label { Text="✂", Font=new Font("Consolas",14),
                        ForeColor=RED, AutoSize=true, Location=new Point(160,-2) };
                    pLine.Controls.Add(lbSlash);
                    lblColor.ForeColor = DIM;
                    btnC.Enabled = false;
                    cortados.Add(idx);

                    // Verificar si se cortaron todos los correctos
                    string resp = string.Join(",", cortados);
                    bool ok = _gestor.Actual()?.Validar(resp) ?? false;
                    if (ok) AciertoModulo();
                    else if (cortados.Count >= mc.OrdenCorte.Count && !ok)
                        FalloModulo(Idiomas.T("errorOrdenSeleccion"));
                };

                pCable.Controls.AddRange(new Control[]{lblNum,pLine,lblColor,btnC});
                pnlModulo.Controls.Add(pCable);
            }
        }

        // ════════════════════════════════════════════════════════
        //  MÓDULO BOTONES
        // ════════════════════════════════════════════════════════
        void BuildBotones(ModuloBotones mb)
        {
            int W = pnlModulo.Width, H = pnlModulo.Height;
            var presionados = new List<int>();
            int btnSz = 90, gap = 18;
            int gridW = 3*(btnSz+gap)-gap, gridH = 3*(btnSz+gap)-gap;
            int ox = W/2 - gridW/2, oy = H/2 - gridH/2;

            var instrLbl = new Label {
                Text=Idiomas.T("botonesDetalle"),
                Font=new Font("Consolas",11), ForeColor=Color.FromArgb(180,180,180),
                AutoSize=true, Location=new Point(20,16) };
            pnlModulo.Controls.Add(instrLbl);

            var lblSecuencia = new Label {
                Text=Idiomas.T("orden")+" ", Font=new Font("Consolas",12,FontStyle.Bold),
                ForeColor=AMBER, AutoSize=true,
                Location=new Point(20, H-60) };
            pnlModulo.Controls.Add(lblSecuencia);

            var btnReset = Btn(Idiomas.T("reset"), DIM, new Size(110,32));
            btnReset.Location = new Point(W-130, H-60);
            btnReset.Font = new Font("Consolas",9);
            pnlModulo.Controls.Add(btnReset);

            var botones = new Button[9];
            var colores = new Color[]{
                Color.FromArgb(180,50,50), Color.FromArgb(50,130,200), Color.FromArgb(50,180,80),
                Color.FromArgb(200,160,0), Color.FromArgb(150,50,180), Color.FromArgb(50,180,180),
                Color.FromArgb(200,100,50), Color.FromArgb(100,100,200), Color.FromArgb(180,180,50)};

            for (int i=0; i<9; i++)
            {
                int idx=i, row=i/3, col=i%3;
                var b = new Button {
                    Text=mb.Etiquetas[i],
                    Font=new Font("Consolas",20,FontStyle.Bold),
                    ForeColor=Color.White,
                    BackColor=colores[i],
                    FlatStyle=FlatStyle.Flat,
                    Location=new Point(ox+col*(btnSz+gap), oy+row*(btnSz+gap)),
                    Size=new Size(btnSz,btnSz),
                    Cursor=Cursors.Hand };
                b.FlatAppearance.BorderColor = Color.FromArgb(50,50,50);
                b.FlatAppearance.BorderSize = 2;
                botones[i] = b;

                b.Click += (s,e) => {
                    if (b.BackColor == Color.FromArgb(40,40,40)) return;
                    presionados.Add(idx);
                    b.BackColor = Color.FromArgb(40,40,40);
                    b.ForeColor = DIM;
                    lblSecuencia.Text = Idiomas.T("orden")+" " + string.Join(" → ", presionados.ConvertAll(x => mb.Etiquetas[x]));

                    if (presionados.Count == 9)
                    {
                        string resp = string.Join(",", presionados);
                        if (_gestor.Actual()?.Validar(resp) ?? false) AciertoModulo();
                        else { FalloModulo(Idiomas.T("errorOrden")); presionados.Clear();
                            foreach(var btn in botones) { btn.BackColor=colores[Array.IndexOf(botones,btn)]; btn.ForeColor=Color.White; }
                            lblSecuencia.Text=Idiomas.T("orden")+" "; }
                    }
                };
                pnlModulo.Controls.Add(b);
            }

            btnReset.Click += (s,e) => {
                presionados.Clear();
                for (int i=0;i<9;i++){botones[i].BackColor=colores[i];botones[i].ForeColor=Color.White;}
                lblSecuencia.Text=Idiomas.T("orden")+" ";
            };
        }

        // ════════════════════════════════════════════════════════
        //  MÓDULO PATRÓN (Memoria - Simon Says)
        // ════════════════════════════════════════════════════════
        void BuildPatron(ModuloPatron mp)
        {
            int W = pnlModulo.Width, H = pnlModulo.Height;
            int btnSz = 120, gap = 24;
            int ox = W/2 - (2*(btnSz+gap))/2 + gap/2;
            int oy = H/2 - btnSz - 12;

            var lblFase = new Label {
                Text=Idiomas.T("observa"),
                Font=new Font("Consolas",16,FontStyle.Bold),
                ForeColor=AMBER, AutoSize=true,
                Location=new Point(W/2-60, 16) };
            pnlModulo.Controls.Add(lblFase);

            var lblProgreso = new Label {
                Text="", Font=new Font("Consolas",11), ForeColor=DIM,
                AutoSize=true, Location=new Point(W/2-100, 48) };
            pnlModulo.Controls.Add(lblProgreso);

            var coloresBtn = ModuloPatron.Colores;
            var names = ModuloPatron.NombresColores;
            var btns = new Button[4];
            bool enFaseRepetir = false;
            var respuestaUsuario = new List<int>();

            for (int i=0;i<4;i++)
            {
                int idx=i, r=i/2, c=i%2;
                var b=new Button {
                    Font=new Font("Consolas",14,FontStyle.Bold),
                    ForeColor=Color.White, BackColor=Color.FromArgb(
                        coloresBtn[i].R/3, coloresBtn[i].G/3, coloresBtn[i].B/3),
                    FlatStyle=FlatStyle.Flat,
                    Location=new Point(ox+c*(btnSz+gap), oy+r*(btnSz+gap)),
                    Size=new Size(btnSz,btnSz), Cursor=Cursors.Hand, Enabled=false };
                b.FlatAppearance.BorderColor=Color.FromArgb(50,50,50);
                b.FlatAppearance.BorderSize=3;
                btns[i]=b;

                b.Click += (s,e) => {
                    if (!enFaseRepetir) return;
                    Flash(btns[idx], coloresBtn[idx], 150);
                    respuestaUsuario.Add(idx);
                    lblProgreso.Text=$"{respuestaUsuario.Count}/{mp.Patron.Count}";

                    if (respuestaUsuario.Count == mp.Patron.Count)
                    {
                        string resp=string.Join("",respuestaUsuario.ConvertAll(x=>names[x]));
                        if (_gestor.Actual()?.Validar(resp)??false) AciertoModulo();
                        else {
                            FalloModulo(Idiomas.T("errorPatron"));
                            respuestaUsuario.Clear();
                            enFaseRepetir=false;
                            lblFase.Text=Idiomas.T("observa");
                            lblFase.ForeColor=AMBER;
                            foreach(var bb in btns) bb.Enabled=false;
                            var t2=new System.Windows.Forms.Timer{Interval=800};
                            t2.Tick+=(_,__)=>{t2.Stop();MostrarPatron(mp,btns,coloresBtn,()=>{enFaseRepetir=true;lblFase.Text=Idiomas.T("repite");lblFase.ForeColor=GREEN;foreach(var bb in btns)bb.Enabled=true;});};
                            t2.Start();
                        }
                    }
                };
                pnlModulo.Controls.Add(b);
            }

            // Mostrar patrón automáticamente al cargar
            var tStart=new System.Windows.Forms.Timer{Interval=700};
            tStart.Tick+=(_,__)=>{tStart.Stop();
                MostrarPatron(mp,btns,coloresBtn,()=>{
                    enFaseRepetir=true;
                    lblFase.Text=Idiomas.T("repite"); lblFase.ForeColor=GREEN;
                    foreach(var bb in btns) bb.Enabled=true;
                });};
            tStart.Start();
        }

        void MostrarPatron(ModuloPatron mp, Button[] btns, Color[] cols, Action onDone)
        {
            int i=0;
            var t=new System.Windows.Forms.Timer{Interval=600};
            t.Tick+=(s,e)=>{
                if(i>0) btns[mp.Patron[i-1]].BackColor=Color.FromArgb(cols[mp.Patron[i-1]].R/3,cols[mp.Patron[i-1]].G/3,cols[mp.Patron[i-1]].B/3);
                if(i<mp.Patron.Count){Flash(btns[mp.Patron[i]],cols[mp.Patron[i]],400);i++;}
                else{t.Stop();var td=new System.Windows.Forms.Timer{Interval=500};td.Tick+=(_,__)=>{td.Stop();onDone?.Invoke();};td.Start();}
            };
            t.Start();
        }

        void Flash(Button b, Color c, int ms)
        {
            b.BackColor=c;
            var t=new System.Windows.Forms.Timer{Interval=ms};
            t.Tick+=(_,__)=>{t.Stop();b.BackColor=Color.FromArgb(c.R/3,c.G/3,c.B/3);};
            t.Start();
        }

        // ════════════════════════════════════════════════════════
        //  MÓDULO TECLADO
        // ════════════════════════════════════════════════════════
        void BuildTeclado(ModuloTeclado mt)
        {
            int W=pnlModulo.Width, H=pnlModulo.Height, cx=W/2;

            var lblEcuacion=new Label{
                Text=mt.Ecuacion, Font=new Font("Consolas",28,FontStyle.Bold),
                ForeColor=GREEN, AutoSize=true};
            lblEcuacion.Location=new Point(cx-lblEcuacion.PreferredWidth/2, H/2-140);

            var lblSub=new Label{
                Text=Idiomas.T("tecladoInstr"),Font=new Font("Consolas",11),
                ForeColor=DIM,AutoSize=true};
            lblSub.Location=new Point(cx-lblSub.PreferredWidth/2,lblEcuacion.Bottom+12);

            var display=new Label{
                Text="", Font=new Font("Consolas",30,FontStyle.Bold),
                ForeColor=Color.White, BackColor=Color.FromArgb(20,20,20),
                BorderStyle=BorderStyle.FixedSingle, TextAlign=ContentAlignment.MiddleRight,
                Location=new Point(cx-150, lblSub.Bottom+20), Size=new Size(300,56)};

            // Teclado numérico visual
            int bW=80,bH=60,bGap=8;
            int kx=cx-((3*bW+2*bGap)/2), ky=display.Bottom+16;
            var digits=new[]{new[]{7,8,9},new[]{4,5,6},new[]{1,2,3}};

            foreach(var row in digits)
            {
                int rowIdx=Array.IndexOf(digits,row);
                foreach(int d in row)
                {
                    int dd=d, colIdx=Array.IndexOf(row,d);
                    var b=new Button{
                        Text=dd.ToString(), Font=new Font("Consolas",16,FontStyle.Bold),
                        ForeColor=Color.White, BackColor=Color.FromArgb(25,25,25),
                        FlatStyle=FlatStyle.Flat,
                        Location=new Point(kx+colIdx*(bW+bGap), ky+rowIdx*(bH+bGap)),
                        Size=new Size(bW,bH), Cursor=Cursors.Hand};
                    b.FlatAppearance.BorderColor=Color.FromArgb(0,80,40);
                    b.Click+=(_,__)=>{if(display.Text.Length<6)display.Text+=dd.ToString();};
                    pnlModulo.Controls.Add(b);
                }
            }

            // 0
            var b0=new Button{Text="0",Font=new Font("Consolas",16,FontStyle.Bold),
                ForeColor=Color.White,BackColor=Color.FromArgb(25,25,25),FlatStyle=FlatStyle.Flat,
                Location=new Point(kx+bW+bGap, ky+3*(bH+bGap)),Size=new Size(bW,bH),Cursor=Cursors.Hand};
            b0.FlatAppearance.BorderColor=Color.FromArgb(0,80,40);
            b0.Click+=(_,__)=>{if(display.Text.Length<6)display.Text+="0";};

            var bDel=new Button{Text="⌫",Font=new Font("Consolas",16,FontStyle.Bold),
                ForeColor=RED,BackColor=Color.FromArgb(25,25,25),FlatStyle=FlatStyle.Flat,
                Location=new Point(kx+2*(bW+bGap),ky+3*(bH+bGap)),Size=new Size(bW,bH),Cursor=Cursors.Hand};
            bDel.FlatAppearance.BorderColor=RED;
            bDel.Click+=(_,__)=>{if(display.Text.Length>0)display.Text=display.Text[..^1];};

            var bOk=new Button{Text=Idiomas.T("confirmar"),Font=new Font("Consolas",13,FontStyle.Bold),
                ForeColor=GREEN,BackColor=Color.FromArgb(15,15,15),FlatStyle=FlatStyle.Flat,
                Location=new Point(cx-75,ky+4*(bH+bGap)+8),Size=new Size(150,46),Cursor=Cursors.Hand};
            bOk.FlatAppearance.BorderColor=GREEN;
            bOk.Click+=(_,__)=>{
                if(string.IsNullOrEmpty(display.Text))return;
                if(_gestor.Actual()?.Validar(display.Text)??false)AciertoModulo();
                else{FalloModulo(Idiomas.T("incorrecto"));display.Text="";}
            };

            pnlModulo.Controls.AddRange(new Control[]{lblEcuacion,lblSub,display,b0,bDel,bOk});
        }

        // ════════════════════════════════════════════════════════
        //  MÓDULO SÍMBOLOS (Drag or click to order)
        // ════════════════════════════════════════════════════════
        void BuildSimbolos(ModuloSimbolos ms)
        {
            int W=pnlModulo.Width, H=pnlModulo.Height, cx=W/2;
            var orden=new List<string>();

            var lbl=new Label{Text=Idiomas.T("seleccionaSimbolos"),
                Font=new Font("Consolas",12),ForeColor=Color.FromArgb(180,180,180),
                AutoSize=true};
            lbl.Location=new Point(cx-lbl.PreferredWidth/2,20);

            var lblOrden=new Label{Text=Idiomas.T("seleccionados")+" ",
                Font=new Font("Consolas",13,FontStyle.Bold),ForeColor=AMBER,
                AutoSize=true,Location=new Point(cx-200,H-80)};

            var btnConf=Btn(Idiomas.T("confirmar"),GREEN,new Size(160,40));
            btnConf.Location=new Point(cx+100,H-86);
            btnConf.Click+=(_,__)=>{
                string resp=string.Join("",orden);
                if(_gestor.Actual()?.Validar(resp)??false)AciertoModulo();
                else{FalloModulo(Idiomas.T("errorOrden"));orden.Clear();
                    lblOrden.Text=Idiomas.T("seleccionados")+" ";
                    foreach(Control c in pnlModulo.Controls)
                        if(c is Button b&&b.Tag?.ToString()=="sim"){b.BackColor=Color.FromArgb(25,25,25);b.Enabled=true;}}
            };

            var btnClear=Btn(Idiomas.T("limpiar"),DIM,new Size(120,40));
            btnClear.Font=new Font("Consolas",10,FontStyle.Bold);
            btnClear.Location=new Point(cx-60,H-86);
            btnClear.Click+=(_,__)=>{orden.Clear();lblOrden.Text=Idiomas.T("seleccionados")+" ";
                foreach(Control c in pnlModulo.Controls)
                    if(c is Button b&&b.Tag?.ToString()=="sim"){b.BackColor=Color.FromArgb(25,25,25);b.Enabled=true;}};

            pnlModulo.Controls.AddRange(new Control[]{lbl,lblOrden,btnConf,btnClear});

            int bSz=100, gap=20;
            int total=ms.Simbolos.Length;
            int ox=cx-(total*(bSz+gap)-gap)/2;
            var rndColors=new Color[]{Color.FromArgb(180,50,50),Color.FromArgb(50,130,200),
                Color.FromArgb(50,180,80),Color.FromArgb(200,160,0),Color.FromArgb(150,50,180)};

            for(int i=0;i<total;i++)
            {
                int idx=i;
                string sym=ms.Simbolos[i];
                var b=new Button{
                    Text=sym, Tag="sim",
                    Font=new Font("Consolas",32,FontStyle.Bold),
                    ForeColor=Color.White, BackColor=Color.FromArgb(25,25,25),
                    FlatStyle=FlatStyle.Flat,
                    Location=new Point(ox+i*(bSz+gap), H/2-60),
                    Size=new Size(bSz,bSz), Cursor=Cursors.Hand};
                b.FlatAppearance.BorderColor=rndColors[i%rndColors.Length];
                b.FlatAppearance.BorderSize=2;
                b.Click+=(_,__)=>{
                    if(!orden.Contains(sym)){
                        orden.Add(sym);
                        b.BackColor=Color.FromArgb(0,80,40);
                        lblOrden.Text=Idiomas.T("seleccionados")+" "+string.Join(" ",orden);
                    }
                };
                pnlModulo.Controls.Add(b);
            }
        }

        // ════════════════════════════════════════════════════════
        //  MÓDULO FRECUENCIA (slider)
        // ════════════════════════════════════════════════════════
        void BuildFrecuencia(ModuloFrecuencia mf)
        {
            int W=pnlModulo.Width, H=pnlModulo.Height, cx=W/2;

            var lbl=new Label{Text=Idiomas.T("frecuenciaInstr"),
                Font=new Font("Consolas",13),ForeColor=Color.FromArgb(180,180,180),
                AutoSize=true};
            lbl.Location=new Point(cx-lbl.PreferredWidth/2,24);

            var lblDisplay=new Label{
                Text=$"{mf.Min} MHz",
                Font=new Font("Consolas",36,FontStyle.Bold),ForeColor=GREEN,
                AutoSize=true};
            lblDisplay.Location=new Point(cx-120,H/2-80);

            var pnlSignal=new Panel{
                BackColor=Color.FromArgb(20,20,20),
                Location=new Point(cx-200,H/2+20),
                Size=new Size(400,12),
                BorderStyle=BorderStyle.None};

            var pnlFill=new Panel{
                BackColor=Color.FromArgb(0,100,50),
                Location=new Point(0,0),Size=new Size(0,12)};
            pnlSignal.Controls.Add(pnlFill);

            var slider=new TrackBar{
                Minimum=mf.Min, Maximum=mf.Max, Value=mf.Min,
                TickFrequency=2, LargeChange=1, SmallChange=1,
                Location=new Point(cx-250,H/2+42), Width=500,
                BackColor=Color.FromArgb(17,17,17)};

            var lblMin=new Label{Text=$"{mf.Min}",Font=new Font("Consolas",10),ForeColor=DIM,AutoSize=true};
            lblMin.Location=new Point(cx-250,H/2+80);
            var lblMax=new Label{Text=$"{mf.Max}",Font=new Font("Consolas",10),ForeColor=DIM,AutoSize=true};
            lblMax.Location=new Point(cx+220,H/2+80);

            var btnConf=Btn(Idiomas.T("confirmar"),GREEN,new Size(200,46));
            btnConf.Location=new Point(cx-100,H/2+110);

            slider.ValueChanged+=(_,__)=>{
                lblDisplay.Text=$"{slider.Value} MHz";
                lblDisplay.Location=new Point(cx-lblDisplay.PreferredWidth/2,H/2-80);
                int pct=(slider.Value-mf.Min)*100/(mf.Max-mf.Min);
                pnlFill.Width=pct*400/100;
                // Color se vuelve más verde cuando se acerca
                int dist=Math.Abs(slider.Value-mf.FrecuenciaCorrecta);
                if(dist==0) pnlFill.BackColor=GREEN;
                else if(dist<=2) pnlFill.BackColor=Color.FromArgb(100,220,0);
                else if(dist<=5) pnlFill.BackColor=AMBER;
                else pnlFill.BackColor=Color.FromArgb(0,100,50);
            };

            btnConf.Click+=(_,__)=>{
                if(_gestor.Actual()?.Validar(slider.Value.ToString())??false) AciertoModulo();
                else FalloModulo(Idiomas.T("errorFrecuencia"));
            };

            pnlModulo.Controls.AddRange(new Control[]{lbl,lblDisplay,pnlSignal,slider,lblMin,lblMax,btnConf});
        }

        // ════════════════════════════════════════════════════════
        //  LÓGICA CENTRAL
        // ════════════════════════════════════════════════════════
        void AciertoModulo()
        {
            int bonus=_segundos*2;
            _gestor.RegistrarAcierto(bonus);
            ActualizarPuntaje();
            ActualizarDigitos();
            var m=_gestor.Actual();
            lblFeedback.Text=$"{Idiomas.T("correcto")}   {Idiomas.T("digitoObtenido")} {m?.DigitoAportado}";
            lblFeedback.ForeColor=GREEN;

            if(_gestor.TodosResueltos())
            {
                _timer.Stop();
                var t=new System.Windows.Forms.Timer{Interval=1200};
                t.Tick+=(_,__)=>{t.Stop();
                    var fp=new FormPanel(_gestor.CodigoFinal(),_gestor.PuntajeTotal,
                        TimeSpan.FromSeconds(_segundos),_nombre);
                    fp.FormClosed+=(__,___)=>Close();fp.Show();Hide();};
                t.Start();
            }
            else
            {
                var t=new System.Windows.Forms.Timer{Interval=1300};
                t.Tick+=(_,__)=>{t.Stop();_gestor.Siguiente();LoadModulo();};
                t.Start();
            }
        }

        void FalloModulo(string msg)
        {
            _intentos--;
            _gestor.Penalizar(20);
            _segundos=Math.Max(0,_segundos-30);
            ActualizarPuntaje();
            ActualizarTimer();
            lblFeedback.Text=$"{Idiomas.T("incorrecto")}  {msg}  ({Idiomas.T("penalizacion")})";
            lblFeedback.ForeColor=RED;
            if(_intentos<=0){_intentos=2;MostrarPista();}
            ActualizarIntentos();
        }

        void MostrarPista()
        {
            _gestor.Penalizar(10);
            _segundos=Math.Max(0,_segundos-30);
            ActualizarTimer(); ActualizarPuntaje();
            string p=_gestor.Actual()?.ObtenerPista()??"";
            lblFeedback.Text=$"💡 {p}";
            lblFeedback.ForeColor=AMBER;
        }

        void MostrarDerrota()
        {
            _timer?.Stop();
            var fd=new FormDerrota(_gestor.IndiceActual+1,_gestor.PuntajeTotal);
            fd.FormClosed+=(_,__)=>Close(); fd.Show(); Hide();
        }

        void StartTimer()
        {
            _timer=new System.Windows.Forms.Timer{Interval=1000};
            _timer.Tick+=(_,__)=>{_segundos--;ActualizarTimer();if(_segundos<=0){_timer.Stop();MostrarDerrota();}};
            _timer.Start();
        }

        void ActualizarTimer()
        {
            if(lblTimer==null)return;
            lblTimer.Text=$"{_segundos/60:D2}:{_segundos%60:D2}";
            lblTimer.ForeColor=_segundos<300?RED:RED;
        }
        void ActualizarPuntaje() { if(lblPuntaje!=null) lblPuntaje.Text=Idiomas.T("puntaje")+" "+_gestor.PuntajeTotal; }
        void ActualizarIntentos() { if(lblIntentos!=null) lblIntentos.Text=Idiomas.T("intentos")+" "+_intentos; }
        void ActualizarDigitos()
        {
            for(int i=0;i<6;i++)
            {
                if(lblDigitos[i]==null)continue;
                if(i<_gestor.Digitos.Count){lblDigitos[i].Text=$"[{_gestor.Digitos[i]}]";lblDigitos[i].ForeColor=GREEN;}
                else{lblDigitos[i].Text="[ _ ]";lblDigitos[i].ForeColor=DIM;}
            }
        }

        Button Btn(string t,Color c,Size sz)=>new Button{
            Text=t,Font=new Font("Consolas",11,FontStyle.Bold),ForeColor=c,
            BackColor=Color.FromArgb(15,15,15),FlatStyle=FlatStyle.Flat,
            FlatAppearance={BorderColor=c,BorderSize=1},Size=sz,Cursor=Cursors.Hand};

        string ColorCableTexto(string color) => Idiomas.T("color" + color);

        protected override void OnFormClosing(FormClosingEventArgs e){_timer?.Stop();base.OnFormClosing(e);}
    }
}
