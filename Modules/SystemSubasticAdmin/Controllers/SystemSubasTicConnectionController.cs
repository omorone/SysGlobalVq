using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    /// <summary>
    /// Clase para administrar la conexión con la base de datos
    /// </summary>
    public class SystemSubasTicConnectionController : SystemSubasTicConfigController
    {

        protected static SqlConnection cnn;

        protected static string cnnstr = $"Data Source={SystemSubasTicConfigController.Server};initial catalog={SystemSubasTicConfigController.Bd};persist security info=True;user id={SystemSubasTicConfigController.User};password={SystemSubasTicConfigController.Password};";
        
        protected void Conectar()
        {
            try
            {
               
                cnn = new SqlConnection($"Data Source={SystemSubasTicConfigController.Server};initial catalog={SystemSubasTicConfigController.Bd};persist security info=True;user id={SystemSubasTicConfigController.User};password={SystemSubasTicConfigController.Password};");
                cnn.Open();

            }
            catch (Exception e)
            {
                Console.WriteLine("catch en conexión SystemHcproConnectionController. " );
            }
        }

        protected  void Desconectar()
        {
            try
            {
                cnn.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }
    }
}
