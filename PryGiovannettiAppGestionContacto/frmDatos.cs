using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PryGiovannettiAppGestionContacto
{
    public partial class frmVerContacto : Form
    {
        public frmVerContacto()
        {
            InitializeComponent();
        }
        // Declaracion de variables 
        public string[] vecContacto = new string[5];
        int indice = 0;

        private int indiceActual = 0; // Índice usado para la navegación
        private int totalContactos = 0; // Almacena cuántos contactos reales hay

        //variable auxiliar para concatenar y mostrar al array
        string resultado = "";


        //Variables para grilla
        int fila = 0;
        int col = 0;
        private void frmVerContacto_Load(object sender, EventArgs e)
        {
            //mostramos la primera posición del array y deshabilitamos el btnAtras para evitar errores
            lblDatos.Text = vecContacto[0];
            btnAtras.Enabled = false;

            //Recorremos el array hasta que se finalice o encuentre una posición vacia, luego mostramos
            while (indice < vecContacto.Length && !string.IsNullOrEmpty(vecContacto[indice]))
            {
                //Acumulamos los valores en la variable auxiliar 
                resultado += vecContacto[indice] + '\n';
                indice++;
            }

            lblDatos.Text = vecContacto[0];


            //Configurar la primera columna para que sea de sólo lectura
            dgvDatosContacto.Columns[0].ReadOnly = true;
            dgvDatosContacto.Columns[1].ReadOnly = true;

            //Mostrar datos almacenados en la grilla
            // Limpiamos filas anteriores
            dgvDatosContacto.Rows.Clear();
            totalContactos = 0;

            // Si no tenés columnas en el diseñador, las creamos
            if (dgvDatosContacto.Columns.Count == 0)
            {
                dgvDatosContacto.Rows.Add(vecContacto[indice]);
                dgvDatosContacto.Rows.Add(vecContacto[indice]);
            }

            // Asegura que las columnas existen y son de solo lectura usando los nombres
            if (dgvDatosContacto.Columns.Contains("colNombres"))
            {
                dgvDatosContacto.Columns["colNombres"].ReadOnly = true;
            }
            if (dgvDatosContacto.Columns.Contains("ColTelefonos"))
            {
                dgvDatosContacto.Columns["ColTelefonos"].ReadOnly = true;
            }
            // Recorremos los arrays y agregamos solo las posiciones con datos
            int max = Math.Min(vecContacto.Length, vecContacto.Length);
            for (int i = 0; i < max; i++)
            {
                // chequeamos que la posición tenga algo
                if (!string.IsNullOrEmpty(vecContacto[i]) || !string.IsNullOrEmpty(vecContacto[i]))
                {
                    dgvDatosContacto.Rows.Add(vecContacto[i], vecContacto[i]);

                    totalContactos++;
                }
            }
        }


        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            //muestra el valor siguiente a la posicion actual del array
            indice = 0;
            indice++; // indice = indice + 1
            lblDatos.Text = vecContacto[indice];

            //validamos no pasar el liite de dimencion del array
            if (vecContacto.Length <= (indice + 1))
            {
                btnSiguiente.Enabled = false;
            }
            //validamos que en la siguiente posicion haya algo que mostrar
            if (vecContacto[indice + 1] is not null)
            {
                btnSiguiente.Enabled = true;
            }
            else
            {
                btnSiguiente.Enabled = false;
            }

            //habilitamos el btnAtras que se encuntra deshabilitado
            btnAtras.Enabled = true;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            //muestra el valor anterior en la posicion actual del array
            indice--;
            lblDatos.Text = vecContacto[indice];

            //validacion si estamos en posicion 0, se deshabilita el btnAtras
            if (vecContacto.Length == (indice - 1))
            {
                btnAtras.Enabled = false;
            }

            //Validacion para no pasar de la dimension del array
            if (indice < 5)
            {
                btnAtras.Enabled = true;
            }
        }
    }
}
