<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateTask.aspx.cs" Inherits="Student.WebFormsTodo.CreateTask" %>

<!DOCTYPE html>
<html lang="ru">
<head runat="server">
    <meta charset="utf-8" />
    <title>Новая задача</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h1 class="mb-3">Новая задача</h1>

        <%-- Аналог MessageBox с ошибкой --%>
        <asp:Label ID="lError" runat="server" Visible="false" CssClass="alert alert-danger d-block" />

        <div class="mb-3">
            <label class="form-label" for="tbTaskTitle">Текст задачи:</label>
            <asp:TextBox ID="tbTaskTitle" runat="server" CssClass="form-control"
                placeholder="Введите заголовок задачи..." />
        </div>

        <div class="mb-3">
            <label class="form-label" for="tbTaskDescription">Описание задачи:</label>
            <asp:TextBox ID="tbTaskDescription" runat="server" CssClass="form-control"
                TextMode="MultiLine" Rows="6"
                placeholder="Введите описание задачи..." />
        </div>

        <asp:Button ID="bCancel" runat="server" Text="Отмена"
            CssClass="btn btn-secondary" OnClick="bCancel_Click" />
        <asp:Button ID="bCreateTask" runat="server" Text="Создать"
            CssClass="btn btn-primary" OnClick="bCreateTask_Click" />

    </form>
</body>
</html>
