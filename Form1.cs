// Autor: Daniel Aguiluz
// NIE: 6376149

using System.Data;
using System.Data.OleDb;
namespace EjercicioPrac36376149
{
    public partial class Form1 : Form
    {
        OleDbConnection con = new OleDbConnection(
      @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\josea\Documents\Pinturas.accdb");
        int idSeleccionado = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }
        void cargarDatos()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\josea\Documents\Pinturas.accdb"))
                {
                    con.Open();

                    OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Presupuestos", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvPresupuestos.DataSource = dt;
                } // la conexión se cierra automáticamente aquí
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\josea\Documents\Pinturas.accdb"))
                {
                    con.Open();

                    string query = "INSERT INTO Presupuestos (cliente, metros, precio, total) VALUES (@cliente, @metros, @precio, @total)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@cliente", txtCliente.Text);
                        cmd.Parameters.AddWithValue("@metros", Convert.ToDouble(txtMetros.Text));
                        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(txtPrecio.Text));
                        cmd.Parameters.AddWithValue("@total", Convert.ToDouble(txtTotal.Text));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Datos guardados correctamente");
                cargarDatos(); // refresca la tabla
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvPresupuestos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPresupuestos.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells["id"].Value);

                txtCliente.Text = fila.Cells["cliente"].Value.ToString();
                txtMetros.Text = fila.Cells["metros"].Value.ToString();
                txtPrecio.Text = fila.Cells["precio"].Value.ToString();
                txtTotal.Text = fila.Cells["total"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show("Selecciona un registro");
                    return;
                }

                con.Open();

                string query = "DELETE FROM Presupuestos WHERE id=@id";

                OleDbCommand cmd = new OleDbCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idSeleccionado);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Registro eliminado");

                cargarDatos();

                // limpiar campos
                txtCliente.Clear();
                txtMetros.Clear();
                txtPrecio.Clear();
                txtTotal.Clear();
                idSeleccionado = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "UPDATE Presupuestos SET cliente=@cliente, metros=@metros, precio=@precio, total=@total WHERE id=@id";

                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue("@cliente", txtCliente.Text);
                cmd.Parameters.AddWithValue("@metros", Convert.ToDouble(txtMetros.Text));
                cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(txtPrecio.Text));
                cmd.Parameters.AddWithValue("@total", Convert.ToDouble(txtTotal.Text));
                cmd.Parameters.AddWithValue("@id", idSeleccionado);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Datos modificados");

                cargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double metros = Convert.ToDouble(txtMetros.Text);
            double precio = Convert.ToDouble(txtPrecio.Text);

            double total = metros * precio;

            txtTotal.Text = total.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
