using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BombaGame.Servicios
{
    public class EntradaRanking
    {
        public string Nombre { get; set; } = "";
        public int Puntaje { get; set; }
        public TimeSpan TiempoRestante { get; set; }
        public DateTime Fecha { get; set; }
        public string Idioma { get; set; } = "es";
        public string TiempoFormateado =>
            $"{(int)TiempoRestante.TotalMinutes:D2}:{TiempoRestante.Seconds:D2}";
    }

    public class PersistenciaJuego
    {
        private readonly string _ruta;
        public PersistenciaJuego()
        {
            var carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BombaGame");
            Directory.CreateDirectory(carpeta);
            _ruta = Path.Combine(carpeta, "ranking.json");
        }
        public void GuardarPuntaje(string nombre, int puntaje, TimeSpan tiempo)
        {
            var lista = CargarRanking();
            lista.Add(new EntradaRanking { Nombre = nombre, Puntaje = puntaje,
                TiempoRestante = tiempo, Fecha = DateTime.Now, Idioma = Idiomas.Actual });
            lista.Sort((a, b) => b.Puntaje.CompareTo(a.Puntaje));
            if (lista.Count > 10) lista = lista.GetRange(0, 10);
            File.WriteAllText(_ruta, JsonSerializer.Serialize(lista,
                new JsonSerializerOptions { WriteIndented = true }));
        }
        public List<EntradaRanking> CargarRanking()
        {
            try
            {
                if (!File.Exists(_ruta)) return new();
                return JsonSerializer.Deserialize<List<EntradaRanking>>(File.ReadAllText(_ruta)) ?? new();
            }
            catch { return new(); }
        }
    }
}
