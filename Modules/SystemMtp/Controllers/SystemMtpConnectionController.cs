using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    /// <summary>
    /// Clase para administrar la conexión con la base de datos
    /// </summary>
    public class SystemMtpConnectionController : SystemMtpConfigController
    {

        protected static SqlConnection cnn;
        protected static string cnnstr = $"Data Source={SystemMtpConfigController.Server};initial catalog={SystemMtpConfigController.Bd};persist security info=True;user id={SystemMtpConfigController.User};password={SystemMtpConfigController.Password};";
        /// <summary>
        /// Conectar base de datos
        /// </summary>
        protected void Conectar()
        {
            try
            {

                //Console.WriteLine($"SystemMtpConfigController.Server : {SystemMtpConfigController.Server} ; base de datos : {SystemMtpConfigController.Bd} ; usuario : {SystemMtpConfigController.User} ; ");
                
                cnn = new SqlConnection(cnnstr);
                cnn.Open();

            }
            catch (Exception e)
            {
                Console.WriteLine($"Catch en conexión SystemMTPConnectionController ");
            }
        }

        /// <summary>
        /// Desconectar base de datos
        /// </summary>
        protected  void Desconectar()
        {
            try
            {
                cnn.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine($"mensaje de excepción al desconectar: {e.Message}; {e.StackTrace}");
            }
        }
    }
}
