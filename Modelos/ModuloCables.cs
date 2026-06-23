using System;
using System.Collections.Generic;
using BombaGame.Servicios;

namespace BombaGame.Modelos
{
    /// <summary>Módulo 2: Corta los cables correctos según pistas lógicas.</summary>
    public class ModuloCables : ModuloBase
    {
        public List<Cable> Cables { get; private set; } = new();
        public List<int> OrdenCorte { get; private set; } = new(); // índices a cortar en orden

        public ModuloCables()
        {
            Tipo = TipoModulo.Cables;
            DigitoAportado = "7";
            PuntajeBase = 120;
            GenerarCables();
        }

        private void GenerarCables()
        {
            var colores = new[] {"ROJO","AZUL","VERDE","AMARILLO","BLANCO","NARANJA"};
            var rnd = new Random();
            int n = rnd.Next(5, 7);
            var usados = new List<string>(colores);
            for (int i = 0; i < n; i++)
            {
                int idx = rnd.Next(usados.Count);
                Cables.Add(new Cable { Color = usados[idx], Indice = i });
                usados.RemoveAt(idx);
            }
            // Regla: cortar en orden los que NO son azul ni blanco, de arriba hacia abajo
            for (int i = 0; i < Cables.Count; i++)
                if (Cables[i].Color != "AZUL" && Cables[i].Color != "BLANCO")
                    OrdenCorte.Add(i);
            if (OrdenCorte.Count == 0) OrdenCorte.Add(0);
        }

        public override string NombreClave => "modCables";
        public override string InstruccionClave => "cablesInstr";

        public override bool Validar(string respuesta)
        {
            // respuesta = índices cortados separados por coma en orden
            var partes = respuesta.Trim().Split(',');
            if (partes.Length != OrdenCorte.Count) return false;
            for (int i = 0; i < OrdenCorte.Count; i++)
                if (!int.TryParse(partes[i].Trim(), out int v) || v != OrdenCorte[i]) return false;
            Resuelto = true;
            return true;
        }
        public override string ObtenerPista() =>
            Idiomas.T("pistaCables");
    }

    public class Cable
    {
        public string Color { get; set; } = "";
        public int Indice { get; set; }
        public bool Cortado { get; set; }
        public System.Drawing.Color ColorVisual => Color switch
        {
            "ROJO"     => System.Drawing.Color.FromArgb(220, 50, 50),
            "AZUL"     => System.Drawing.Color.FromArgb(50, 130, 220),
            "VERDE"    => System.Drawing.Color.FromArgb(50, 200, 80),
            "AMARILLO" => System.Drawing.Color.FromArgb(240, 200, 0),
            "BLANCO"   => System.Drawing.Color.FromArgb(220, 220, 220),
            "NARANJA"  => System.Drawing.Color.FromArgb(240, 130, 30),
            _          => System.Drawing.Color.Gray
        };
    }
}
