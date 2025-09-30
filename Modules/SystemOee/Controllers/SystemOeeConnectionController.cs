using System;
using System.Data.SqlClient;


namespace WebApplicationPlanta.Controllers
{
    
    public class SystemOeeConnectionController : SystemOeeConfigController
    {

        protected  SqlConnection cnn;
     
        protected void Conectar()
        {
            try
            {
               
                cnn = new SqlConnection($"Data Source={Server};initial catalog={Bd};persist security info=True;user id={User};password={Password};");
                cnn.Open();

            }
            catch (Exception e)
            {
                Console.WriteLine($"Excepción controlada en SystemOeeConnectionControler");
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
                Console.WriteLine($"Excepción controlada en SystemOeeConnectionControler::Desconectar {e.Message}");
            }
        }
    }
}
