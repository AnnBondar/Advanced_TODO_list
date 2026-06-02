namespace Advanced_TODO_list.Models;

public class TodoList
{
    public string Name { get; set; } = "";
    public List<TodoItem> Items { get; set; } = new();
}