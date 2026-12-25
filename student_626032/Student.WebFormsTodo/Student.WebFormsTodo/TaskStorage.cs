using System.Web;
using Student.Todo;

namespace Student.WebFormsTodo
{
    /// <summary>
    /// Хранит список задач текущего пользователя в сессии.
    /// </summary>
    public static class TaskStorage
    {
        private const string SessionKey = "Tasks";

        /// <summary>
        /// Список задач текущего пользователя.
        /// </summary>
        public static TodoList Tasks
        {
            get
            {
                var session = HttpContext.Current.Session;

                if (session[SessionKey] == null)
                {
                    session[SessionKey] = new TodoList();
                }

                return (TodoList)session[SessionKey];
            }
        }
    }
}