<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TaskViewer.aspx.cs" Inherits="Student.WebFormsTodo.TaskViewer" %>

<!DOCTYPE html>
<html lang="ru">
<head runat="server">
    <meta charset="utf-8" />
    <title>Todo</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h1 class="mb-3">Todo</h1>

        <asp:Button ID="bAddTask" runat="server"
            Text="Добавить задачу"
            CssClass="btn btn-primary mb-3"
            OnClick="bAddTask_Click" />

        <asp:GridView ID="gvTasks" runat="server"
            AutoGenerateColumns="false"
            CssClass="table table-striped"
            GridLines="None"
            OnRowCommand="gvTasks_RowCommand">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Задача" />
                <asp:BoundField DataField="Description" HeaderText="Описание" />

                <asp:TemplateField HeaderText="Удалить">
                    <ItemTemplate>
                        <asp:Button runat="server"
                            Text="Удалить"
                            CssClass="btn btn-danger btn-sm"
                            CommandName="DeleteTask"
                            CommandArgument='<%# Container.DataItemIndex %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Изменить">
                    <ItemTemplate>
                        <asp:Button runat="server"
                            Text="Изменить"
                            CssClass="btn btn-primary btn-sm"
                            CommandName="EditTask"
                            CommandArgument='<%# Container.DataItemIndex %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

            <EmptyDataTemplate>
                <div class="alert alert-info text-center my-3" role="alert">
                    <h5 class="alert-heading mb-1">Задач пока нет</h5>
                    <p class="mb-0">Добавьте первую задачу, чтобы она появилась в списке.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>

        <asp:Panel ID="pnlConfirmDeletion" runat="server" Visible="false" CssClass="alert alert-warning">
            <asp:Label ID="lConfirmDeletion" runat="server" />
            <div class="mt-2">
                <asp:Button ID="bCancelDeletion" runat="server" Text="Отмена"
                    CssClass="btn btn-secondary" OnClick="bCancelDeletion_Click" />
                <asp:Button ID="bDelete" runat="server" Text="Удалить"
                    CssClass="btn btn-danger" OnClick="bDelete_Click" />
            </div>
        </asp:Panel>

    </form>
</body>
</html>

