using System;
using System.Collections.Generic;

namespace BibliotecaDigital.Modelos
{
    // ══════════════════════════════════════════════════════════════════
    //  CLASE BASE:  Publicacion
    //  Agrupa todo lo que cualquier publicación de la biblioteca tiene
    //  en común: identificador, título, fecha, disponibilidad, etc.
    //  Las clases derivadas heredan estos miembros y añaden los suyos.
    // ══════════════════════════════════════════════════════════════════
    public class Publicacion
    {
        // ── Propiedades heredadas por Libro, Revista y Articulo ──────
        public int      Id          { get; set; }
        public string   Titulo      { get; set; } = string.Empty;
        public string   Editorial   { get; set; } = string.Empty;
        public int      Anio        { get; set; }
        public string   Idioma      { get; set; } = "Español";
        public bool     Disponible  { get; set; } = true;
        public int      NumPaginas  { get; set; }
        public string   Ubicacion   { get; set; } = string.Empty;   // estante / URL

        // Propiedad calculada (heredada, usable en subclases)
        public int AniosDesdePublicacion => DateTime.Today.Year - Anio;

        // ── Constructor de la clase base ─────────────────────────────
        public Publicacion() { }

        public Publicacion(int id, string titulo, string editorial, int anio)
        {
            Id        = id;
            Titulo    = titulo;
            Editorial = editorial;
            Anio      = anio;
        }

        // ── Métodos de la clase base (heredados) ─────────────────────

        /// <summary>
        /// Devuelve la categoría de la publicación según su edad.
        /// Heredado por todas las subclases.
        /// </summary>
        public string ClasificarPorEdad()
        {
            return AniosDesdePublicacion switch
            {
                <= 2  => "Reciente",
                <= 10 => "Moderno",
                <= 30 => "Clásico",
                _     => "Antiguo"
            };
        }

        /// <summary>
        /// Valida los datos comunes. Las subclases pueden llamar este
        /// método con base.Validar() y agregar sus propias reglas.
        /// </summary>
        public virtual List<string> Validar()
        {
            var errores = new List<string>();
            if (string.IsNullOrWhiteSpace(Titulo))
                errores.Add("El título es obligatorio.");
            if (Anio < 1450 || Anio > DateTime.Today.Year)
                errores.Add($"El año debe estar entre 1450 y {DateTime.Today.Year}.");
            if (NumPaginas < 1)
                errores.Add("El número de páginas debe ser mayor a cero.");
            return errores;
        }

        /// <summary>
        /// Genera un resumen textual. Sobrescrito (override) en cada subclase
        /// para añadir información propia del tipo.
        /// </summary>
        public virtual string GenerarFicha()
        {
            return $"[Publicación]\n" +
                   $"  ID       : {Id}\n" +
                   $"  Título   : {Titulo}\n" +
                   $"  Editorial: {Editorial}\n" +
                   $"  Año      : {Anio}  ({ClasificarPorEdad()})\n" +
                   $"  Páginas  : {NumPaginas}\n" +
                   $"  Idioma   : {Idioma}\n" +
                   $"  Estado   : {(Disponible ? "Disponible" : "Prestado")}\n" +
                   $"  Ubicación: {Ubicacion}";
        }

        // ToString hereda a las subclases también
        public override string ToString() => $"{Titulo} ({Anio}) — {GetType().Name}";
    }

    // ══════════════════════════════════════════════════════════════════
    //  CLASE DERIVADA 1:  Libro  :  Publicacion
    //  Hereda todo de Publicacion y añade: ISBN, autores, género,
    //  edición, número de capítulos y si tiene versión digital.
    // ══════════════════════════════════════════════════════════════════
    public class Libro : Publicacion
    {
        // ── Propiedades propias de Libro (no en Publicacion) ─────────
        public string       ISBN        { get; set; } = string.Empty;
        public List<string> Autores     { get; set; } = new();
        public string       Genero      { get; set; } = string.Empty;
        public int          Edicion     { get; set; } = 1;
        public int          NumCapitulos{ get; set; }
        public bool         TieneEbook  { get; set; } = false;

        // Propiedad calculada propia
        public string AutoresTexto => Autores.Count > 0
            ? string.Join(", ", Autores)
            : "Autor desconocido";

        // ── Constructores ────────────────────────────────────────────
        public Libro() { }

        // Llama al constructor de la clase BASE con `: base(...)`
        public Libro(int id, string titulo, string editorial, int anio,
                     string isbn, string genero)
            : base(id, titulo, editorial, anio)      // ← herencia en constructor
        {
            ISBN   = isbn;
            Genero = genero;
        }

        // ── override: amplía la validación de la clase base ──────────
        public override List<string> Validar()
        {
            var errores = base.Validar();            // ← reutiliza validación heredada
            if (string.IsNullOrWhiteSpace(ISBN))
                errores.Add("El ISBN es obligatorio para un libro.");
            if (Edicion < 1)
                errores.Add("La edición debe ser al menos 1.");
            if (Autores.Count == 0)
                errores.Add("Un libro debe tener al menos un autor.");
            return errores;
        }

        // ── override: amplía la ficha de la clase base ───────────────
        public override string GenerarFicha()
        {
            return base.GenerarFicha()               // ← hereda encabezado base
                   .Replace("[Publicación]", "[Libro]")
                 + $"\n  ISBN     : {ISBN}"
                 + $"\n  Autores  : {AutoresTexto}"
                 + $"\n  Género   : {Genero}"
                 + $"\n  Edición  : {Edicion}ª"
                 + $"\n  Capítulos: {NumCapitulos}"
                 + $"\n  eBook    : {(TieneEbook ? "Sí" : "No")}";
        }
    }

    // ══════════════════════════════════════════════════════════════════
    //  CLASE DERIVADA 2:  Revista  :  Publicacion
    //  Hereda de Publicacion y añade: ISSN, número, volumen,
    //  periodicidad, temática y fecha de vencimiento.
    // ══════════════════════════════════════════════════════════════════
    public class Revista : Publicacion
    {
        // ── Propiedades propias de Revista ────────────────────────────
        public string   ISSN          { get; set; } = string.Empty;
        public int      Numero        { get; set; }
        public int      Volumen       { get; set; }
        public string   Periodicidad  { get; set; } = "Mensual"; // Mensual/Trimestral/Anual
        public string   Tematica      { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddMonths(1);

        public bool EstaVigente => DateTime.Today <= FechaVencimiento;

        public Revista() { }

        public Revista(int id, string titulo, string editorial, int anio,
                       string issn, int numero, int volumen)
            : base(id, titulo, editorial, anio)
        {
            ISSN    = issn;
            Numero  = numero;
            Volumen = volumen;
        }

        public override List<string> Validar()
        {
            var errores = base.Validar();
            if (string.IsNullOrWhiteSpace(ISSN))
                errores.Add("El ISSN es obligatorio para una revista.");
            if (Numero < 1)
                errores.Add("El número de la revista debe ser mayor a cero.");
            if (Volumen < 1)
                errores.Add("El volumen debe ser mayor a cero.");
            return errores;
        }

        public override string GenerarFicha()
        {
            return base.GenerarFicha()
                   .Replace("[Publicación]", "[Revista]")
                 + $"\n  ISSN          : {ISSN}"
                 + $"\n  Número/Volumen: {Numero} / Vol.{Volumen}"
                 + $"\n  Periodicidad  : {Periodicidad}"
                 + $"\n  Temática      : {Tematica}"
                 + $"\n  Vigente hasta : {FechaVencimiento:dd/MM/yyyy}  ({(EstaVigente ? "Vigente" : "Vencida")})";
        }
    }

    // ══════════════════════════════════════════════════════════════════
    //  CLASE DERIVADA 3:  Articulo  :  Publicacion
    //  Hereda de Publicacion y añade: DOI, autores, resumen,
    //  palabras clave, tipo de artículo y revista de origen.
    // ══════════════════════════════════════════════════════════════════
    public class Articulo : Publicacion
    {
        // ── Propiedades propias de Articulo ───────────────────────────
        public string       DOI             { get; set; } = string.Empty;
        public List<string> Autores         { get; set; } = new();
        public string       Resumen         { get; set; } = string.Empty;
        public List<string> PalabrasClave   { get; set; } = new();
        public string       TipoArticulo    { get; set; } = "Investigación"; // Investigación/Revisión/Caso
        public string       RevistaOrigen   { get; set; } = string.Empty;
        public bool         AccesoAbierto   { get; set; } = false;

        public string AutoresTexto    => string.Join(", ", Autores);
        public string PalabrasTexto   => string.Join(" · ", PalabrasClave);

        public Articulo() { }

        public Articulo(int id, string titulo, string editorial, int anio,
                        string doi, string tipoArticulo)
            : base(id, titulo, editorial, anio)
        {
            DOI          = doi;
            TipoArticulo = tipoArticulo;
        }

        public override List<string> Validar()
        {
            var errores = base.Validar();
            if (Autores.Count == 0)
                errores.Add("El artículo debe tener al menos un autor.");
            if (string.IsNullOrWhiteSpace(Resumen))
                errores.Add("El resumen es obligatorio para un artículo.");
            return errores;
        }

        public override string GenerarFicha()
        {
            return base.GenerarFicha()
                   .Replace("[Publicación]", "[Artículo]")
                 + $"\n  DOI           : {(string.IsNullOrEmpty(DOI) ? "—" : DOI)}"
                 + $"\n  Autores       : {AutoresTexto}"
                 + $"\n  Tipo          : {TipoArticulo}"
                 + $"\n  Revista origen: {RevistaOrigen}"
                 + $"\n  Acceso abierto: {(AccesoAbierto ? "Sí" : "No")}"
                 + $"\n  Palabras clave: {PalabrasTexto}"
                 + $"\n  Resumen       : {(Resumen.Length > 120 ? Resumen[..120] + "..." : Resumen)}";
        }
    }
}
