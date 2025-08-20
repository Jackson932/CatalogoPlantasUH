using System;
using System.Data;
using System.Data.SqlClient;
using CatalogoPlantasUH.CapaDatos;

namespace CatalogoPlantasWeb
{
    public partial class Categorias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCategorias();
            }
        }

        private void CargarCategorias()
        {
            DataTable dt = Datos.EjecutarSelect("sp_ObtenerCategorias");
            gvCategorias.DataSource = dt;
            gvCategorias.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                lblMensaje.Text = "Ingrese un nombre válido.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            SqlParameter[] parametros =
            {
                new SqlParameter("@Nombre", nombre)
            };

            if (string.IsNullOrEmpty(hfIdCategoria.Value))
            {
                // Crear
                Datos.EjecutarNonQuery("sp_InsertarCategoria", parametros);
                lblMensaje.Text = "Categoría agregada correctamente.";
            }
            else
            {
                // Actualizar
                SqlParameter[] parametrosActualizar =
                {
                    new SqlParameter("@IdCategoria", Convert.ToInt32(hfIdCategoria.Value)),
                    new SqlParameter("@Nombre", nombre)
                };

                Datos.EjecutarNonQuery("sp_ActualizarCategoria", parametrosActualizar);
                lblMensaje.Text = "Categoría actualizada correctamente.";
                hfIdCategoria.Value = "";
            }

            txtNombre.Text = "";
            CargarCategorias();
        }

        protected void gvCategorias_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int idCategoria = Convert.ToInt32(gvCategorias.Rows[index].Cells[0].Text);
            string nombre = gvCategorias.Rows[index].Cells[1].Text;

            if (e.CommandName == "Editar")
            {
                txtNombre.Text = nombre;
                hfIdCategoria.Value = idCategoria.ToString();
            }
            else if (e.CommandName == "Eliminar")
            {
                SqlParameter[] parametros =
                {
                    new SqlParameter("@IdCategoria", idCategoria)
                };

                Datos.EjecutarNonQuery("sp_EliminarCategoria", parametros);
                lblMensaje.Text = "Categoría eliminada correctamente.";
                CargarCategorias();
            }
        }
    }
}