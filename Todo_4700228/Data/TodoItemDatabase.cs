using SQLite;
using Todo_4700228.Models;

namespace Todo_4700228.Data
{
    public class TodoItemDatabase
    {
        // Conexión a la base de datos SQLite.
        SQLiteAsyncConnection Database;

        public TodoItemDatabase()
        {
        }

        async Task Inint()
        {
            if (Database is not null)
                return;

            // Crea la conexión usando la ruta y banderas de configuración
            Database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

            var result = await Database.CreateTableAsync<TodoItem>();
        }

        // Obtiene todos los elementos de la base de datos
        public async Task<List<TodoItem>> GetItemsAsync()
        {
            await Inint(); // Asegura que la base esté lista
            return await Database.Table<TodoItem>().ToListAsync();
        }

        // Obtiene solo las tareas que no están marcadas como hechas
        public async Task<List<TodoItem>> GetItemsNotDoneAsync()
        {
            await Inint();
            // Filtra las tareas según el campo Done (verdadero o falso)
            return await Database.Table<TodoItem>().Where(t => t.Done).ToListAsync();
        }

        // Obtiene una tarea específica por su ID
        public async Task<TodoItem> GetItemAsync(int id)
        {
            await Inint();
            return await Database.Table<TodoItem>()
                                 .Where(i => i.ID == id)
                                 .FirstOrDefaultAsync();
        }

        // Guarda (inserta o actualiza) una tarea en la base de datos
        public async Task<int> SaveItemAsync(TodoItem item)
        {
            await Inint();

            if (item.ID != 0)
            {
                // Si la tarea ya existe (tiene ID), se actualiza
                return await Database.UpdateAsync(item);
            }
            else
            {
                // Si no tiene ID, se inserta como nueva tarea
                return await Database.InsertAsync(item);
            }
        }

        // Elimina una tarea de la base de datos
        public async Task<int> DeleteItemAsync(TodoItem item)
        {
            await Inint();
            return await Database.DeleteAsync(item);
        }
    }
}