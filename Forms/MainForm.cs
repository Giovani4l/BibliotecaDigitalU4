using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BibliotecaDigital.Modelos;
using BibliotecaDigital.Servicios;

namespace BibliotecaDigital.Forms
{
    public partial class MainForm : Form
    {
        private readonly CatalogoBiblioteca _catalogo = new();
        private readonly GestorPrestamos   _prestamos = new();

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
            MostrarHerencia();
            SetStatus("Listo — pulsa Demo para cargar publicaciones de ejemplo.");
        }

        private void WireEvents()
        {
            btnDemo.Click     += (_, _) => { _catalogo.CargarDemostracion(); RefrescarLista(); SetStatus($"✔ {_catalogo.Coleccion.Count} publicaciones cargadas."); };
            btnAgregar.Click  += (_, _) => { LimpiarFormulario(); tabMain.SelectedTab = tabFormulario; };
            btnEliminar.Click += (_, _) => EliminarSeleccionada();
            btnPrestar.Click  += (_, _) => PrestarSeleccionada();
            btnDevolver.Click += (_, _) => DevolverSeleccionada();
            btnCatalogo.Click += (_, _) => { rtbCatalogo.Text = _catalogo.GenerarCatalogoCompleto(); tabMain.SelectedTab = tabCatalogo; };
            btnGuardar.Click  += (_, _) => GuardarPublicacion();
            btnCancelar2.Click += (_, _) => LimpiarFormulario();
            lvPublicaciones.SelectedIndexChanged += LvSel_Changed;
            txtBuscar.TextChanged              += (_, _) => RefrescarLista();
            cmbFiltroTipo.SelectedIndexChanged += (_, _) => RefrescarLista();
            rbLibro.CheckedChanged    += (_, _) => { if (rbLibro.Checked)    MostrarPanel(pnlLibro); };
            rbRevista.CheckedChanged  += (_, _) => { if (rbRevista.Checked)  MostrarPanel(pnlRevista); };
            rbArticulo.CheckedChanged += (_, _) => { if (rbArticulo.Checked) MostrarPanel(pnlArticulo); };
        }

        private void LvSel_Changed(object? s, EventArgs e)
        {
            var pub = ObtenerSeleccionada();
            if (pub == null) return;
            rtbFicha.Text = pub.GenerarFicha();
            tabMain.SelectedTab = tabFicha;
            string disp = pub.Disponible ? "Disponible" : "Prestado";
            SetStatus($"{pub.GetType().Name}: {pub.Titulo} — {pub.ClasificarPorEdad()} — {disp}");
        }

        private void GuardarPublicacion()
        {
            try
            {
                Publicacion p;
                if (rbLibro.Checked)
                {
                    p = new Libro
                    {
                        Titulo        = txtTitulo.Text.Trim(),
                        Editorial     = txtEditorial.Text.Trim(),
                        Anio          = (int)nAnio.Value,
                        NumPaginas    = (int)nPaginas.Value,
                        Idioma        = txtIdioma.Text.Trim(),
                        Ubicacion     = txtUbicacion.Text.Trim(),
                        ISBN          = txtISBN.Text.Trim(),
                        Genero        = txtGenero.Text.Trim(),
                        Edicion       = (int)nEdicion.Value,
                        NumCapitulos  = (int)nCaps.Value,
                        TieneEbook    = chkEbook.Checked,
                        Autores       = txtAutoresL.Text
                                          .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                          .ToList()
                    };
                }
                else if (rbRevista.Checked)
                {
                    p = new Revista
                    {
                        Titulo       = txtTitulo.Text.Trim(),
                        Editorial    = txtEditorial.Text.Trim(),
                        Anio         = (int)nAnio.Value,
                        NumPaginas   = (int)nPaginas.Value,
                        Idioma       = txtIdioma.Text.Trim(),
                        Ubicacion    = txtUbicacion.Text.Trim(),
                        ISSN         = txtISSN.Text.Trim(),
                        Numero       = (int)nNumero.Value,
                        Volumen      = (int)nVolumen.Value,
                        Periodicidad = txtPeriod.Text.Trim(),
                        Tematica     = txtTematica.Text.Trim()
                    };
                }
                else
                {
                    string tipoArt = cmbTipoArt.SelectedItem?.ToString() ?? "Investigacion";
                    p = new Articulo
                    {
                        Titulo        = txtTitulo.Text.Trim(),
                        Editorial     = txtEditorial.Text.Trim(),
                        Anio          = (int)nAnio.Value,
                        NumPaginas    = (int)nPaginas.Value,
                        Idioma        = txtIdioma.Text.Trim(),
                        Ubicacion     = txtUbicacion.Text.Trim(),
                        DOI           = txtDOI.Text.Trim(),
                        TipoArticulo  = tipoArt,
                        RevistaOrigen = txtRevOrigen.Text.Trim(),
                        AccesoAbierto = chkAccAbierto.Checked,
                        Resumen       = txtResumen.Text.Trim(),
                        Autores       = txtAutoresA.Text
                                          .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                          .ToList(),
                        PalabrasClave = txtPalabras.Text
                                          .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                          .ToList()
                    };
                }

                var (ok, msg) = _catalogo.Agregar(p);
                if (ok)
                {
                    RefrescarLista();
                    LimpiarFormulario();
                    SetStatus($"✔ {msg}");
                }
                else
                {
                    MessageBox.Show(msg, "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarSeleccionada()
        {
            var p = ObtenerSeleccionada();
            if (p == null) { Info("Selecciona una publicacion."); return; }
            if (MessageBox.Show($"Eliminar '{p.Titulo}'?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _catalogo.Eliminar(p.Id);
                RefrescarLista();
                SetStatus($"'{p.Titulo}' eliminado.");
            }
        }

        private void PrestarSeleccionada()
        {
            var p = ObtenerSeleccionada();
            if (p == null) { Info("Selecciona una publicacion."); return; }
            if (string.IsNullOrWhiteSpace(txtLector.Text)) { Info("Escribe el nombre del lector."); return; }
            var (ok, msg) = _prestamos.Prestar(p, txtLector.Text.Trim());
            RefrescarLista();
            SetStatus(ok ? $"✔ {msg}" : $"✗ {msg}");
        }

        private void DevolverSeleccionada()
        {
            var p = ObtenerSeleccionada();
            if (p == null) { Info("Selecciona una publicacion."); return; }
            var (ok, msg) = _prestamos.Devolver(p);
            RefrescarLista();
            SetStatus(ok ? $"✔ {msg}" : $"✗ {msg}");
        }

        private void RefrescarLista()
        {
            lvPublicaciones.Items.Clear();
            string filtro = txtBuscar.Text.Trim();
            string tipo   = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";

            var lista = _catalogo.Coleccion
                .Where(p => tipo == "Todos" || p.GetType().Name == tipo)
                .Where(p => string.IsNullOrEmpty(filtro) ||
                            p.Titulo.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Titulo);

            foreach (var p in lista)
            {
                var item = new ListViewItem(p.Id.ToString()) { Tag = p.Id };
                item.SubItems.Add(p.Titulo.Length > 30 ? p.Titulo[..30] + "..." : p.Titulo);
                item.SubItems.Add(p.GetType().Name);
                item.SubItems.Add(p.Anio.ToString());
                item.SubItems.Add(p.Disponible ? "OK" : "Prestado");

                item.ForeColor = p switch
                {
                    Libro    => System.Drawing.Color.FromArgb(56, 189, 248),
                    Revista  => System.Drawing.Color.FromArgb(168, 85, 247),
                    Articulo => System.Drawing.Color.FromArgb(34, 197, 94),
                    _        => System.Drawing.Color.White
                };
                lvPublicaciones.Items.Add(item);
            }
        }

        private void MostrarPanel(Panel p)
        {
            pnlLibro.Visible    = false;
            pnlRevista.Visible  = false;
            pnlArticulo.Visible = false;
            p.Visible = true;
        }

        private void LimpiarFormulario()
        {
            txtTitulo.Text = txtEditorial.Text = txtUbicacion.Text = "";
            txtIdioma.Text = "Espanol";
            nAnio.Value    = 2024;
            nPaginas.Value = 1;
            rbLibro.Checked = true;
        }

        private void MostrarHerencia()
        {
            rtbHerencia.Text =
@"MODELO DE HERENCIA — Biblioteca Digital
================================================

  Publicacion  (CLASE BASE)
  Propiedades heredadas: Id, Titulo, Editorial, Anio,
  Idioma, Disponible, NumPaginas, Ubicacion

  Metodos heredados:
    ClasificarPorEdad()   <- heredado sin cambio
    virtual Validar()     <- derivadas llaman base.Validar()
    virtual GenerarFicha()<- derivadas llaman base.GenerarFicha()

  Libro : Publicacion
    + ISBN, Autores, Genero, Edicion, NumCapitulos, TieneEbook
    override Validar()     -> base + ISBN + Autores
    override GenerarFicha()-> base + datos de libro

  Revista : Publicacion
    + ISSN, Numero, Volumen, Periodicidad, Tematica
    override Validar()     -> base + ISSN + Numero
    override GenerarFicha()-> base + datos de revista

  Articulo : Publicacion
    + DOI, Autores, Resumen, PalabrasClave, TipoArticulo
    override Validar()     -> base + Autores + Resumen
    override GenerarFicha()-> base + datos de articulo

HERENCIA EN ACCION:
  List<Publicacion> = { Libro, Revista, Articulo, ... }
  foreach(var p in coleccion)
      p.GenerarFicha();       // version correcta segun tipo
      p.Validar();             // reglas del tipo real
      p.ClasificarPorEdad();  // heredado sin override
";
        }

        private Publicacion? ObtenerSeleccionada()
        {
            if (lvPublicaciones.SelectedItems.Count == 0) return null;
            int id = (int)lvPublicaciones.SelectedItems[0].Tag!;
            return _catalogo.BuscarPorId(id);
        }

        private void SetStatus(string m) => lblStatus.Text = m;

        private static void Info(string m) =>
            MessageBox.Show(m, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
