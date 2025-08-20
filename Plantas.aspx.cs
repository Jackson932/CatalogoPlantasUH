using CatalogoPlantasUH.CapaDatos;
using System;
using System.Data;
using System.Data.SqlClient;

namespace CatalogoPlantasWeb
{
    public partial class Plantas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCategorias();
                CargarPlantas();
            }
        }

        private void CargarCategorias()
        {
            DataTable dt = Datos.EjecutarSelect("sp_ObtenerCategorias");
            ddlCategorias.DataSource = dt;
            ddlCategorias.DataTextField = "Nombre";
            ddlCategorias.DataValueField = "IdCategoria";
            ddlCategorias.DataBind();
        }

        private void CargarPlantas()
        {
            DataTable dt = Datos.EjecutarSelect("sp_ObtenerPlantas");
            gvPlantas.DataSource = dt;
            gvPlantas.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();
            int idCategoria = int.Parse(ddlCategorias.SelectedValue);

            if (string.IsNullOrEmpty(nombre))
            {
                lblMensaje.Text = "El nombre es obligatorio.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (string.IsNullOrEmpty(hfIdPlanta.Value))
            {
                // Insertar
                SqlParameter[] parametros =
                {
                    new SqlParameter("@Nombre", nombre),
                    new SqlParameter("@Descripcion", descripcion),
                    new SqlParameter("@IdCategoria", idCategoria)
                };

                Datos.EjecutarNonQuery("sp_InsertarPlanta", parametros);
                lblMensaje.Text = "Planta registrada correctamente.";
            }
            else
            {
                // Actualizar
                SqlParameter[] parametros =
                {
                    new SqlParameter("@IdPlanta", Convert.ToInt32(hfIdPlanta.Value)),
                    new SqlParameter("@Nombre", nombre),
                    new SqlParameter("@Descripcion", descripcion),
                    new SqlParameter("@IdCategoria", idCategoria)
                };

                Datos.EjecutarNonQuery("sp_ActualizarPlanta", parametros);
                lblMensaje.Text = "Planta actualizada correctamente.";
                hfIdPlanta.Value = "";
            }

            txtNombre.Text = "";
            txtDescripcion.Text = "";
            CargarPlantas();
        }

        protected void gvPlantas_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int idPlanta = Convert.ToInt32(gvPlantas.Rows[index].Cells[0].Text);
            string nombre = gvPlantas.Rows[index].Cells[1].Text;
            string descripcion = gvPlantas.Rows[index].Cells[2].Text;
            string categoria = gvPlantas.Rows[index].Cells[3].Text;

            if (e.CommandName == "Editar")
            {
                txtNombre.Text = nombre;
                txtDescripcion.Text = descripcion;
                ddlCategorias.SelectedItem.Text = categoria;
                hfIdPlanta.Value = idPlanta.ToString();
            }
            else if (e.CommandName == "Eliminar")
            {
                SqlParameter[] parametros =
                {
                    new SqlParameter("@IdPlanta", idPlanta)
                };

                Datos.EjecutarNonQuery("sp_EliminarPlanta", parametros);
                lblMensaje.Text = "Planta eliminada correctamente.";
                CargarPlantas();
            }
        }
    }
}
