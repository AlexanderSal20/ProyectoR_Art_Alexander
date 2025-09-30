using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoR_Art
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Repositorio<Estudiantes> repo = new Repositorio<Estudiantes>();
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(txtId.Text) ||
        string.IsNullOrWhiteSpace(txtNombre.Text) ||
        string.IsNullOrWhiteSpace(txtEdad.Text) ||
        string.IsNullOrWhiteSpace(txtCalificacion.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos antes de guardar.", "Campos incompletos", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Estudiantes est = new Estudiantes
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Edad = int.Parse(txtEdad.Text),
                    Calificacion = double.Parse(txtCalificacion.Text)
                };

                repo.Agregar(est);
                MessageBox.Show("Estudiante registrado correctamente", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que los campos numéricos (ID, Edad, Calificación) tengan valores válidos.", 
                    "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Repositorio lleno", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Mostrar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var est in repo.Listar())
            {
                listBox1.Items.Add(est);
            }

        }
        private Estudiantes BuscarRecursivo(List<Estudiantes> lista, int id, int indice)
        {
            if (indice >= lista.Count)
                return null;

            if (lista[indice].Id == id)
                return lista[indice];

            return BuscarRecursivo(lista, id, indice + 1);
        }

        private void BUSCAR_Click(object sender, EventArgs e)
        {
            int idBuscado = int.Parse(txtId.Text);
            var est = BuscarRecursivo(repo.Listar().ToList(), idBuscado, 0);

            if (est != null)
                MessageBox.Show("Encontrado: " + est.ToString());
            else
                MessageBox.Show("No se encontró el estudiante");
        }

        private void Promedio_Click(object sender, EventArgs e)
        {
            var lista = repo.Listar();

            if (lista.Length == 0)
            {
                MessageBox.Show("No hay estudiantes registrados");
                return;
            }

            double suma = 0;
            foreach (var est in lista)
                suma += est.Calificacion;

            double promedio = suma / lista.Length;
            MessageBox.Show("Promedio de calificaciones: " + promedio.ToString("F2"));
        }
    }
}
