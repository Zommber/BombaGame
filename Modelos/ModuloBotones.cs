using System;
using System.Collections.Generic;
using BombaGame.Servicios;

namespace BombaGame.Modelos
{
    /// <summary>Módulo 3: Presiona botones en el orden correcto.</summary>
    public class ModuloBotones : ModuloBase
    {
        public int FilasBotones { get; } = 3;
        public int ColsBotones { get; } = 3;
        public List<int> OrdenCorrecto { get; private set; } = new();
        public string[] Etiquetas { get; private set; }

        public ModuloBotones()
        {
            Tipo = TipoModulo.Botones;
            DigitoAportado = "2";
            PuntajeBase = 130;
            var rnd = new Random();
            Etiquetas = new string[9];
            var symbols = new[] { "α", "β", "γ", "δ", "ε", "ζ", "η", "θ", "ι" };
            var perm = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
            for (int i = perm.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (perm[i], perm[j]) = (perm[j], perm[i]);
            }
            for (int i = 0; i < 9; i++) Etiquetas[i] = symbols[perm[i]];
            var simbolosPrimero = new[] { "α", "γ", "ε", "η", "ι" };
            var simbolosDespues = new[] { "β", "δ", "ζ", "θ" };

            foreach (var s in simbolosPrimero)
                OrdenCorrecto.Add(Array.IndexOf(Etiquetas, s));

            foreach (var s in simbolosDespues)
                OrdenCorrecto.Add(Array.IndexOf(Etiquetas, s));
        }

        public override string NombreClave => "modBotones";
        public override string InstruccionClave => "botonesInstr";

        public override bool Validar(string respuesta)
        {
            var partes = respuesta.Trim().Split(',');
            if (partes.Length != OrdenCorrecto.Count) return false;
            for (int i = 0; i < OrdenCorrecto.Count; i++)
                if (!int.TryParse(partes[i].Trim(), out int v) || v != OrdenCorrecto[i]) return false;
            Resuelto = true;
            return true;
        }
        public override string ObtenerPista() =>
            Idiomas.T("pistaBotones");
    }
}
