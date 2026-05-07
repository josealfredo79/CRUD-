using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using windows_form_CRUD.Data;
using windows_form_CRUD.Forms;
using windows_form_CRUD.Models;
using windows_form_CRUD.UI;

namespace windows_form_CRUD
{
    public partial class Form1 : Form
    {
        // MySQL activo si la conexión es exitosa; de lo contrario usa memoria
        private readonly MySqlStudentRepository _db = MySqlStudentRepository.Instance;
        private readonly StudentRepository _mem = StudentRepository.Instance;
        private bool _useMySql = false;

        // Layout panels
        private Panel pnlSidebar, pnlMain, pnlTopbar, pnlContent;

        // Topbar controls
        private TextBox txtSearch;
        private RoundedButton btnAdd;

        // Stats
        private StatCard cardTotal, cardActive, cardEgresados, cardGPA;

        // Grid
        private DataGridView dgvStudents;

        // Status bar
        private Label lblStatus;
        private Label lblDbBadge;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);
        private const uint EM_SETCUEBANNER = 0x1501;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            TryConnectMySQL();
            LoadData();
        }

        private void TryConnectMySQL()
        {
            string error = _db.TestConnection();
            _useMySql = (error == null);
            UpdateDbBadge();

            if (!_useMySql)
            {
                MessageBox.Show(
                    $"No se pudo conectar a MySQL:\n\n{error}\n\n" +
                    "La aplicación usará datos en memoria.\n" +
                    "Configura App.config con tus credenciales y reinicia.",
                    "Conexión MySQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void UpdateDbBadge()
        {
            if (lblDbBadge == null) return;
            if (_useMySql)
            {
                lblDbBadge.Text      = "  🟢  MySQL conectado  ";
                lblDbBadge.BackColor = Color.FromArgb(6, 78, 59);
                lblDbBadge.ForeColor = Color.FromArgb(52, 211, 153);
            }
            else
            {
                lblDbBadge.Text      = "  🟡  Modo memoria  ";
                lblDbBadge.BackColor = Color.FromArgb(78, 60, 6);
                lblDbBadge.ForeColor = Color.FromArgb(251, 191, 36);
            }
        }

        // ── HELPERS REPOSITORIO ───────────────────────────────────────────────

        private List<Student> RepoGetAll()             => _useMySql ? _db.GetAll()        : _mem.GetAll();
        private List<Student> RepoSearch(string q)     => _useMySql ? _db.Search(q)       : _mem.Search(q);
        private Student       RepoGetById(int id)      => _useMySql ? _db.GetById(id)     : _mem.GetById(id);
        private void          RepoAdd(Student s)       { if (_useMySql) _db.Add(s);        else _mem.Add(s); }
        private void          RepoUpdate(Student s)    { if (_useMySql) _db.Update(s);     else _mem.Update(s); }
        private void          RepoDelete(int id)       { if (_useMySql) _db.Delete(id);    else _mem.Delete(id); }
        private int           RepoTotalActive()        => _useMySql ? _db.TotalActive()    : _mem.TotalActive();
        private int           RepoTotalEgresados()     => _useMySql ? _db.TotalEgresados() : _mem.TotalEgresados();
        private double        RepoAverageGPA()         => _useMySql ? _db.AverageGPA()     : _mem.AverageGPA();
        private int           RepoCount()              => _useMySql ? _db.CountAll()       : _mem.GetAll().Count;

        // ── BUILD UI ─────────────────────────────────────────────────────────

        private void BuildUI()
        {
            Text = "Sistema de Gestión de Estudiantes";
            Size = new Size(1100, 700);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.Background;
            Font = UITheme.FontBody;

            BuildSidebar();
            BuildMain();
        }

        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = UITheme.SidebarBg
            };

            // Logo area
            Panel pnlLogo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(10, 15, 30)
            };

            Label lblLogo = new Label
            {
                Text = "🎓",
                Font = new Font("Segoe UI Emoji", 26f),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(50, 60),
                Location = new Point(20, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblAppName = new Label
            {
                Text = "EduManager",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(72, 18)
            };

            Label lblAppSub = new Label
            {
                Text = "Sistema Estudiantil",
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(73, 44)
            };

            pnlLogo.Controls.AddRange(new Control[] { lblLogo, lblAppName, lblAppSub });

            // Nav items
            string[] navIcons = { "🏠", "👨‍🎓", "📊", "⚙️" };
            string[] navLabels = { "Inicio",  "Estudiantes", "Reportes", "Configuración" };
            int[] navTops = { 100, 148, 196, 244 };

            for (int i = 0; i < navLabels.Length; i++)
            {
                bool isActive = i == 1;
                Panel navItem = CreateNavItem(navIcons[i], navLabels[i], navTops[i], isActive);
                pnlSidebar.Controls.Add(navItem);
            }

            // Version at bottom
            Label lblVersion = new Label
            {
                Text = "v1.0.0  •  2025",
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Dock = DockStyle.Bottom,
                Padding = new Padding(20, 0, 0, 15),
                TextAlign = ContentAlignment.BottomLeft,
                Height = 35
            };

            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(lblVersion);

            Controls.Add(pnlSidebar);
        }

        private Panel CreateNavItem(string icon, string label, int top, bool active)
        {
            Panel pnl = new Panel
            {
                Size = new Size(220, 42),
                Location = new Point(0, top),
                BackColor = active ? Color.FromArgb(37, 99, 235) : Color.Transparent,
                Cursor = Cursors.Hand
            };

            if (active)
            {
                Panel accent = new Panel
                {
                    Size = new Size(4, 42),
                    Location = new Point(0, 0),
                    BackColor = UITheme.PrimaryLight
                };
                pnl.Controls.Add(accent);
            }

            Label lbl = new Label
            {
                Text = $"  {icon}  {label}",
                Font = active ? UITheme.FontBold : UITheme.FontBody,
                ForeColor = active ? Color.White : Color.FromArgb(148, 163, 184),
                AutoSize = false,
                Size = new Size(220, 42),
                Location = new Point(0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            pnl.Controls.Add(lbl);
            return pnl;
        }

        private void BuildMain()
        {
            pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.Background };

            BuildTopbar();
            BuildContent();
            BuildStatusBar();

            Controls.Add(pnlMain);
        }

        private void BuildTopbar()
        {
            pnlTopbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = UITheme.Surface,
                Padding = new Padding(20, 0, 20, 0)
            };

            // Línea inferior
            Panel border = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UITheme.Border };

            Label lblPageTitle = new Label
            {
                Text = "Gestión de Estudiantes",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(25, 18)
            };

            Label lblBreadcrumb = new Label
            {
                Text = "Inicio  ›  Estudiantes",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextSecondary,
                AutoSize = true,
                Location = new Point(26, 43)
            };

            // Búsqueda
            Panel pnlSearch = new Panel
            {
                Size = new Size(260, 34),
                Location = new Point(0, 0),
                BackColor = UITheme.Surface
            };

            Label lblSearchIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI Emoji", 11f),
                Size = new Size(30, 34),
                Location = new Point(5, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            txtSearch = new TextBox
            {
                Font = UITheme.FontBody,
                BorderStyle = BorderStyle.None,
                Size = new Size(215, 22),
                Location = new Point(34, 6),
                BackColor = UITheme.Surface
            };

            pnlSearch.Controls.AddRange(new Control[] { lblSearchIcon, txtSearch });
            pnlSearch.HandleCreated += (s2, e2) => SendMessage(txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)1, "Buscar estudiante...");
            pnlSearch.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(UITheme.Border, 1.5f))
                {
                    DrawRoundedRectangle(e.Graphics, pen, new Rectangle(0, 0, pnlSearch.Width - 1, pnlSearch.Height - 1), 6);
                }
            };

            btnAdd = new RoundedButton
            {
                Text = "+ Nuevo Estudiante",
                Size = new Size(175, 38),
                Location = new Point(0, 0),
                CornerRadius = 10
            };
            btnAdd.SetColors(UITheme.Primary, UITheme.PrimaryDark);

            // Posición dinámica de controles del topbar
            pnlTopbar.Resize += (s, e) =>
            {
                btnAdd.Location    = new Point(pnlTopbar.Width - 198, 13);
                pnlSearch.Location = new Point(pnlTopbar.Width - 485, 15);
            };

            pnlTopbar.Controls.AddRange(new Control[] { border, lblPageTitle, lblBreadcrumb, pnlSearch, btnAdd });
            pnlMain.Controls.Add(pnlTopbar);

            txtSearch.TextChanged += (s, e) => FilterData(txtSearch.Text);
            btnAdd.Click += BtnAdd_Click;
        }

        private void BuildContent()
        {
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = UITheme.Background,
                AutoScroll = false
            };

            // ── Stats row ────────────────────────────────────────────
            Panel pnlStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 108,
                BackColor = UITheme.Background,
                Padding = new Padding(0, 10, 0, 8)
            };

            cardTotal     = new StatCard { Title = "Total Estudiantes", Icon = "👥", AccentColor = UITheme.Primary,  Location = new Point(0,   10) };
            cardActive    = new StatCard { Title = "Activos",           Icon = "✅", AccentColor = UITheme.Accent,   Location = new Point(200, 10) };
            cardEgresados = new StatCard { Title = "Egresados",         Icon = "🎓", AccentColor = UITheme.Warning,  Location = new Point(400, 10) };
            cardGPA       = new StatCard { Title = "Promedio General",  Icon = "⭐", AccentColor = Color.FromArgb(139, 92, 246), Location = new Point(600, 10) };

            pnlStats.Controls.AddRange(new Control[] { cardTotal, cardActive, cardEgresados, cardGPA });

            // ── Section title ────────────────────────────────────────
            Panel pnlTableHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = UITheme.Background
            };

            Label lblSection = new Label
            {
                Text = "📋  Lista de Estudiantes",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                AutoSize = true,
                Location = new Point(2, 12)
            };
            pnlTableHeader.Controls.Add(lblSection);

            // ── DataGridView ─────────────────────────────────────────
            Panel pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.Surface
            };
            pnlGrid.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(UITheme.Border, 1f))
                    DrawRoundedRectangle(e.Graphics, pen, new Rectangle(0, 0, pnlGrid.Width - 1, pnlGrid.Height - 1), 10);
            };

            dgvStudents = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = UITheme.Surface,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                GridColor = UITheme.Border,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = UITheme.FontBody,
                Cursor = Cursors.Hand,
                EnableHeadersVisualStyles = false
            };

            StyleGrid();
            BuildGridColumns();

            pnlGrid.Controls.Add(dgvStudents);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlTableHeader);
            pnlContent.Controls.Add(pnlStats);
            pnlMain.Controls.Add(pnlContent);

            dgvStudents.CellDoubleClick += DgvStudents_CellDoubleClick;
        }

        private void BuildStatusBar()
        {
            Panel pnlStatus = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = UITheme.SidebarBg
            };

            lblStatus = new Label
            {
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(20, 9)
            };

            // Badge de conexión a BD
            lblDbBadge = new Label
            {
                Font = UITheme.FontSmall,
                AutoSize = true,
                Location = new Point(260, 7),
                Padding = new Padding(4, 2, 4, 2),
                Cursor = Cursors.Hand
            };
            lblDbBadge.Click += (s, e) =>
            {
                string err = _db.TestConnection();
                _useMySql = (err == null);
                UpdateDbBadge();
                LoadData();
                ShowToast(_useMySql ? "✅  Reconectado a MySQL." : $"⚠️  Sin conexión: {err}", _useMySql ? UITheme.Accent : UITheme.Warning);
            };

            Label lblTime = new Label
            {
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = false,
                Width = 220,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(0, 9)
            };

            pnlStatus.Resize += (s, e) => lblTime.Location = new Point(pnlStatus.Width - 225, 9);

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) => lblTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  |  HH:mm:ss");
            timer.Start();
            lblTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy  |  HH:mm:ss");

            pnlStatus.Controls.AddRange(new Control[] { lblStatus, lblDbBadge, lblTime });
            pnlMain.Controls.Add(pnlStatus);
        }

        private void StyleGrid()
        {
            // Header
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor   = UITheme.HeaderBg;
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor   = Color.White;
            dgvStudents.ColumnHeadersDefaultCellStyle.Font        = UITheme.FontHeaderGrid;
            dgvStudents.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.HeaderBg;
            dgvStudents.ColumnHeadersDefaultCellStyle.Padding     = new Padding(8, 0, 0, 0);
            dgvStudents.ColumnHeadersHeight = 40;

            // Rows
            dgvStudents.DefaultCellStyle.BackColor    = UITheme.Surface;
            dgvStudents.DefaultCellStyle.ForeColor    = UITheme.TextPrimary;
            dgvStudents.DefaultCellStyle.SelectionBackColor = UITheme.PrimaryLight;
            dgvStudents.DefaultCellStyle.SelectionForeColor = UITheme.TextPrimary;
            dgvStudents.DefaultCellStyle.Padding      = new Padding(6, 0, 0, 0);
            dgvStudents.RowTemplate.Height = 38;

            dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = UITheme.RowAlternate;

            dgvStudents.CellFormatting += DgvStudents_CellFormatting;
            dgvStudents.RowPrePaint    += DgvStudents_RowPrePaint;
        }

        private void BuildGridColumns()
        {
            dgvStudents.Columns.Clear();

            AddColumn("Id",       "#",            45,  false, DataGridViewAutoSizeColumnMode.None);
            AddColumn("FullName", "Nombre Completo", 180, false);
            AddColumn("Email",    "Correo",       200, false);
            AddColumn("Career",   "Carrera",      180, false);
            AddColumn("Semester", "Sem.",          60, false, DataGridViewAutoSizeColumnMode.None);
            AddColumn("GPA",      "Promedio",      80, false, DataGridViewAutoSizeColumnMode.None);
            AddColumn("Status",   "Estado",        90, false, DataGridViewAutoSizeColumnMode.None);
            AddColumn("BirthDate","Nacimiento",   110, false, DataGridViewAutoSizeColumnMode.None);

            // Columna acciones
            DataGridViewButtonColumn colActions = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Acciones",
                Text = "···",
                UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat,
                Width = 90,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colActions.DefaultCellStyle.BackColor = UITheme.Background;
            colActions.DefaultCellStyle.ForeColor = UITheme.TextSecondary;
            colActions.DefaultCellStyle.Font = UITheme.FontBold;
            dgvStudents.Columns.Add(colActions);

            dgvStudents.CellClick += DgvStudents_ActionClick;
        }

        private void AddColumn(string prop, string header, int width, bool visible,
            DataGridViewAutoSizeColumnMode autoSize = DataGridViewAutoSizeColumnMode.Fill)
        {
            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = prop,
                HeaderText = header,
                Name = prop,
                Width = width,
                Visible = visible || true,
                AutoSizeMode = autoSize
            });
        }

        // ── DATA ─────────────────────────────────────────────────────────────

        private void LoadData(string filter = "")
        {
            try
            {
                List<Student> students = string.IsNullOrWhiteSpace(filter)
                    ? RepoGetAll()
                    : RepoSearch(filter);

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                UpdateStats();
                UpdateStatus(students.Count);
            }
            catch (Exception ex)
            {
                _useMySql = false;
                UpdateDbBadge();
                lblStatus.Text = $"⚠️  Error: {ex.Message}";
            }
        }

        private void FilterData(string query) => LoadData(query);

        private void UpdateStats()
        {
            try
            {
                cardTotal.Value     = RepoCount().ToString();
                cardActive.Value    = RepoTotalActive().ToString();
                cardEgresados.Value = RepoTotalEgresados().ToString();
                cardGPA.Value       = RepoAverageGPA().ToString("F1");
            }
            catch { }
        }

        private void UpdateStatus(int count)
        {
            string source = _useMySql ? $"MySQL · {DbConfig.Database}" : "Memoria";
            lblStatus.Text = $"⬤  {count} estudiante(s)  |  {source}";
        }

        // ── EVENTS ───────────────────────────────────────────────────────────

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (StudentDetailForm form = new StudentDetailForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RepoAdd(form.Result);
                    LoadData(txtSearch.Text);
                    ShowToast("✅  Estudiante registrado exitosamente.", UITheme.Accent);
                }
            }
        }

        private void DgvStudents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            EditSelectedStudent();
        }

        private void DgvStudents_ActionClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvStudents.Columns[e.ColumnIndex].Name != "Actions") return;

            int id = (int)dgvStudents.Rows[e.RowIndex].Cells["Id"].Value;

            ContextMenuStrip menu = new ContextMenuStrip { Font = UITheme.FontBody };
            ToolStripMenuItem itmEdit   = new ToolStripMenuItem("✏️  Editar");
            ToolStripMenuItem itmDelete = new ToolStripMenuItem("🗑️  Eliminar");
            itmDelete.ForeColor = UITheme.Danger;

            itmEdit.Click += (s, ev) => EditStudent(id);
            itmDelete.Click += (s, ev) => DeleteStudent(id);

            menu.Items.AddRange(new ToolStripItem[] { itmEdit, new ToolStripSeparator(), itmDelete });
            menu.Show(Cursor.Position);
        }

        private void EditSelectedStudent()
        {
            if (dgvStudents.CurrentRow == null) return;
            int id = (int)dgvStudents.CurrentRow.Cells["Id"].Value;
            EditStudent(id);
        }

        private void EditStudent(int id)
        {
            Student student = RepoGetById(id);
            if (student == null) return;

            using (StudentDetailForm form = new StudentDetailForm(student))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RepoUpdate(form.Result);
                    LoadData(txtSearch.Text);
                    ShowToast("✅  Cambios guardados correctamente.", UITheme.Accent);
                }
            }
        }

        private void DeleteStudent(int id)
        {
            Student s = RepoGetById(id);
            if (s == null) return;

            DialogResult dr = MessageBox.Show(
                $"¿Estás seguro de eliminar a \"{s.FullName}\"?\n\nEsta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (dr == DialogResult.Yes)
            {
                RepoDelete(id);
                LoadData(txtSearch.Text);
                ShowToast("🗑️  Estudiante eliminado.", UITheme.Danger);
            }
        }

        // ── FORMATTING ───────────────────────────────────────────────────────

        private void DgvStudents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvStudents.Columns[e.ColumnIndex].Name;

            if (colName == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Activo":     e.Value = "● Activo";     e.CellStyle.ForeColor = UITheme.Accent;   break;
                    case "Inactivo":   e.Value = "● Inactivo";   e.CellStyle.ForeColor = UITheme.TextSecondary; break;
                    case "Egresado":   e.Value = "★ Egresado";   e.CellStyle.ForeColor = UITheme.Warning;  break;
                    case "Suspendido": e.Value = "✖ Suspendido"; e.CellStyle.ForeColor = UITheme.Danger;   break;
                }
                e.FormattingApplied = true;
            }

            if (colName == "GPA" && e.Value != null)
            {
                if (double.TryParse(e.Value.ToString(), out double gpa))
                {
                    e.Value = gpa.ToString("F1");
                    e.CellStyle.ForeColor = gpa >= 9 ? UITheme.Accent :
                                            gpa >= 7 ? UITheme.TextPrimary : UITheme.Danger;
                    e.CellStyle.Font = UITheme.FontBold;
                    e.FormattingApplied = true;
                }
            }

            if (colName == "BirthDate" && e.Value is DateTime dt)
            {
                e.Value = dt.ToString("dd/MM/yyyy");
                e.FormattingApplied = true;
            }

            if (colName == "Actions")
            {
                e.Value = "···";
                e.FormattingApplied = true;
            }
        }

        private void DgvStudents_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            e.PaintParts &= ~DataGridViewPaintParts.Focus;
        }

        // ── TOAST NOTIFICATION ───────────────────────────────────────────────

        private void ShowToast(string message, Color color)
        {
            Panel toast = new Panel
            {
                Size = new Size(320, 44),
                BackColor = color,
                Location = new Point(pnlMain.Width - 340, pnlMain.Height - 130)
            };
            toast.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = new GraphicsPath())
                {
                    Rectangle r = new Rectangle(0, 0, toast.Width - 1, toast.Height - 1);
                    int d = 10;
                    gp.AddArc(r.X, r.Y, d * 2, d * 2, 180, 90);
                    gp.AddArc(r.Right - d * 2, r.Y, d * 2, d * 2, 270, 90);
                    gp.AddArc(r.Right - d * 2, r.Bottom - d * 2, d * 2, d * 2, 0, 90);
                    gp.AddArc(r.X, r.Bottom - d * 2, d * 2, d * 2, 90, 90);
                    gp.CloseFigure();
                    Region = new Region(gp);
                    e.Graphics.FillPath(new SolidBrush(color), gp);
                }
                TextRenderer.DrawText(e.Graphics, message, UITheme.FontBold,
                    new Rectangle(0, 0, toast.Width, toast.Height), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            pnlMain.Controls.Add(toast);
            toast.BringToFront();

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 2800 };
            t.Tick += (s, e) =>
            {
                t.Stop();
                if (pnlMain.Controls.Contains(toast))
                    pnlMain.Controls.Remove(toast);
                toast.Dispose();
            };
            t.Start();
        }

        // ── HELPERS ──────────────────────────────────────────────────────────

        private static void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle rect, int radius)
        {
            int d = radius * 2;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.DrawPath(pen, path);
            }
        }
    }
}

