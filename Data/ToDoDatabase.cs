using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace QuestBook.Data
{
    internal class ToDoDatabase
    {
        public class DatabaseHelper
        {
            private readonly SQLiteConnection connection;

            public DatabaseHelper(string dbPath)
            {
                connection = new SQLiteConnection(dbPath);
                connection.CreateTable<TodoItem>();
                
            }

            public void AddTodo(TodoItem todo)
            {
                connection.Insert(todo);
            }

            public List<TodoItem> GetTodos()
            {
                return connection.Table<TodoItem>().ToList();
            }

            public void RemoveTodo(int id)
            {
                connection.Delete<TodoItem>(id);
            }

            public void UpdateTodo(TodoItem todo)
            {
                connection.Update(todo);
            }
        }
    }
}
