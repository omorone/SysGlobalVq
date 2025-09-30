using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    /// <summary>
    /// Clase para administrar la conexión con la base de datos
    /// </summary>
    public class SystemHcproConnectionController
    {

        protected static SqlConnection cnn;
        protected static string cnnstr = $"Data Source={SystemHcproConfigController.Server};initial catalog={SystemHcproConfigController.Bd};persist security info=True;user id={SystemHcproConfigController.User};password={SystemHcproConfigController.Password};";
        
        protected void Conectar()
        {
            try
            {
               
                cnn = new SqlConnection($"Data Source={SystemHcproConfigController.Server};initial catalog={SystemHcproConfigController.Bd};persist security info=True;user id={SystemHcproConfigController.User};password={SystemHcproConfigController.Password};");
                cnn.Open();

            }
            catch (Exception e)
            {
                Console.WriteLine($"catch en conexión SystemHcproConnectionController. {e.Message} {SystemHcproConfigController.Server}" );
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