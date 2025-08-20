<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Plantas.aspx.cs" Inherits="CatalogoPlantasWeb.Plantas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Plantas</title>
    <style>
        table, th, td {
            border: 1px solid gray;
            border-collapse: collapse;
            padding: 8px;
        }

        input[type=text], select {
            width: 250px;
            margin-bottom: 8px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Gestión de Plantas</h2>

        <asp:Label ID="lblMensaje" runat="server" ForeColor="Green" />

        <br />
        <asp:TextBox ID="txtNombre" runat="server" Placeholder="Nombre de la planta" />
        <br />
        <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" Placeholder="Descripción" />
        <br />
        <asp:DropDownList ID="ddlCategorias" runat="server" />
        <br />
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
        <asp:HiddenField ID="hfIdPlanta" runat="server" />

        <hr />

        <asp:GridView ID="gvPlantas" runat="server" AutoGenerateColumns="False" OnRowCommand="gvPlantas_RowCommand">
            <Columns>
                <asp:BoundField DataField="IdPlanta" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                <asp:BoundField DataField="NombreCategoria" HeaderText="Categoría" />
                <asp:ButtonField ButtonType="Button" CommandName="Editar" Text="Editar" />
                <asp:ButtonField ButtonType="Button" CommandName="Eliminar" Text="Eliminar" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
