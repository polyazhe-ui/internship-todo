using Student.Todo;
using System;

namespace Student.WebFormsTodo
{
    /// <summary>
    /// Страница создания и редактирования задачи.
    /// </summary>
    public partial class CreateTask : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["mode"] == "edit" && Session["EditingTask"] is TodoItem task)
                {
                    tbTaskTitle.Text = task.Title;
                    tbTaskDescription.Text = task.Description;
                    bCreateTask.Text = "Изменить";
                }
                else
                {
                    Session.Remove("EditingTask");
                }
            }
        }

        /// <summary>
        /// Кнопка «Создать» или «Изменить».
        /// </summary>
        protected void bCreateTask_Click(object sender, EventArgs e)
        {
            string taskTitle = tbTaskTitle.Text.Trim();

            if (string.IsNullOrEmpty(taskTitle))
            {
                lError.Text = "Введите заголовок задачи.";
                lError.Visible = true;
                tbTaskTitle.Focus();
                return;
            }

            if (Session["EditingTask"] is TodoItem task)
            {
                task.Title = taskTitle;
                task.Description = tbTaskDescription.Text.Trim();
                Session.Remove("EditingTask");
            }
            else
            {
                TaskStorage.Tasks.Add(new TodoItem
                {
                    Title = taskTitle,
                    Description = tbTaskDescription.Text.Trim()
                });
            }

            Response.Redirect("TaskViewer.aspx");
        }

        /// <summary>
        /// Кнопка «Отмена».
        /// </summary>
        protected void bCancel_Click(object sender, EventArgs e)
        {
            Session.Remove("EditingTask");
            Response.Redirect("TaskViewer.aspx");
        }
    }
}

