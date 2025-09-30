using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApplicationPlanta.Controllers;

namespace WebApplicationPlanta.Models
{
    public class SystemAdminExceptionHandlingModel : SystemAdminExcepctionHandlingConnectionController
    {

        // REGISTROS DE EXCEPCIONES
        public int VQspSystemAdminExceptionHandlingAdd(string Resource)
        {
            Conectar();
            int registro = 0;
            try
            {
                SqlCommand comando = new("VQspSystemAdminExceptionHandlingAdd", cnn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                comando.Parameters.AddWithValue("@Resource", Resource);
                comando.ExecuteNonQuery();
                registro = 1;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Excepcion controlada VQspSystemAdminExceptionHandlingAdd: {e.Message} {e.StackTrace} ");
            }
            finally
            {
                Desconectar();
            }
            return registro;
        }

    }

}
