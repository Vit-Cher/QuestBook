using System.Collections.ObjectModel;
using System;
using QuestBook.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QuestBook
{
    public partial class MainPage : ContentPage
    {
        private ToDoDatabase.DatabaseHelper dbHelper;
        

        public MainPage()
        {
            InitializeComponent();
            var dbPath = Path.Combine(FileSystem.Current.AppDataDirectory, "todos.db");
            dbHelper = new ToDoDatabase.DatabaseHelper(dbPath);
            RefreshTasks();
        }

        private void AddTask_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(newTaskTitle.Text))
            {
                var task = new TodoItem { Title = newTaskTitle.Text };
                dbHelper.AddTodo(task);
                RefreshTasks();
                newTaskTitle.Text = "";
                
            }
        }

        private void RefreshTasks()
        {
            taskList.ItemsSource = dbHelper.GetTodos();
        }

        private void TaskList_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                var selectedTask = (TodoItem)e.SelectedItem;
                selectedTask.IsComplete = !selectedTask.IsComplete;
                
                dbHelper.UpdateTodo(selectedTask);
                RefreshTasks();
            }
        }
        private void DeleteClick(object sender, EventArgs e)
        {
            foreach (var task in dbHelper.GetTodos().Where(x => x.IsComplete))
            {
                dbHelper.RemoveTodo(task.Id);
            }
            RefreshTasks();
        }

        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            var button = sender as ImageButton;

            if (button != null && button.BindingContext is TodoItem taskItem)
            {
                taskItem.IsMain = !taskItem.IsMain;
                dbHelper.UpdateTodo(taskItem);
                RefreshTasks();
            }
        }
    }
}
