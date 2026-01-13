using System.Data.SqlClient;

namespace WinFormsApp2
{
     class Conexion
    {
        public static SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection(
                "Data Source=DESKTOP-JOSE;Initial Catalog=Inventario;Integrated Security=true");
            cn.Open();
            return cn;
        }
    }
}
