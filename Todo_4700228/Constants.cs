namespace Todo_4700228
{
    public static class Constants
    {
        // Nombre del archivo de la base de datos SQLite
        public const string DatabaseFilename = "TodoSQLite.db3";

        // Configuración de apertura: lectura, escritura, creación y caché compartida
        public const SQLite.SQLiteOpenFlags Flags =
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;

        // Ruta completa donde se guarda la base de datos dentro del dispositivo
        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}