using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    
    public class SystemAdminExcepctionHandlingConnectionController : SystemAdminExcepctionHandlingConfigController
    {

        protected static SqlConnection cnn;
        protected void Conectar()
        {
        
            try
            {
               
                cnn = new SqlConnection($"Data Source={SystemAdminExcepctionHandlingConfigController.Server};initial catalog={SystemAdminExcepctionHandlingConfigController.Bd};persist security info=True;user id={SystemAdminExcepctionHandlingConfigController.User};password={SystemAdminExcepctionHandlingConfigController.Password};");
                cnn.Open();

            }
            catch (Exception e)
            {
                Console.WriteLine($"Excepción controlada en SystemAdminCoreConfigController {e.Message}");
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
                Console.WriteLine($"{e.Message}");
                Console.WriteLine($"{e.StackTrace}");
            }
        }
    }
}
