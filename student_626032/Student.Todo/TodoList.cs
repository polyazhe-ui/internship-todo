namespace Student.Todo
{
    /// <summary>
    /// Список задач.
    /// </summary>
    public class TodoList
    {
        /// <summary>
        /// Задачи списка.
        /// </summary>
        private readonly List<TodoItem> items = new List<TodoItem>();

        /// <summary>
        /// Возвращает задачи списка.
        /// </summary>
        public IReadOnlyList<TodoItem> Items => items;

        /// <summary>
        /// Возвращает количество задач в списке.
        /// </summary>
        public int Count => items.Count;

        /// <summary>
        /// Добавляет задачу в список.
        /// </summary>
        /// <param name="task">Добавляемая задача.</param>
        public void Add(TodoItem task)
        {
            items.Add(task);
        }

        /// <summary>
        /// Удаляет задачу из списка.
        /// </summary>
        /// <param name="task">Удаляемая задача.</param>
        public void Remove(TodoItem task)
        {
            items.Remove(task);
        }
    }
}