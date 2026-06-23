using System;
using BombaGame.Servicios;

namespace BombaGame.Modelos
{
    /// <summary>Módulo 6: Sintoniza la frecuencia correcta con un slider.</summary>
    public class ModuloFrecuencia : ModuloBase
    {
        public int FrecuenciaCorrecta { get; private set; }
        public int Min { get; } = 88;
        public int Max { get; } = 108;

        public ModuloFrecuencia()
        {
            Tipo = TipoModulo.Frecuencia;
            DigitoAportado = "5";
            PuntajeBase = 90;
            FrecuenciaCorrecta = new Random().Next(Min, Max + 1);
        }

        public override string NombreClave => "modFrecuencia";
        public override string InstruccionClave => "frecuenciaInstr";

        public override bool Validar(string respuesta)
        {
            bool ok = int.TryParse(respuesta.Trim(), out int v) && v == FrecuenciaCorrecta;
            if (ok) Resuelto = true;
            return ok;
        }
        public override string ObtenerPista() =>
            string.Format(Idiomas.T("pistaFrecuencia"), FrecuenciaCorrecta);
    }
}
