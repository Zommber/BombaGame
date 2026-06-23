using System.Collections.Generic;

namespace BombaGame.Modelos
{
    public class GestorModulos
    {
        private readonly List<ModuloBase> _modulos = new();
        private int _idx = 0;

        public int PuntajeTotal { get; private set; }
        public List<string> Digitos { get; private set; } = new();
        public int Total => _modulos.Count;
        public int IndiceActual => _idx;

        public GestorModulos()
        {
            _modulos.Add(new ModuloCables());
            _modulos.Add(new ModuloBotones());
            _modulos.Add(new ModuloPatron());
            _modulos.Add(new ModuloTeclado());
            _modulos.Add(new ModuloSimbolos());
            _modulos.Add(new ModuloFrecuencia());
        }

        public ModuloBase Actual() => _idx < _modulos.Count ? _modulos[_idx] : null;
        public bool EsUltimo() => _idx >= _modulos.Count - 1;
        public bool TodosResueltos() => Digitos.Count >= _modulos.Count;

        public void RegistrarAcierto(int bonus = 0)
        {
            var m = Actual();
            if (m != null) { PuntajeTotal += m.PuntajeBase + bonus; Digitos.Add(m.DigitoAportado); }
        }
        public void Penalizar(int pts) => PuntajeTotal = System.Math.Max(0, PuntajeTotal - pts);
        public bool Siguiente() { if (_idx < _modulos.Count - 1) { _idx++; return true; } return false; }
        public string CodigoFinal() => string.Join("", Digitos);
        public List<ModuloBase> TodosLosModulos() => _modulos;
    }
}
