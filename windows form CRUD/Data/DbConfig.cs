using System.Configuration;

namespace windows_form_CRUD.Data
{
    /// <summary>
    /// Gestiona la cadena de conexión a MySQL.
    /// Edita los valores en App.config antes de ejecutar.
    /// </summary>
    public static class DbConfig
    {
        public static string Server   => ConfigurationManager.AppSettings["db_server"]   ?? "localhost";
        public static string Port     => ConfigurationManager.AppSettings["db_port"]     ?? "3306";
        public static string Database => ConfigurationManager.AppSettings["db_name"]     ?? "edumanager";
        public static string User     => ConfigurationManager.AppSettings["db_user"]     ?? "root";
        public static string Password => ConfigurationManager.AppSettings["db_password"] ?? "";

        public static string ConnectionString =>
            $"Server={Server};Port={Port};Database={Database};Uid={User};Pwd={Password};" +
            "CharSet=utf8mb4;SslMode=None;AllowPublicKeyRetrieval=True;Connect Timeout=10;";
    }
}
