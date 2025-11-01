using CadParcial2ASCC;
using CadParcial2ASCC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CpParcial2ASCC
{
    public partial class Form1 : Form
    {
        private readonly Parcial2Context _context;

        public Form1(Parcial2Context context)
        {
            InitializeComponent();
            _context = context;

            // Configuraciones del DataGridView
            dgvProgramas.AutoGenerateColumns = true;
            dgvProgramas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProgramas.ReadOnly = true;

            // Cargar datos iniciales
            CargarCanales();
            CargarProgramas();
        }

        // Carga canales en el ComboBox
        private void CargarCanales()
        {
            try
            {
                var canales = _context.Canales.Where(c => c.Estado == 1).ToList();

                // Si no hay canales crea un demo
                if (!canales.Any())
                {
                    var demo = new Canal { Nombre = "Canal demo", Frecuencia = "101.1", Estado = 1 };
                    _context.Canales.Add(demo);
                    _context.SaveChanges();
                    canales = _context.Canales.Where(c => c.Estado == 1).ToList();
                }

                cmbCanal.DataSource = canales;
                cmbCanal.DisplayMember = "Nombre";
                cmbCanal.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando canales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Carga programas en el DataGridView
        private void CargarProgramas()
        {
            try
            {
                var lista = _context.Programas
                    .Include(p => p.Canal)
                    .Where(p => p.Estado == 1)
                    .ToList();

                dgvProgramas.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando programas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cuando se selecciona una fila, llenar los campos
        private void dgvProgramas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProgramas.CurrentRow == null) return;
            if (dgvProgramas.CurrentRow.DataBoundItem is Programa p)
            {
                txtTitulo.Text = p.Titulo;
                txtDescripcion.Text = p.Descripcion;
                txtDuracion.Text = p.Duracion.ToString();
                txtProductor.Text = p.Productor;
                dtpFechaEstreno.Value = p.FechaEstreno == DateTime.MinValue ? DateTime.Today : p.FechaEstreno;
                chkEstado.Checked = p.Estado == 1;
                if (p.Canal != null) cmbCanal.SelectedValue = p.Canal.Id;
            }
        }

        // Botón Cargar: recarga los datos
        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarCanales();
            CargarProgramas();
            MessageBox.Show("Datos recargados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Botón Agregar: crea un nuevo programa
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Ingrese el título.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCanal.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un canal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var programa = new Programa
                {
                    Titulo = txtTitulo.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Duracion = int.TryParse(txtDuracion.Text.Trim(), out var d) ? d : 0,
                    Productor = txtProductor.Text.Trim(),
                    FechaEstreno = dtpFechaEstreno.Value.Date,
                    Estado = chkEstado.Checked ? 1 : 0,
                    IdCanal = (int)cmbCanal.SelectedValue
                };

                _context.Programas.Add(programa);
                _context.SaveChanges();

                CargarProgramas();
                LimpiarCampos();
                MessageBox.Show("Programa agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Actualizar: guarda cambios del programa seleccionado
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProgramas.CurrentRow == null) return;
                int id = (int)dgvProgramas.CurrentRow.Cells["Id"].Value;
                var existente = _context.Programas.Find(id);
                if (existente == null)
                {
                    MessageBox.Show("Programa no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                existente.Titulo = txtTitulo.Text.Trim();
                existente.Descripcion = txtDescripcion.Text.Trim();
                existente.Duracion = int.TryParse(txtDuracion.Text.Trim(), out var d) ? d : existente.Duracion;
                existente.Productor = txtProductor.Text.Trim();
                existente.FechaEstreno = dtpFechaEstreno.Value.Date;
                existente.Estado = chkEstado.Checked ? 1 : 0;
                existente.IdCanal = cmbCanal.SelectedValue != null ? (int)cmbCanal.SelectedValue : existente.IdCanal;

                _context.SaveChanges();
                CargarProgramas();
                MessageBox.Show("Programa actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Eliminar: confirmación y eliminación
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProgramas.CurrentRow == null) return;
                int id = (int)dgvProgramas.CurrentRow.Cells["Id"].Value;
                var existente = _context.Programas.Find(id);
                if (existente == null)
                {
                    MessageBox.Show("Programa no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resp = MessageBox.Show("¿Seguro que deseas eliminar el programa seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp == DialogResult.Yes)
                {
                    _context.Programas.Remove(existente);
                    _context.SaveChanges();
                    CargarProgramas();
                    MessageBox.Show("Programa eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Limpia los campos del formulario
        private void LimpiarCampos()
        {
            txtTitulo.Clear();
            txtDescripcion.Clear();
            txtDuracion.Clear();
            txtProductor.Clear();
            dtpFechaEstreno.Value = DateTime.Today;
            chkEstado.Checked = true;
            if (cmbCanal.Items.Count > 0) cmbCanal.SelectedIndex = 0;
        }

        private void dgvProgramas_SelectionChanged_1(object sender, EventArgs e)
        {
            //codigo en form1
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            //aqui ira el codigo para agregar un programa
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Ingrese el título.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCanal.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un canal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var programa = new Programa
                {
                    Titulo = txtTitulo.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Duracion = int.TryParse(txtDuracion.Text.Trim(), out var d) ? d : 0,
                    Productor = txtProductor.Text.Trim(),
                    FechaEstreno = dtpFechaEstreno.Value.Date,
                    Estado = chkEstado.Checked ? (short)1 : (short)0,
                    IdCanal = (int)cmbCanal.SelectedValue
                };

                _context.Programas.Add(programa);
                _context.SaveChanges();

                CargarProgramas();
                LimpiarCampos();
                MessageBox.Show("Programa agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnCargar_Click_1(object sender, EventArgs e)
        {
            CargarCanales();
            CargarProgramas();
            MessageBox.Show("Datos recargados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvProgramas.CurrentRow == null) return;
                int id = (int)dgvProgramas.CurrentRow.Cells["Id"].Value;
                var existente = _context.Programas.Find(id);
                if (existente == null)
                {
                    MessageBox.Show("Programa no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                existente.Titulo = txtTitulo.Text.Trim();
                existente.Descripcion = txtDescripcion.Text.Trim();
                existente.Duracion = int.TryParse(txtDuracion.Text.Trim(), out var d) ? d : existente.Duracion;
                existente.Productor = txtProductor.Text.Trim();
                existente.FechaEstreno = dtpFechaEstreno.Value.Date;
                existente.Estado = chkEstado.Checked ? (short)1 : (short)0;
                existente.IdCanal = cmbCanal.SelectedValue != null ? (int)cmbCanal.SelectedValue : existente.IdCanal;

                _context.SaveChanges();
                CargarProgramas();
                MessageBox.Show("Programa actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvProgramas.CurrentRow == null) return;
                int id = (int)dgvProgramas.CurrentRow.Cells["Id"].Value;
                var existente = _context.Programas.Find(id);
                if (existente == null)
                {
                    MessageBox.Show("Programa no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resp = MessageBox.Show("¿Seguro que deseas eliminar el programa seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp == DialogResult.Yes)
                {
                    // Eliminación física:
                    _context.Programas.Remove(existente);


                    _context.SaveChanges();
                    CargarProgramas();
                    MessageBox.Show("Programa eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
