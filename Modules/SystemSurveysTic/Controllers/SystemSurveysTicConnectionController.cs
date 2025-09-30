using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    /// <summary>
    /// Clase para administrar la conexión con la base de datos
    /// </summary>
    public class SystemSurveysTicConnectionController : SystemSurveysTicConfigController
    {

        protected static SqlConnection cnn;

        protected static string cnnstr = $"Data Source={SystemSurveysTicConfigController.Server};initial catalog={SystemSurveysTicConfigController.Bd};persist security info=True;user id={SystemSurveysTicConfigController.User};password={SystemSurveysTicConfigController.Password};";
        
        protected void Conectar()
        {
            try
            {
               
                cnn = new SqlConnection($"Data Source={SystemSurveysTicConfigController.Server};initial catalog={SystemSurveysTicConfigController.Bd};persist security info=True;user id={SystemSurveysTicConfigController.User};password={SystemSurveysTicConfigController.Password};");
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
