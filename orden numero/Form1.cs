using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace orden_numero
{
    public partial class Form1 : Form
    {
        private int[] arr;
        private int indiceActual = 0;
        private int cantidadNumeros = 0;
        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Bienvenido al programa de ordenamiento de números. Primero, ingresa la cantidad de números que deseas guardar y haz clic en 'Siguiente'. Luego, ingresa cada número y haz clic en 'Guardar' para almacenarlos. Finalmente, puedes eliminar todo con el botón 'Eliminar'.");

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtnum_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void btnsigiente_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtnum.Text, out cantidadNumeros) && cantidadNumeros > 0)
            {
                arr = new int[cantidadNumeros]; // Creamos el arreglo con el tamaño pedido
                indiceActual = 0;
                listView1.Items.Clear(); // Limpiamos la lista por si había algo antes

                MessageBox.Show($"Arreglo listo para {cantidadNumeros} números. Empieza a guardarlos.");
                txtnum.Clear();
                txtnum.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, ingresa una cantidad válida de números.");
            }

        }

        private void btnguarda_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnum.Text))
            {
                MessageBox.Show("No hay nada que guardar.");
                return; // Detiene el código para que no haga nada más
            }

            // 2. Si NO está vacío, intentamos guardar el número
            if (arr != null && indiceActual < arr.Length)
            {
                if (int.TryParse(txtnum.Text, out int numero))
                {
                    // Se guardó con éxito en el arreglo
                    arr[indiceActual] = numero;
                    listView1.Items.Add(numero.ToString());

                    indiceActual++;
                    MessageBox.Show($"Número {numero} guardado en la posición {indiceActual}.");

                    txtnum.Clear();
                    txtnum.Focus();

                    // 3. Verificamos si ya se llenó el arreglo
                    if (indiceActual == arr.Length)
                    {
                        MessageBox.Show("¡Ya completaste todos los números!");
                    }

                }

            }
        }
            

        private void btneliminar_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            txtnum.Clear();
            MessageBox.Show("Memoria liberada y lista limpia.");
        }
    }
}
