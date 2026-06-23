using System;
using System.Collections.Generic;
using BombaGame.Servicios;

namespace BombaGame.Modelos
{
    /// <summary>Módulo 1: Memoriza y repite una secuencia de colores.</summary>
    public class ModuloPatron : ModuloBase
    {
        public List<int> Patron { get; private set; } = new();
        public static readonly System.Drawing.Color[] Colores = {
            System.Drawing.Color.FromArgb(255,68,68),   // 0 rojo
            System.Drawing.Color.FromArgb(0,200,100),   // 1 verde
            System.Drawing.Color.FromArgb(0,140,255),   // 2 azul
            System.Drawing.Color.FromArgb(255,200,0),   // 3 amarillo
        };
        public static readonly string[] NombresColores = {"R","G","B","Y"};

        public ModuloPatron()
        {
            Tipo = TipoModulo.Patron;
            DigitoAportado = "3";
            PuntajeBase = 150;
            var rnd = new Random();
            int len = rnd.Next(4, 7);
            for (int i = 0; i < len; i++) Patron.Add(rnd.Next(0, 4));
        }

        public override string NombreClave => "modPatron";
        public override string InstruccionClave => "patronRepite";

        public override bool Validar(string respuesta)
        {
            string esperado = string.Join("", Patron.ConvertAll(i => NombresColores[i]));
            bool ok = respuesta.Trim().ToUpperInvariant() == esperado;
            if (ok) Resuelto = true;
            return ok;
        }
        public override string ObtenerPista() =>
            string.Format(Idiomas.T("pistaPatron"), string.Join(" → ", Patron.ConvertAll(i => NombresColores[i])));
    }
}
