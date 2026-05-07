using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using windows_form_CRUD.Models;

namespace windows_form_CRUD.Data
{
    /// <summary>
    /// Implementación del repositorio de estudiantes usando MySQL.
    /// </summary>
    public class MySqlStudentRepository
    {
        private static MySqlStudentRepository _instance;
        public static MySqlStudentRepository Instance =>
            _instance ?? (_instance = new MySqlStudentRepository());

        private MySqlStudentRepository() { }

        // ── CONEXIÓN ──────────────────────────────────────────────

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(DbConfig.ConnectionString);
        }

        /// <summary>
        /// Prueba la conexión. Devuelve null si es exitosa, o el mensaje de error.
        /// </summary>
        public string TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return null;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // ── MAPEO ─────────────────────────────────────────────────

        private static Student MapReader(MySqlDataReader r)
        {
            return new Student
            {
                Id        = r.GetInt32("id"),
                FirstName = r.GetString("first_name"),
                LastName  = r.GetString("last_name"),
                Email     = r.GetString("email"),
                Phone     = r.IsDBNull(r.GetOrdinal("phone")) ? "" : r.GetString("phone"),
                BirthDate = r.GetDateTime("birth_date"),
                Career    = r.GetString("career"),
                Semester  = r.GetInt32("semester"),
                GPA       = (double)r.GetDecimal("gpa"),
                Status    = r.GetString("status")
            };
        }

        // ── CRUD ──────────────────────────────────────────────────

        public List<Student> GetAll()
        {
            var list = new List<Student>();
            const string sql = "SELECT * FROM students ORDER BY last_name, first_name";

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapReader(r));
            }
            return list;
        }

        public Student GetById(int id)
        {
            const string sql = "SELECT * FROM students WHERE id = @id";

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (MySqlDataReader r = cmd.ExecuteReader())
                        return r.Read() ? MapReader(r) : null;
                }
            }
        }

        public void Add(Student s)
        {
            const string sql = @"
                INSERT INTO students
                    (first_name, last_name, email, phone, birth_date, career, semester, gpa, status)
                VALUES
                    (@fn, @ln, @em, @ph, @bd, @ca, @se, @gp, @st)";

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    BindParams(cmd, s);
                    cmd.ExecuteNonQuery();
                    s.Id = (int)cmd.LastInsertedId;
                }
            }
        }

        public void Update(Student s)
        {
            const string sql = @"
                UPDATE students SET
                    first_name = @fn,
                    last_name  = @ln,
                    email      = @em,
                    phone      = @ph,
                    birth_date = @bd,
                    career     = @ca,
                    semester   = @se,
                    gpa        = @gp,
                    status     = @st
                WHERE id = @id";

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    BindParams(cmd, s);
                    cmd.Parameters.AddWithValue("@id", s.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            const string sql = "DELETE FROM students WHERE id = @id";

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Student> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();

            const string sql = @"
                SELECT * FROM students
                WHERE first_name LIKE @q
                   OR last_name  LIKE @q
                   OR email      LIKE @q
                   OR career     LIKE @q
                   OR status     LIKE @q
                ORDER BY last_name, first_name";

            var list = new List<Student>();
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@q", $"%{query}%");
                    using (MySqlDataReader r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapReader(r));
                }
            }
            return list;
        }

        // ── ESTADÍSTICAS ──────────────────────────────────────────

        public int CountAll()
        {
            return ExecuteScalar<int>("SELECT COUNT(*) FROM students");
        }

        public int TotalActive()
        {
            return ExecuteScalar<int>("SELECT COUNT(*) FROM students WHERE status='Activo'");
        }

        public int TotalEgresados()
        {
            return ExecuteScalar<int>("SELECT COUNT(*) FROM students WHERE status='Egresado'");
        }

        public double AverageGPA()
        {
            object val = ExecuteScalarObj("SELECT ROUND(AVG(gpa),2) FROM students");
            return val == DBNull.Value || val == null ? 0 : Math.Round(Convert.ToDouble(val), 2);
        }

        // ── HELPERS ───────────────────────────────────────────────

        private static void BindParams(MySqlCommand cmd, Student s)
        {
            cmd.Parameters.AddWithValue("@fn", s.FirstName);
            cmd.Parameters.AddWithValue("@ln", s.LastName);
            cmd.Parameters.AddWithValue("@em", s.Email);
            cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(s.Phone) ? (object)DBNull.Value : s.Phone);
            cmd.Parameters.AddWithValue("@bd", s.BirthDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@ca", s.Career);
            cmd.Parameters.AddWithValue("@se", s.Semester);
            cmd.Parameters.AddWithValue("@gp", s.GPA);
            cmd.Parameters.AddWithValue("@st", s.Status);
        }

        private T ExecuteScalar<T>(string sql)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    return (T)Convert.ChangeType(cmd.ExecuteScalar(), typeof(T));
            }
        }

        private object ExecuteScalarObj(string sql)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    return cmd.ExecuteScalar();
            }
        }
    }
}
