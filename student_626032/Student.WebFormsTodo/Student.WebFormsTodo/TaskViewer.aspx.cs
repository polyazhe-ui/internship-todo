using System;
using System.Linq;
using System.Web.UI.WebControls;
using Student.Todo;

namespace Student.WebFormsTodo
{
    public partial class TaskViewer : System.Web.UI.Page 
    {
        private const string DeleteIndexKey = "DeleteIndex";

        /// <summary>
        /// Загружает страницу.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        /// <summary>
        /// Отображает список задач.
        /// </summary>
        private void BindGrid()
        {
            gvTasks.DataSource = TaskStorage.Tasks.Items.ToList();
            gvTasks.DataBind();
        }

        /// <summary>
        /// Кнопка «Добавить задачу».
        /// </summary>  
        protected void bAddTask_Click(object sender, EventArgs e)
        {
            Response.Redirect("CreateTask.aspx");
        }

        /// <summary>
        /// Обрабатывает команды в GridView.
        /// </summary>  
        protected void gvTasks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTask")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                TodoItem task = TaskStorage.Tasks.Items.ToList()[index];
                ViewState[DeleteIndexKey] = index;
                lConfirmDeletion.Text = $"Вы действительно хотите удалить задачу «{Server.HtmlEncode(task.Title)}»?";
                pnlConfirmDeletion.Visible = true;

            }
            else if (e.CommandName == "EditTask")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                TodoItem task = TaskStorage.Tasks.Items.ToList()[index];
                Session["EditingTask"] = TaskStorage.Tasks.Items.ToList()[index];
                Response.Redirect("CreateTask.aspx?mode=edit");
            }
        }

        /// <summary>
        /// Кнопка «Удалить» в панели подтверждения удаления.
        /// </summary>  
        protected void bDelete_Click(object sender, EventArgs e)
        {
            if (ViewState[DeleteIndexKey] is int index)
            {
                var items = TaskStorage.Tasks.Items.ToList();
                if (index >= 0 && index < items.Count)
                {
                    TaskStorage.Tasks.Remove(items[index]);
                }
            }

            ViewState.Remove(DeleteIndexKey);
            pnlConfirmDeletion.Visible = false;
            BindGrid();
        }

        /// <summary>
        /// Кнопка «Отмена» в панели подтверждения удаления.
        /// </summary>  
        protected void bCancelDeletion_Click(object sender, EventArgs e)
        {
            ViewState.Remove(DeleteIndexKey);
            pnlConfirmDeletion.Visible = false;
        }
    }
}