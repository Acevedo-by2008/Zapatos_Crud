using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            cargarEspecialidad();
        }
        //creando el metodo cargar especialidad o categoria

        private void cargarEspecialidad()
        {
            cbCategoria.DataSource=null;
            cbCategoria.DataSource = Categoria.cargarCategoria();
            //ahora voy a usar el display member
            cbCategoria.DisplayMember = "Nombre";
            cbCategoria.ValueMember = "id";
            //el -1 sitve para que no salga nada al cargar lista

            cbCategoria.SelectedIndex = -1;

            cbActualizar.DataSource = null;
            cbActualizar.DataSource = Categoria.cargarCategoria();
            cbActualizar.DisplayMember = "Nombre";
            cbActualizar.ValueMember = "id";
            cbActualizar.SelectedIndex = -1;
        }

        private void cargarZapatos()
        {
            dgvInventario.DataSource = null;
            dgvInventario.DataSource = Zapato.cargarZapato();

            dgvActualizar.DataSource = null;
            dgvActualizar.DataSource = Zapato.cargarZapato();
        }


        private void cbActualizar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tpActualizarInformacion_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zap = new Zapato();
                zap.Nombre=txtNombreZapato.Text;
                zap.Precio = double.Parse(txtPrecioZapato.Text);
                zap.FechaCreacion = dtpFechaRegistro.Value;
                zap.IdCategoria = Convert.ToInt32(cbCategoria.SelectedValue);
                zap.ImageURL = "";
                zap.insertarZapatos();
                cargarZapatos();
                MessageBox.Show("excelente datos registrados", "Datos correctos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex, "error de informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
             
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Zapato zapatoEliminar = new Zapato();
            int id = int.Parse(dgvInventario.CurrentRow.Cells[0].Value.ToString());
            string registroEliminar = dgvInventario.CurrentRow.Cells[1].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres eliminar este registro\n" + registroEliminar, "Advertencia eliminaras un Registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                if (zapatoEliminar.eliminarZapato(id) == true) ;
                MessageBox.Show("Registro Eliminados\n"+ registroEliminar, "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarZapatos() ;
            }
            else 
            {

            }
        }
    }
}
