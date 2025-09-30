using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    
    public class SystemAdminUsersConnectionController : SystemAdminUsersConnectionConfigController
    {

        protected static SqlConnection cnn;
        protected void Conectar()
        {
            try
            {
               
                cnn = new SqlConnection($"Data Source={SystemAdminUsersConnectionConfigController.Server};initial catalog={SystemAdminUsersConnectionConfigController.Bd};persist security info=True;user id={SystemAdminUsersConnectionConfigController.User};password={SystemAdminUsersConnectionConfigController.Password};");
                cnn.Open();

            }
            catch (Exception e)
            {
                Console.WriteLine($"Excepción controlada en SystemAdminUsersConnectionController ");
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
