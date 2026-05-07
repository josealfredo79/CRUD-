using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using windows_form_CRUD.Models;
using windows_form_CRUD.UI;

namespace windows_form_CRUD.Forms
{
    public class StudentDetailForm : Form
    {
        private readonly Student _student;
        private readonly bool _isEdit;

        private TextBox txtFirstName, txtLastName, txtEmail, txtPhone, txtGPA;
        private DateTimePicker dtpBirthDate;
        private ComboBox cmbCareer, cmbSemester, cmbStatus;
        private RoundedButton btnSave, btnCancel;

        public Student Result { get; private set; }

        public StudentDetailForm(Student student = null)
        {
            _isEdit = student != null;
            _student = student ?? new Student { BirthDate = DateTime.Today.AddYears(-18), Status = "Activo", Semester = 1, GPA = 0 };
            InitializeUI();
            if (_isEdit) PopulateFields();
        }

        private void InitializeUI()
        {
            Text = _isEdit ? "Editar Estudiante" : "Nuevo Estudiante";
            Size = new Size(520, 620);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UITheme.Background;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = UITheme.FontBody;

            // ── Header ──────────────────────────────────────────────
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = UITheme.Primary
            };

            Panel avatarPanel = new Panel
            {
                Size = new Size(50, 50),
                Location = new Point(25, 15),
                BackColor = UITheme.PrimaryLight
            };
            avatarPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(0, 0, 49, 49);
                    e.Graphics.SetClip(gp);
                    e.Graphics.FillEllipse(new SolidBrush(UITheme.PrimaryLight), 0, 0, 49, 49);
                }
                string emoji = _isEdit ? "✏️" : "➕";
                TextRenderer.DrawText(e.Graphics, emoji, new Font("Segoe UI Emoji", 18f),
                    new Rectangle(0, 0, 50, 50), UITheme.Primary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            Label lblHeaderTitle = new Label
            {
                Text = _isEdit ? "Editar Estudiante" : "Registrar Nuevo Estudiante",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(85, 18)
            };
            Label lblHeaderSub = new Label
            {
                Text = _isEdit ? "Modifica los datos del estudiante" : "Completa el formulario para registrar",
                Font = UITheme.FontSmall,
                ForeColor = Color.FromArgb(200, 220, 255),
                AutoSize = true,
                Location = new Point(86, 44)
            };

            pnlHeader.Controls.AddRange(new Control[] { avatarPanel, lblHeaderTitle, lblHeaderSub });

            // ── Scroll panel ─────────────────────────────────────────
            Panel pnlScroll = new Panel
            {
                AutoScroll = true,
                Location = new Point(0, 80),
                Size = new Size(502, 450),
                BackColor = UITheme.Background
            };

            int y = 20;
            int labelW = 140;
            int fieldX = 170;
            int fieldW = 300;
            int rowH = 52;

            // Helper local
            Label MakeLabel(string text)
            {
                return new Label
                {
                    Text = text,
                    Font = UITheme.FontBold,
                    ForeColor = UITheme.TextSecondary,
                    AutoSize = true,
                    Location = new Point(25, y + 4)
                };
            }

            TextBox MakeTextBox(int maxLen = 100)
            {
                var tb = new TextBox
                {
                    Location = new Point(fieldX, y),
                    Size = new Size(fieldW, 28),
                    Font = UITheme.FontBody,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = UITheme.Surface,
                    MaxLength = maxLen
                };
                return tb;
            }

            // Nombres
            pnlScroll.Controls.Add(MakeLabel("Nombre *"));
            txtFirstName = MakeTextBox(60);
            pnlScroll.Controls.Add(txtFirstName);
            y += rowH;

            // Apellido
            pnlScroll.Controls.Add(MakeLabel("Apellido *"));
            txtLastName = MakeTextBox(60);
            pnlScroll.Controls.Add(txtLastName);
            y += rowH;

            // Email
            pnlScroll.Controls.Add(MakeLabel("Correo *"));
            txtEmail = MakeTextBox(120);
            pnlScroll.Controls.Add(txtEmail);
            y += rowH;

            // Teléfono
            pnlScroll.Controls.Add(MakeLabel("Teléfono"));
            txtPhone = MakeTextBox(20);
            pnlScroll.Controls.Add(txtPhone);
            y += rowH;

            // Fecha nacimiento
            pnlScroll.Controls.Add(MakeLabel("Nacimiento *"));
            dtpBirthDate = new DateTimePicker
            {
                Location = new Point(fieldX, y),
                Size = new Size(fieldW, 28),
                Font = UITheme.FontBody,
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today.AddYears(-15),
                MinDate = new DateTime(1950, 1, 1)
            };
            pnlScroll.Controls.Add(dtpBirthDate);
            y += rowH;

            // Carrera
            pnlScroll.Controls.Add(MakeLabel("Carrera *"));
            cmbCareer = new ComboBox
            {
                Location = new Point(fieldX, y),
                Size = new Size(fieldW, 28),
                Font = UITheme.FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCareer.Items.AddRange(new object[]
            {
                "Ingeniería en Sistemas", "Administración", "Contabilidad",
                "Derecho", "Medicina", "Psicología", "Arquitectura",
                "Comunicación", "Marketing", "Educación"
            });
            pnlScroll.Controls.Add(cmbCareer);
            y += rowH;

            // Semestre
            pnlScroll.Controls.Add(MakeLabel("Semestre *"));
            cmbSemester = new ComboBox
            {
                Location = new Point(fieldX, y),
                Size = new Size(100, 28),
                Font = UITheme.FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            for (int i = 1; i <= 12; i++) cmbSemester.Items.Add(i);
            pnlScroll.Controls.Add(cmbSemester);
            y += rowH;

            // GPA
            pnlScroll.Controls.Add(MakeLabel("Promedio *"));
            txtGPA = new TextBox
            {
                Location = new Point(fieldX, y),
                Size = new Size(100, 28),
                Font = UITheme.FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = UITheme.Surface
            };
            Label lblGpaHint = new Label
            {
                Text = "(0.0 – 10.0)",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextSecondary,
                AutoSize = true,
                Location = new Point(fieldX + 108, y + 6)
            };
            pnlScroll.Controls.Add(txtGPA);
            pnlScroll.Controls.Add(lblGpaHint);
            y += rowH;

            // Estado
            pnlScroll.Controls.Add(MakeLabel("Estado *"));
            cmbStatus = new ComboBox
            {
                Location = new Point(fieldX, y),
                Size = new Size(150, 28),
                Font = UITheme.FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Activo", "Inactivo", "Egresado", "Suspendido" });
            pnlScroll.Controls.Add(cmbStatus);
            y += rowH + 10;

            pnlScroll.AutoScrollMinSize = new Size(0, y);

            // ── Footer con botones ────────────────────────────────────
            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = UITheme.Surface
            };

            Panel separator = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UITheme.Border };
            pnlFooter.Controls.Add(separator);

            btnSave = new RoundedButton
            {
                Text = _isEdit ? "💾   Guardar Cambios" : "✔   Registrar Estudiante",
                Size = new Size(210, 42),
                Location = new Point(pnlFooter.Width - 350, 15),
                CornerRadius = 10
            };
            btnSave.SetColors(UITheme.Accent, Color.FromArgb(5, 150, 105));

            btnCancel = new RoundedButton
            {
                Text = "✕   Cancelar",
                Size = new Size(128, 42),
                Location = new Point(pnlFooter.Width - 144, 15),
                CornerRadius = 10
            };
            btnCancel.SetColors(Color.FromArgb(100, 116, 139), Color.FromArgb(71, 85, 105));

            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Resize += (s, e) =>
            {
                btnSave.Location   = new Point(pnlFooter.Width - 352, 15);
                btnCancel.Location = new Point(pnlFooter.Width - 144, 15);
            };

            Controls.Add(pnlHeader);
            Controls.Add(pnlScroll);
            Controls.Add(pnlFooter);

            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void PopulateFields()
        {
            txtFirstName.Text = _student.FirstName;
            txtLastName.Text  = _student.LastName;
            txtEmail.Text     = _student.Email;
            txtPhone.Text     = _student.Phone;
            dtpBirthDate.Value = _student.BirthDate;
            txtGPA.Text       = _student.GPA.ToString("F1");

            int careerIdx = cmbCareer.Items.IndexOf(_student.Career);
            if (careerIdx >= 0) cmbCareer.SelectedIndex = careerIdx;

            int semIdx = cmbSemester.Items.IndexOf(_student.Semester);
            if (semIdx >= 0) cmbSemester.SelectedIndex = semIdx;

            int statusIdx = cmbStatus.Items.IndexOf(_student.Status);
            if (statusIdx >= 0) cmbStatus.SelectedIndex = statusIdx;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!Validate()) return;

            Result = new Student
            {
                Id        = _student.Id,
                FirstName = txtFirstName.Text.Trim(),
                LastName  = txtLastName.Text.Trim(),
                Email     = txtEmail.Text.Trim(),
                Phone     = txtPhone.Text.Trim(),
                BirthDate = dtpBirthDate.Value,
                Career    = cmbCareer.SelectedItem?.ToString(),
                Semester  = (int)cmbSemester.SelectedItem,
                GPA       = double.Parse(txtGPA.Text.Trim()),
                Status    = cmbStatus.SelectedItem?.ToString()
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        private new bool Validate()
        {
            void Shake(Control c) { c.BackColor = Color.FromArgb(254, 226, 226); }
            void Reset(Control c) { c.BackColor = UITheme.Surface; }

            bool ok = true;

            Reset(txtFirstName); Reset(txtLastName); Reset(txtEmail); Reset(txtGPA);

            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) { Shake(txtFirstName); ok = false; }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))  { Shake(txtLastName);  ok = false; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@")) { Shake(txtEmail); ok = false; }
            if (cmbCareer.SelectedIndex < 0)  { ok = false; }
            if (cmbSemester.SelectedIndex < 0) { ok = false; }
            if (cmbStatus.SelectedIndex < 0)   { ok = false; }

            if (!double.TryParse(txtGPA.Text, out double gpa) || gpa < 0 || gpa > 10)
            {
                Shake(txtGPA);
                ok = false;
            }

            if (!ok)
            {
                MessageBox.Show("Por favor corrige los campos marcados en rojo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return ok;
        }
    }
}
