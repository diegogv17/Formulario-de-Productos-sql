using Formulario_de_Productos.DataAccess;
using MySql.Datal;

namespace Formulario_de_Productos
{
    public partial class principalForms : Form
    {
        Conexion conexion = new Conexion();


        public principalForms()
        {
            InitializeComponent();
        }

        private void principalForms_Load(object sender, EventArgs e)
        {

        }
    }
}
