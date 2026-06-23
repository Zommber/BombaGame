namespace BombaGame.Modelos
{
    public enum TipoModulo { Patron, Botones, Cables, Teclado, Simbolos, Frecuencia }

    public abstract class ModuloBase
    {
        public TipoModulo Tipo { get; protected set; }
        public string DigitoAportado { get; protected set; } = "0";
        public bool Resuelto { get; protected set; }
        public int PuntajeBase { get; protected set; } = 100;
        public abstract string NombreClave { get; }
        public abstract string InstruccionClave { get; }
        public abstract bool Validar(string respuesta);
        public abstract string ObtenerPista();
    }
}
