using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoR_Art
{
    public class Repositorio<T>
    {

        private T[] elementos = new T[10]; // arreglo fijo de tamaño 10
        private int contador = 0;          // cantidad actual de elementos

        public void Agregar(T elemento)
        {
            if (contador >= elementos.Length)
            {
                // Mostrar mensaje al usuario
                MessageBox.Show("No se pueden agregar más estudiantes. Repositorio lleno.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // salir del método
            }

            elementos[contador] = elemento;
            contador++;
        }

        public void Eliminar(int indice)
        {
            if (indice < 0 || indice >= contador)
            {
                MessageBox.Show("Índice fuera de rango.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            for (int i = indice; i < contador - 1; i++)
            {
                elementos[i] = elementos[i + 1];
            }
            elementos[contador - 1] = default(T);
            contador--;
        }

        public T[] Listar()
        {
            T[] listaActual = new T[contador];
            Array.Copy(elementos, listaActual, contador);
            return listaActual;
        }

        public int Contar()
        {
            return contador;
        }

    }
}
