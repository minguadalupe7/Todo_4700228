using System.Collections.ObjectModel;
using Todo_4700228.Models;
using Todo_4700228.Data;
using Todo_4700228.Views;

namespace Todo_4700228.Views;

public partial class TodoListPage : ContentPage
{
    // Objeto para acceder a la base de datos SQLite
    TodoItemDatabase database;

    // Colección observable que se enlaza al CollectionView en la interfaz
    public ObservableCollection<TodoItem> Items { get; set; } = new();

    // Constructor: recibe la base de datos, inicializa la vista y establece el contexto de datos
    public TodoListPage(TodoItemDatabase todoItemDatabase)
    {
        InitializeComponent();
        database = todoItemDatabase;
        BindingContext = this; // Conecta la lista 'Items' con la vista XAML
    }

    // Se ejecuta cada vez que la página vuelve a mostrarse (por ejemplo, al volver desde otra vista)
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        // Obtiene la lista de tareas desde la base de datos
        var items = await database.GetItemsAsync();

        // Actualiza la lista visual de forma segura desde el hilo principal
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);
        });
    }

    // Se ejecuta cuando el usuario selecciona una tarea de la lista
    private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not TodoItem item)
            return;

        // Navega a la página de edición, enviando el objeto seleccionado
        await Shell.Current.GoToAsync(nameof(TodoItemPage), true, new Dictionary<string, object>
        {
            ["Item"] = item
        });
    }

    // Se ejecuta cuando se hace clic en "Add New Item"
    private async void Button_Clicked(object sender, EventArgs e)
    {
        // Crea una nueva tarea vacía y abre la página de edición
        await Shell.Current.GoToAsync(nameof(TodoItemPage), true, new Dictionary<string, object>
        {
            ["Item"] = new TodoItem()
        });
    }
}
