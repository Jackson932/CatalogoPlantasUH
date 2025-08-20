<%@ Master Language="C#" AutoEventWireup="true" CodeBehind="Master.aspx.cs" Inherits="CatalogoPlantasWeb.Site" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Catálogo de Plantas</title>
    <style>
        body {
            font-family: Arial;
            margin: 0;
            padding: 0;
            background-color: #f5f5f5;
        }

        header {
            background-color: #4CAF50;
            color: white;
            padding: 10px;
        }

        nav {
            background-color: #ddd;
            padding: 10px;
        }

        nav a {
            margin-right: 15px;
            text-decoration: none;
            font-weight: bold;
            color: #333;
        }

        main {
            padding: 20px;
        }
    </style>
</head>
<body>
    <form runat="server">
        <header>
            <h1>Catálogo de Plantas</h1>
        </header>
        <nav>
            <a href="Categorias.aspx">Categorías</a>
            <a href="Plantas.aspx">Plantas</a>
        </nav>
        <main>
            <asp:ContentPlaceHolder ID="MainContent" runat="server" />
        </main>
    </form>
</body>
</html>
