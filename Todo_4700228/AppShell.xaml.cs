using Todo_4700228.Views;

namespace Todo_4700228
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Se registran las rutas de navegación
            Routing.RegisterRoute(nameof(TodoListPage), typeof(TodoListPage));
            Routing.RegisterRoute(nameof(TodoItemPage), typeof(TodoItemPage));
        }
    }
}