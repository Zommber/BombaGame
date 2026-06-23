using System;
using BombaGame.Servicios;

namespace BombaGame.Modelos
{
    /// <summary>Módulo 4: Resuelve una ecuación e ingresa el resultado.</summary>
    public class ModuloTeclado : ModuloBase
    {
        public string Ecuacion { get; private set; } = "";
        private int _respuesta;

        public ModuloTeclado()
        {
            Tipo = TipoModulo.Teclado;
            DigitoAportado = "9";
            PuntajeBase = 100;
            var rnd = new Random();
            int a = rnd.Next(10, 50), b = rnd.Next(1, 20), c = rnd.Next(1, 10);
            _respuesta = a + b * c;
            Ecuacion = $"{a} + {b} × {c} = ?";
        }

        public override string NombreClave => "modTeclado";
        public override string InstruccionClave => "tecladoInstr";

        public override bool Validar(string respuesta)
        {
            bool ok = int.TryParse(respuesta.Trim(), out int v) && v == _respuesta;
            if (ok) Resuelto = true;
            return ok;
        }
        public override string ObtenerPista() =>
            string.Format(Idiomas.T("pistaTeclado"), _respuesta);
    }
}
