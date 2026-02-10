using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorCURP
{
    public partial class Form1 : Form
    {
        Dictionary<string, string> entidades = new Dictionary<string, string>()
            {
                {"AGUASCALIENTES", "AS"},
                {"BAJA CALIFORNIA", "BC"},
                {"BAJA CALIFORNIA SUR", "BS"},
                {"CAMPECHE", "CC"},
                {"CDMX", "DF"},
                {"CIUDAD DE MEXICO", "DF" },
                {"COAHUILA", "CL"},
                {"COLIMA", "CM"},
                {"CHIAPAS", "CS"},
                {"CHIHUAHUA", "CH"},
                {"DISTRITO FEDERAL", "DF"},
                {"DURANGO", "DG"},
                {"GUANAJUATO", "GT"},
                {"GUERRERO", "GR"},
                {"HIDALGO", "HG"},
                {"JALISCO", "JC"},
                {"MEXICO", "MC"},
                {"MICHOACAN", "MN"},    
                {"MORELOS", "MS"},
                {"NAYARIT", "NT"},
                {"NUEVO LEON", "NL"},
                {"OAXACA", "OC"},
                {"PUEBLA", "PL"},
                {"QUERETARO", "QT"},
                {"QUINTANA ROO", "QR"},
                {"SAN LUIS POTOSI", "SP"},
                {"SINALOA", "SL"},
                {"SONORA", "SR"},
                {"TABASCO", "TC"},
                {"TAMAULIPAS", "TS"},
                {"TLAXCALA", "TL"},
                {"VERACRUZ", "VZ"},
                {"YUCATAN", "YN"},
                {"ZACATECAS", "ZS"}
            };
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerarCURP_Click(object sender, EventArgs e)
        {
            string curp = "";
            if (verificarCampos()) { 
                try
                {
                    curp += txtApPa.Text.Substring(0, 1).ToUpper();
                    curp += obtenerPrimerVocal(txtApPa.Text.Substring(1));
                    curp += txtApMa.Text.Substring(0, 1).ToUpper();
                    curp += txtNombre.Text.Substring(0, 1).ToUpper();
                    curp += txtAnio.Text.Substring(2, 2);
                    curp += txtMes.Text.PadLeft(2, '0');
                    curp += txtDia.Text.PadLeft(2, '0');
                    curp += txtSexo.Text.Substring(0, 1).ToUpper();
                    curp += obtenerClaveEntidad(txtEstado.Text);
                    curp += obtenerSegundaConsonante(txtApPa.Text.Substring(1));
                    curp += obtenerSegundaConsonante(txtApMa.Text.Substring(1));
                    curp += obtenerSegundaConsonante(txtNombre.Text.Substring(1));
                    curp += obtenerClave();
                    lblCURP.Text = "CURP: " + curp;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al geneara la curp: " + ex.Message);
                    return;
                }
            }
        }

        private Boolean verificarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApPa.Text) ||
                string.IsNullOrWhiteSpace(txtApMa.Text) ||
                string.IsNullOrWhiteSpace(txtAnio.Text) ||
                string.IsNullOrWhiteSpace(txtMes.Text) ||
                string.IsNullOrWhiteSpace(txtDia.Text) ||
                string.IsNullOrWhiteSpace(txtSexo.Text) ||
                string.IsNullOrWhiteSpace(txtEstado.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return false;
            }
            if (txtNombre.Text.Length<2 || 
                txtApPa.Text.Length<2 ||
                txtApMa.Text.Length<2 )
            {
                MessageBox.Show("Por favor, utilice al menos 2 caracteres para nombre y apellidos");
                return false;
            }
            if(txtAnio.Text.Length<4)
            {
                MessageBox.Show("Por favor utilice formato de ano de 4 digitos");
                return false;
            }
            if(!esNumero(txtAnio.Text) || !esNumero(txtMes.Text) || !esNumero(txtDia.Text) )
            {
                MessageBox.Show("Por favor, asegurese de escribir solo numeros para la fecha");
                return false;
            }
            if(Int32.Parse(txtMes.Text) < 1 || Int32.Parse(txtMes.Text) > 12)
            {
                MessageBox.Show("Por favor, asegurese de escribir un mes valido entre 1 y 12");
                return false;
            }
            if(Int32.Parse(txtDia.Text) < 1 || Int32.Parse(txtDia.Text) > 31)
            {
                MessageBox.Show("Por favor, asegurese de escribir un dia valido entre 1 y 31");
                return false;
            }
            if (obtenerClaveEntidad(txtEstado.Text) == null)
            {
                MessageBox.Show("Por favor verifique que el estado este dentro de la Republica Mexicana");
                return false;
            }
            if(obtenerSexo(txtSexo.Text) == null)
            {
                MessageBox.Show("Por favor verifique que el sexo sea Masculino o H o Femenino o M");
                return false;
            }



            return true;
        }

        private string obtenerSegundaConsonante(string texto)
        {
            string consonantes = "BCDFGHJKLMNPQRSTVWXYZ";
            foreach (char c in texto.ToUpper())
            {
                if (consonantes.Contains(c))
                {
                    return c.ToString();
                }
            }
            return "X"; // Si no se encuentra una consonante, se devuelve 'X'
        }

        private string obtenerPrimerVocal(string texto)
        {
            string vocales = "AEIOU";
            foreach (char c in texto.ToUpper())
            {
                if (vocales.Contains(c))
                {
                    return c.ToString();
                }
            }
            return "X"; // Si no se encuentra una vocal, se devuelve 'X'
        }

        private string obtenerClaveEntidad(string entidad)
        {
            if (entidades.ContainsKey(entidad.ToUpper()))
            {
                return entidades[entidad.ToUpper()];
            }
            else
            {
                return null; // Si no se encuentra la entidad, se devuelve null
            }
        }

        private string obtenerSexo(string sexo)
        {
            if (sexo.ToUpper() == "MASCULINO" || sexo.ToUpper() == "H")
            {
                return "H";
            }
            else if (sexo.ToUpper() == "FEMENINO" || sexo.ToUpper() == "M")
            {
                return "M";
            }
            else
            {
                return null; // Si el sexo no es válido, se devuelve null
            }
        }

        private Boolean esNumero(string texto)
        {
            string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            foreach(char c in texto.ToUpper())
            {
                if(letras.Contains(c))
                {
                    return false;
                }
            }

            return true;
        }


        private string obtenerClave()
        {
            string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numeros = "0123456789";
            Random random = new Random();
            string clave = "";

            try
            {
                if (Int16.Parse(txtAnio.Text) < 2000)
                {
                    //Genero una letra y un numero
                    clave += numeros[random.Next(0, numeros.Length)].ToString();
                }
                else
                {
                    //Genero dos numeros
                    clave += letras[random.Next(0, letras.Length)].ToString();
                }
                clave += numeros[random.Next(0, numeros.Length)].ToString();
                return clave;
            }
            catch (Exception ex)
            {
                MessageBox.Show("El valor del anio es muy alto ");
                return "00";
            }
        }
    }
}
