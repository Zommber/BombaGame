using System;
using System.Collections.Generic;
using BombaGame.Servicios;

namespace BombaGame.Modelos
{
    /// <summary>Módulo 5: Ordena símbolos según una regla oculta.</summary>
    public class ModuloSimbolos : ModuloBase
    {
        public string[] Simbolos { get; private set; }
        public string[] OrdenCorrecto { get; private set; }
        public string Regla { get; private set; } = "";

        public ModuloSimbolos()
        {
            Tipo = TipoModulo.Simbolos;
            DigitoAportado = "4";
            PuntajeBase = 110;

            // Símbolos con valor numérico oculto — ordenar de menor a mayor
            var pares = new List<(string sym, int val)>
            {
                ("◆",8),("★",3),("▲",6),("●",1),("■",5),("♦",9),("♠",2),("♣",7)
            };
            var rnd = new Random();
            // tomar 5 aleatorios
            for (int i = pares.Count-1; i > 0; i--)
            {
                int j = rnd.Next(i+1);
                (pares[i], pares[j]) = (pares[j], pares[i]);
            }
            pares = pares.GetRange(0, 5);
            // mezclar para mostrar
            var mezclados = new List<(string,int)>(pares);
            for (int i = mezclados.Count-1; i > 0; i--)
            {
                int j = rnd.Next(i+1);
                (mezclados[i], mezclados[j]) = (mezclados[j], mezclados[i]);
            }
            Simbolos = mezclados.ConvertAll(p => p.Item1).ToArray();
            pares.Sort((a,b) => a.val.CompareTo(b.val));
            OrdenCorrecto = pares.ConvertAll(p => p.Item1).ToArray();
            Regla = Idiomas.T("seleccionaSimbolos");
        }

        public override string NombreClave => "modSimbolos";
        public override string InstruccionClave => "simbolosInstr";

        public override bool Validar(string respuesta)
        {
            string esperado = string.Join("", OrdenCorrecto);
            bool ok = respuesta.Trim().Replace(" ","") == esperado;
            if (ok) Resuelto = true;
            return ok;
        }
        public override string ObtenerPista() =>
            string.Format(Idiomas.T("pistaSimbolos"), string.Join(" → ", OrdenCorrecto));
    }
}
