using Todo_4700228.Data;
using Todo_4700228.Models;

namespace Todo_4700228.Views;

// Permite pasar un objeto TodoItem a esta página desde otra parte del programa
[QueryProperty("Item", "Item")]
public partial class TodoItemPage : ContentPage
{
    // Variable para almacenar la tarea actual (no se usa directamente)
    TodoItem item;

    // Propiedad que maneja el enlace de datos con la interfaz (BindingContext)
    public TodoItem Item
    {
        get => BindingContext as TodoItem;
        set => BindingContext = value;
    }

    // Conexión a la base de datos SQLite
    TodoItemDatabase database;

    // Constructor: recibe la base de datos y carga los componentes
    public TodoItemPage(TodoItemDatabase todoItemDatabase)
    {
        InitializeComponent();
        database = todoItemDatabase;
    }

    // Botón "Save" ? guarda la tarea actual en la base de datos
    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Item.Name))
        {
            // Si no se escribió un nombre, muestra una alerta
            await DisplayAlert("Name Required", "Please enter a name for the todo item.", "OKI");
            return;
        }

        // Guarda o actualiza el elemento
        await database.SaveItemAsync(Item);

        // Regresa a la página anterior
        await Shell.Current.GoToAsync("..");
    }

    // Botón "Delete" ? elimina la tarea actual
    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        if (Item.ID == 0)
            return;

        await database.DeleteItemAsync(Item);
        await Shell.Current.GoToAsync("..");
    }

    // Botón "Cancel" ? vuelve atrás sin hacer cambios
    private async void Button_Clicked_2(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}