<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Categorias.aspx.cs" Inherits="CatalogoPlantasWeb.Categorias" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Categorías</title>
    <style>
        /* Estilos básicos */
        table, th, td {
            border: 1px solid gray;
            border-collapse: collapse;
            padding: 8px;
        }

        input[type=text] {
            width: 200px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Gestión de Categorías</h2>

        <asp:Label ID="lblMensaje" runat="server" ForeColor="Green"></asp:Label>
        <br />

        <asp:TextBox ID="txtNombre" runat="server" Placeholder="Nombre categoría"></asp:TextBox>
        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
        <asp:HiddenField ID="hfIdCategoria" runat="server" />

        <hr />

        <asp:GridView ID="gvCategorias" runat="server" AutoGenerateColumns="False" OnRowCommand="gvCategorias_RowCommand">
            <Columns>
                <asp:BoundField DataField="IdCategoria" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:ButtonField ButtonType="Button" CommandName="Editar" Text="Editar" />
                <asp:ButtonField ButtonType="Button" CommandName="Eliminar" Text="Eliminar" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
