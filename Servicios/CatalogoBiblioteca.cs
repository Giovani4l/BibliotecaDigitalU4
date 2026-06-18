using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BibliotecaDigital.Modelos;

namespace BibliotecaDigital.Servicios
{
    /// <summary>
    /// Catálogo que maneja la colección completa de publicaciones.
    /// Trabaja con la clase BASE <see cref="Publicacion"/> para poder
    /// contener Libros, Revistas y Artículos en una sola lista.
    /// Herencia en acción: List&lt;Publicacion&gt; es heterogénea.
    /// </summary>
    public class CatalogoBiblioteca
    {
        private readonly List<Publicacion> _coleccion = new();
        private int _siguienteId = 1;

        public IReadOnlyList<Publicacion> Coleccion => _coleccion;

        // ── CRUD ────────────────────────────────────────────────────

        public (bool ok, string msg) Agregar(Publicacion p)
        {
            p.Id = _siguienteId++;
            var errores = p.Validar();                   // virtual → polimorfismo
            if (errores.Count > 0)
                return (false, string.Join("; ", errores));
            _coleccion.Add(p);
            return (true, $"'{p.Titulo}' agregado con ID {p.Id}.");
        }

        public bool Eliminar(int id)
        {
            var p = _coleccion.FirstOrDefault(x => x.Id == id);
            if (p is null) return false;
            _coleccion.Remove(p);
            return true;
        }

        public Publicacion? BuscarPorId(int id) =>
            _coleccion.FirstOrDefault(x => x.Id == id);

        public List<Publicacion> BuscarPorTitulo(string titulo) =>
            _coleccion.Where(p => p.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Publicacion> FiltrarPorTipo<T>() where T : Publicacion =>
            _coleccion.OfType<T>().Cast<Publicacion>().ToList();

        // ── INFORMES (usan herencia: operan sobre Publicacion) ───────

        public string GenerarCatalogoCompleto()
        {
            if (!_coleccion.Any()) return "El catálogo está vacío.";
            var sb = new StringBuilder();
            sb.AppendLine("╔══════════════════════════════════════════════╗");
            sb.AppendLine("║       CATÁLOGO BIBLIOTECA DIGITAL            ║");
            sb.AppendLine($"║       {DateTime.Now:dd/MM/yyyy HH:mm}                       ║");
            sb.AppendLine("╚══════════════════════════════════════════════╝\n");

            foreach (var grp in _coleccion.GroupBy(p => p.GetType().Name).OrderBy(g => g.Key))
            {
                sb.AppendLine($"── {grp.Key.ToUpper()}S ({grp.Count()}) ──────────────────────────");
                foreach (var p in grp.OrderBy(x => x.Titulo))
                    sb.AppendLine($"  [{p.Id:D3}] {p.Titulo} ({p.Anio}) — {p.ClasificarPorEdad()} — {(p.Disponible ? "Disponible" : "Prestado")}");
                sb.AppendLine();
            }

            sb.AppendLine($"Total: {_coleccion.Count} publicación(es)  |  " +
                          $"Disponibles: {_coleccion.Count(p => p.Disponible)}  |  " +
                          $"Prestadas: {_coleccion.Count(p => !p.Disponible)}");
            return sb.ToString();
        }

        public string GenerarFichaCompleta(int id)
        {
            var p = BuscarPorId(id);
            return p is null ? $"No se encontró la publicación con ID {id}."
                             : p.GenerarFicha();    // virtual → polimorfismo
        }

        public void CargarDemostracion()
        {
            // Herencia en acción: mezclamos tipos en la misma colección
            var datos = new List<Publicacion>
            {
                new Libro(0,"Cien años de soledad","Sudamericana",1967,"9780307474728","Ficción")
                    { Autores=new(){"Gabriel García Márquez"}, Edicion=1, NumPaginas=471, TieneEbook=true, Ubicacion="A-12", Idioma="Español" },

                new Libro(0,"Clean Code","Prentice Hall",2008,"9780132350884","Tecnología")
                    { Autores=new(){"Robert C. Martin"}, Edicion=1, NumPaginas=464, TieneEbook=true, Ubicacion="B-07", Idioma="Inglés" },

                new Libro(0,"Don Quijote de la Mancha","Francisco de Robles",1605,"9789561318274","Clásico")
                    { Autores=new(){"Miguel de Cervantes"}, Edicion=4, NumPaginas=863, Ubicacion="A-01", NumCapitulos=52 },

                new Revista(0,"National Geographic","Nat Geo",2024,"0027-9358",8,256)
                    { Periodicidad="Mensual", Tematica="Ciencia y Naturaleza", NumPaginas=128, Ubicacion="R-03", FechaVencimiento=DateTime.Today.AddMonths(3) },

                new Revista(0,"Scientific American","Springer",2023,"0036-8733",12,329)
                    { Periodicidad="Mensual", Tematica="Ciencia", NumPaginas=96, Ubicacion="R-01", Disponible=false },

                new Articulo(0,"Inteligencia Artificial en Medicina","Elsevier",2024,"10.1016/j.artmed.2024.01","Investigación")
                    { Autores=new(){"María López","Carlos Ruiz"}, Resumen="Revisión sistemática sobre el uso de IA en diagnóstico médico.", PalabrasClave=new(){"IA","Medicina","Diagnóstico"}, NumPaginas=18, AccesoAbierto=true, RevistaOrigen="Artificial Intelligence in Medicine" },

                new Articulo(0,"Cambio Climático y Biodiversidad","Nature",2023,"10.1038/s41586-023-0001","Revisión")
                    { Autores=new(){"Ana Martínez","Pedro Sánchez","Laura Gómez"}, Resumen="Análisis del impacto del cambio climático en ecosistemas tropicales.", PalabrasClave=new(){"Clima","Biodiversidad","Ecosistemas"}, NumPaginas=22, RevistaOrigen="Nature" },
            };

            _coleccion.Clear(); _siguienteId = 1;
            foreach (var p in datos) Agregar(p);
        }
    }

    /// <summary>Gestiona los préstamos de publicaciones.</summary>
    public class GestorPrestamos
    {
        private readonly List<Prestamo> _prestamos = new();
        private int _idPrestamo = 1;

        public IReadOnlyList<Prestamo> Prestamos => _prestamos;

        public (bool ok, string msg) Prestar(Publicacion p, string lector)
        {
            if (!p.Disponible) return (false, $"'{p.Titulo}' no está disponible.");
            p.Disponible = false;
            _prestamos.Add(new Prestamo
            {
                Id = _idPrestamo++, PublicacionId = p.Id, TituloPublicacion = p.Titulo,
                TipoPublicacion = p.GetType().Name, NombreLector = lector,
                FechaPrestamo = DateTime.Now, FechaDevolucionEsperada = DateTime.Now.AddDays(14)
            });
            return (true, $"'{p.Titulo}' prestado a {lector}.");
        }

        public (bool ok, string msg) Devolver(Publicacion p)
        {
            var prestamo = _prestamos.FirstOrDefault(x => x.PublicacionId == p.Id && x.FechaDevolucion is null);
            if (prestamo is null) return (false, "No hay préstamo activo para esta publicación.");
            p.Disponible = true;
            prestamo.FechaDevolucion = DateTime.Now;
            return (true, $"'{p.Titulo}' devuelto correctamente.");
        }

        public string GenerarReportePrestamos()
        {
            if (!_prestamos.Any()) return "No hay préstamos registrados.";
            var sb = new StringBuilder();
            sb.AppendLine("══ REPORTE DE PRÉSTAMOS ══════════════════════════");
            foreach (var pr in _prestamos.OrderByDescending(x => x.FechaPrestamo))
            {
                string estado = pr.FechaDevolucion.HasValue ? "Devuelto" :
                                DateTime.Now > pr.FechaDevolucionEsperada ? "Vencido" : "Activo";
                sb.AppendLine($"  [{pr.Id:D3}] {pr.TipoPublicacion}: '{pr.TituloPublicacion}'");
                sb.AppendLine($"       Lector: {pr.NombreLector}  |  Préstamo: {pr.FechaPrestamo:dd/MM/yy}  |  Estado: {estado}");
            }
            return sb.ToString();
        }
    }

    public class Prestamo
    {
        public int      Id                      { get; init; }
        public int      PublicacionId           { get; init; }
        public string   TituloPublicacion       { get; init; } = string.Empty;
        public string   TipoPublicacion         { get; init; } = string.Empty;
        public string   NombreLector            { get; init; } = string.Empty;
        public DateTime FechaPrestamo           { get; init; }
        public DateTime FechaDevolucionEsperada { get; init; }
        public DateTime? FechaDevolucion        { get; set; }
    }
}
