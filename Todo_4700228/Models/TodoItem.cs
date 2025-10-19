using SQLite;

namespace Todo_4700228.Models
{
    public class TodoItem
    {
        // Esta propiedad será la clave primaria de la tabla (ID único)
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        // Nombre o título de la tarea
        public string Name { get; set; }

        // Notas o descripción adicional sobre la tarea
        public string Notes { get; set; }

        // Indica si la tarea ya fue completada (true) o no (false)
        public bool Done { get; set; }
    }
}