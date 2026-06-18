using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaDigital.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel       panelTop, panelLeft, panelRight, panelStatus;
        private TabControl  tabMain;
        private Label       lblTitulo, lblSub, lblStatus;
        private Button      btnDemo, btnAgregar, btnEliminar, btnPrestar, btnDevolver, btnCatalogo;
        private ComboBox    cmbFiltroTipo;
        private TextBox     txtBuscar;
        private ListView    lvPublicaciones;
        private ColumnHeader colId, colTitulo, colTipo, colAnio, colEstado;
        private TabPage     tabFormulario, tabFicha, tabCatalogo, tabHerencia;
        private RichTextBox rtbFicha, rtbCatalogo, rtbHerencia;

        // Formulario
        private GroupBox    grpBase, grpTipo, grpEsp;
        private Label       lTitulo, lEditorial, lAnio, lPaginas, lIdioma, lUbicacion;
        private Label       lblLector;
        private TextBox     txtTitulo, txtEditorial, txtIdioma, txtUbicacion, txtLector;
        private NumericUpDown nAnio, nPaginas;
        private RadioButton rbLibro, rbRevista, rbArticulo;
        private Panel       pnlLibro, pnlRevista, pnlArticulo;
        private Button      btnGuardar, btnCancelar2;

        // Libro
        private TextBox      txtISBN, txtAutoresL, txtGenero;
        private NumericUpDown nEdicion, nCaps;
        private CheckBox     chkEbook;

        // Revista
        private TextBox      txtISSN, txtPeriod, txtTematica;
        private NumericUpDown nNumero, nVolumen;

        // Articulo
        private TextBox  txtDOI, txtAutoresA, txtResumen, txtPalabras, txtRevOrigen;
        private ComboBox cmbTipoArt;
        private CheckBox chkAccAbierto;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            var cF   = System.Drawing.Color.FromArgb(7,   9,  20);
            var cP   = System.Drawing.Color.FromArgb(14,  17,  34);
            var cC   = System.Drawing.Color.FromArgb(20,  24,  46);
            var cA   = System.Drawing.Color.FromArgb(56, 189, 248);
            var cA2  = System.Drawing.Color.FromArgb(168, 85, 247);
            var cV   = System.Drawing.Color.FromArgb(34,  197,  94);
            var cR   = System.Drawing.Color.FromArgb(239,  68,  68);
            var cAm  = System.Drawing.Color.FromArgb(251, 191,  36);
            var cTx  = System.Drawing.Color.FromArgb(226, 232, 240);
            var cSb  = System.Drawing.Color.FromArgb(148, 163, 184);
            var cBo  = System.Drawing.Color.FromArgb(36,   40,  72);
            var cBt  = System.Drawing.Color.FromArgb(46,   50,  90);
            var fT   = new Font("Segoe UI", 17f, FontStyle.Bold);
            var fB   = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            var fN   = new Font("Segoe UI", 9f);
            var fM   = new Font("Consolas", 8.5f);
            var fL   = new Font("Segoe UI", 8f);

            SuspendLayout();

            Text            = "Biblioteca Digital — Herencia: Publicacion > Libro | Revista | Articulo";
            Size            = new Size(1320, 810);
            MinimumSize     = new Size(1100, 700);
            BackColor       = cF;
            ForeColor       = cTx;
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = fN;

            // ── TOP ──
            panelTop = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = cP };

            lblTitulo = new Label { Text = "Biblioteca Digital", Font = fT, ForeColor = cA, AutoSize = true, Location = new Point(14, 12) };
            lblSub    = new Label { Text = "Herencia: Publicacion (base) -> Libro, Revista, Articulo (derivadas)", Font = new Font("Segoe UI", 8f), ForeColor = cSb, AutoSize = true, Location = new Point(14, 50) };

            int x = 440;
            btnDemo      = Bt("Demo",      x, 14, System.Drawing.Color.FromArgb(79, 70, 229), fB, 80);  x += 90;
            btnAgregar   = Bt("Agregar",   x, 14, cV,  fB, 85); x += 95;
            btnEliminar  = Bt("Eliminar",  x, 14, cR,  fB, 85); x += 95;
            btnPrestar   = Bt("Prestar",   x, 14, cAm, fB, 85); x += 95;
            btnDevolver  = Bt("Devolver",  x, 14, cBt, fB, 85); x += 95;
            btnCatalogo  = Bt("Catalogo",  x, 14, cA2, fB, 90); x += 100;
            txtBuscar    = new TextBox { PlaceholderText = "Buscar...", Location = new Point(x, 18), Width = 130, BackColor = cBo, ForeColor = cTx, Font = fN, BorderStyle = BorderStyle.FixedSingle }; x += 140;
            cmbFiltroTipo = new ComboBox { Location = new Point(x, 17), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = cBo, ForeColor = cTx, Font = fN };
            cmbFiltroTipo.Items.AddRange(new object[] { "Todos", "Libro", "Revista", "Articulo" });
            cmbFiltroTipo.SelectedIndex = 0;

            panelTop.Controls.AddRange(new Control[] { lblTitulo, lblSub, btnDemo, btnAgregar, btnEliminar, btnPrestar, btnDevolver, btnCatalogo, txtBuscar, cmbFiltroTipo });

            // ── STATUS ──
            panelStatus = new Panel { Dock = DockStyle.Bottom, Height = 26, BackColor = cP };
            lblStatus   = new Label { AutoSize = true, ForeColor = cV, Font = fL, Location = new Point(10, 6) };
            panelStatus.Controls.Add(lblStatus);

            // ── LEFT ──
            panelLeft        = new Panel { Dock = DockStyle.Left, Width = 420, BackColor = cF, Padding = new Padding(6) };
            lvPublicaciones  = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = false, BackColor = cC, ForeColor = cTx, BorderStyle = BorderStyle.None, Font = fN, HeaderStyle = ColumnHeaderStyle.Nonclickable };
            colId     = new ColumnHeader { Text = "ID",     Width = 40  };
            colTitulo = new ColumnHeader { Text = "Titulo", Width = 180 };
            colTipo   = new ColumnHeader { Text = "Tipo",   Width = 75  };
            colAnio   = new ColumnHeader { Text = "Anio",   Width = 48  };
            colEstado = new ColumnHeader { Text = "Estado", Width = 72  };
            lvPublicaciones.Columns.AddRange(new[] { colId, colTitulo, colTipo, colAnio, colEstado });
            panelLeft.Controls.Add(lvPublicaciones);

            // ── RIGHT — Tabs ──
            panelRight     = new Panel { Dock = DockStyle.Fill, BackColor = cF, Padding = new Padding(6) };
            tabMain        = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            tabFormulario  = new TabPage("Formulario") { BackColor = cF };
            tabFicha       = new TabPage("Ficha")      { BackColor = cF };
            tabCatalogo    = new TabPage("Catalogo")   { BackColor = cF };
            tabHerencia    = new TabPage("Herencia")   { BackColor = cF };
            rtbFicha    = RTB(cC, cTx, fM);
            rtbCatalogo = RTB(cC, cTx, fM);
            rtbHerencia = RTB(cC, cTx, fM);
            tabFicha.Controls.Add(rtbFicha);
            tabCatalogo.Controls.Add(rtbCatalogo);
            tabHerencia.Controls.Add(rtbHerencia);

            BuildFormulario(tabFormulario, cC, cA, cTx, cSb, cBo, cV, cR, cA2, cAm, fN, fL, fB);
            tabMain.TabPages.AddRange(new[] { tabFormulario, tabFicha, tabCatalogo, tabHerencia });
            panelRight.Controls.Add(tabMain);
            Controls.AddRange(new Control[] { panelRight, panelLeft, panelTop, panelStatus });
            ResumeLayout(false);
        }

        private void BuildFormulario(TabPage tab,
            System.Drawing.Color cC, System.Drawing.Color cA,
            System.Drawing.Color cTx, System.Drawing.Color cSb,
            System.Drawing.Color cBo, System.Drawing.Color cV,
            System.Drawing.Color cR, System.Drawing.Color cA2,
            System.Drawing.Color cAm, Font fN, Font fL, Font fB)
        {
            var sc = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            // ── Datos base ──
            grpBase    = GB("Datos heredados de Publicacion (clase base)", 8, 8, 840, 152, cA, fB, cC);
            int gx = 10, gy = 22;
            lTitulo    = Lb("Titulo:",    gx,      gy,     cSb, fL);
            txtTitulo  = Tx(gx,      gy + 16, 200, cBo, cTx, fN); gx += 215;
            lEditorial = Lb("Editorial:", gx,      gy,     cSb, fL);
            txtEditorial = Tx(gx,    gy + 16, 150, cBo, cTx, fN); gx += 165;
            lAnio      = Lb("Anio:",      gx,      gy,     cSb, fL);
            nAnio      = Nu(gx,      gy + 16,  80, 1450, 2030, 0, 2024, cBo, cTx, fN); gx += 95;
            lPaginas   = Lb("Paginas:",   gx,      gy,     cSb, fL);
            nPaginas   = Nu(gx,      gy + 16,  80,    1, 9999, 0,  200, cBo, cTx, fN); gx += 95;
            lIdioma    = Lb("Idioma:",    gx,      gy,     cSb, fL);
            txtIdioma  = Tx(gx,      gy + 16, 100, cBo, cTx, fN);
            txtIdioma.Text = "Espanol";
            gx = 10;
            lUbicacion   = Lb("Ubicacion:", gx,     gy + 52, cSb, fL);
            txtUbicacion = Tx(gx,     gy + 68, 130, cBo, cTx, fN);
            lblLector    = Lb("Lector (prestamo):", 200, gy + 52, cSb, fL);
            txtLector    = Tx(200,    gy + 68, 200, cBo, cTx, fN);

            grpBase.Controls.AddRange(new Control[] {
                lTitulo, txtTitulo, lEditorial, txtEditorial,
                lAnio, nAnio, lPaginas, nPaginas, lIdioma, txtIdioma,
                lUbicacion, txtUbicacion, lblLector, txtLector
            });

            // ── Tipo ──
            grpTipo   = GB("Tipo de publicacion (clase derivada)", 8, 168, 840, 55, cA, fB, cC);
            rbLibro   = Rb("Libro",    10, 22, cTx, fN);
            rbRevista = Rb("Revista", 150, 22, cTx, fN);
            rbArticulo= Rb("Articulo",290, 22, cTx, fN);
            rbLibro.Checked = true;
            grpTipo.Controls.AddRange(new Control[] { rbLibro, rbRevista, rbArticulo });

            // ── Especificos ──
            grpEsp = GB("Campos propios de la clase derivada", 8, 231, 840, 230, cA2, fB, cC);

            // Libro
            pnlLibro = Pn(cC);
            var lISBN  = Lb("ISBN:",    0,   4, cSb, fL); txtISBN    = Tx(0,   20, 160, cBo, cTx, fN);
            var lGen   = Lb("Genero:", 170,   4, cSb, fL); txtGenero  = Tx(170, 20, 130, cBo, cTx, fN);
            var lAut   = Lb("Autores (sep ;):", 0, 52, cSb, fL); txtAutoresL = Tx(0, 68, 350, cBo, cTx, fN);
            var lEd    = Lb("Edicion:", 370,  4, cSb, fL); nEdicion   = Nu(370, 20,  70, 1, 99, 0, 1, cBo, cTx, fN);
            var lCap   = Lb("Capitulos:", 370, 52, cSb, fL); nCaps   = Nu(370, 68,  70, 0, 999, 0, 0, cBo, cTx, fN);
            chkEbook   = new CheckBox { Text = "Tiene eBook", Location = new Point(460, 72), ForeColor = cTx, Font = fN, BackColor = cC };
            pnlLibro.Controls.AddRange(new Control[] { lISBN, txtISBN, lGen, txtGenero, lAut, txtAutoresL, lEd, nEdicion, lCap, nCaps, chkEbook });

            // Revista
            pnlRevista = Pn(cC); pnlRevista.Visible = false;
            var lISSN  = Lb("ISSN:",  0,   4, cSb, fL); txtISSN   = Tx(0,   20, 140, cBo, cTx, fN);
            var lNum   = Lb("Numero:", 150, 4, cSb, fL); nNumero   = Nu(150, 20,  80, 1, 9999, 0, 1, cBo, cTx, fN);
            var lVol   = Lb("Volumen:", 240, 4, cSb, fL); nVolumen = Nu(240, 20,  80, 1, 9999, 0, 1, cBo, cTx, fN);
            var lPer   = Lb("Periodicidad:", 0, 52, cSb, fL); txtPeriod = Tx(0, 68, 110, cBo, cTx, fN); txtPeriod.Text = "Mensual";
            var lTem   = Lb("Tematica:", 120, 52, cSb, fL); txtTematica = Tx(120, 68, 250, cBo, cTx, fN);
            pnlRevista.Controls.AddRange(new Control[] { lISSN, txtISSN, lNum, nNumero, lVol, nVolumen, lPer, txtPeriod, lTem, txtTematica });

            // Articulo
            pnlArticulo = Pn(cC); pnlArticulo.Visible = false;
            var lDOI   = Lb("DOI:",  0,   4, cSb, fL); txtDOI = Tx(0, 20, 200, cBo, cTx, fN);
            var lTArt  = Lb("Tipo:", 210, 4, cSb, fL);
            cmbTipoArt = new ComboBox { Location = new Point(210, 20), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = cBo, ForeColor = cTx, Font = fN };
            cmbTipoArt.Items.AddRange(new object[] { "Investigacion", "Revision", "Caso clinico", "Opinion" });
            cmbTipoArt.SelectedIndex = 0;
            var lAuta  = Lb("Autores (sep ;):", 0, 52, cSb, fL); txtAutoresA  = Tx(0,   68, 300, cBo, cTx, fN);
            var lROri  = Lb("Revista origen:",  310, 52, cSb, fL); txtRevOrigen = Tx(310, 68, 200, cBo, cTx, fN);
            var lPal   = Lb("Palabras clave (sep ;):", 0, 102, cSb, fL); txtPalabras = Tx(0, 118, 250, cBo, cTx, fN);
            chkAccAbierto = new CheckBox { Text = "Acceso abierto", Location = new Point(270, 120), ForeColor = cTx, Font = fN, BackColor = cC };
            var lRes   = Lb("Resumen:", 0, 148, cSb, fL); txtResumen = Tx(0, 164, 540, cBo, cTx, fN);
            pnlArticulo.Controls.AddRange(new Control[] { lDOI, txtDOI, lTArt, cmbTipoArt, lAuta, txtAutoresA, lROri, txtRevOrigen, lPal, txtPalabras, chkAccAbierto, lRes, txtResumen });

            grpEsp.Controls.AddRange(new Control[] { pnlLibro, pnlRevista, pnlArticulo });

            btnGuardar   = Bt("Guardar",  8,   469, System.Drawing.Color.FromArgb(79, 70, 229), fB, 120);
            btnCancelar2 = Bt("Cancelar", 138, 469, cR, fB, 100);

            sc.Controls.AddRange(new Control[] { grpBase, grpTipo, grpEsp, btnGuardar, btnCancelar2 });
            tab.Controls.Add(sc);
        }

        private static Label        Lb(string t, int x, int y, System.Drawing.Color c, Font f) =>
            new Label { Text = t, Location = new Point(x, y), AutoSize = true, ForeColor = c, Font = f };
        private static Button       Bt(string t, int x, int y, System.Drawing.Color b, Font f, int w) =>
            new Button { Text = t, Location = new Point(x, y), Size = new Size(w, 34), BackColor = b, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Font = f, Cursor = Cursors.Hand };
        private static TextBox      Tx(int x, int y, int w, System.Drawing.Color b, System.Drawing.Color fo, Font f) =>
            new TextBox { Location = new Point(x, y), Width = w, BackColor = b, ForeColor = fo, Font = f, BorderStyle = BorderStyle.FixedSingle };
        private static NumericUpDown Nu(int x, int y, int w, decimal mn, decimal mx, int d, decimal v, System.Drawing.Color b, System.Drawing.Color fo, Font f) =>
            new NumericUpDown { Location = new Point(x, y), Width = w, Minimum = mn, Maximum = mx, DecimalPlaces = d, Value = v, BackColor = b, ForeColor = fo, Font = f, BorderStyle = BorderStyle.FixedSingle };
        private static RadioButton  Rb(string t, int x, int y, System.Drawing.Color c, Font f) =>
            new RadioButton { Text = t, Location = new Point(x, y), AutoSize = true, ForeColor = c, Font = f, BackColor = System.Drawing.Color.Transparent };
        private static GroupBox     GB(string t, int x, int y, int w, int h, System.Drawing.Color c, Font f, System.Drawing.Color b) =>
            new GroupBox { Text = t, Location = new Point(x, y), Size = new Size(w, h), ForeColor = c, Font = f, BackColor = b };
        private static Panel        Pn(System.Drawing.Color b) =>
            new Panel { Dock = DockStyle.Fill, BackColor = b };
        private static RichTextBox  RTB(System.Drawing.Color b, System.Drawing.Color fo, Font f) =>
            new RichTextBox { Dock = DockStyle.Fill, BackColor = b, ForeColor = fo, Font = f, ReadOnly = true, BorderStyle = BorderStyle.None };
    }
}
