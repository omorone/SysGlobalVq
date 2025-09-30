using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Numerics;
using WebApplicationPlanta.Controllers;

namespace WebApplicationPlanta.Models
{


    public class SystemSurveysTicModel : SystemSurveysTicConnectionController
    {

        public class VQtbSystemSurveyTicTicket
        {
            public BigInteger Id { get; set; }
            public DateTime TicketCreated { get; set; }
            public string TicketDueDate { get; set; }
            public DateTime? TicketTimeClosed { get; set; }
            public BigInteger TicketId { get; set; }
            public string TicketTitle { get; set; }
            public string TicketOwnerFullName { get; set; }
            public string TicketOwnerEmail { get; set; }
            public string TicketUserSubmitterUsername { get; set; }
            public string TicketUserSubmitterFullName { get; set; }
            public string TicketUserSubmitterEmail { get; set; }
            public int TicketStatusId { get; set; }
            public string TicketStatusName { get; set; }
            public int TicketCategoryId { get; set; }
            public string TicketCategoryName { get; set; }
            public int TicketPriorityId { get; set; }
            public string TicketPriorityName { get; set; }
            public DateTime TimeStamp { get; set; }
            public string TicketCategory { get; set; }
        }

        public class VQtbSystemSurveyTicTicketSurvey
        {
            public int Id { get; set; }
            public int TicketId { get; set; }
            public DateTime TicketSurveyResponseDate { get; set; }
            public int? TicketSurveyResponseTimeId { get; set; }
            public string TicketSurveyResponseTimeName { get; set; }
            public int? TicketSurveyResponseSolutionId { get; set; }
            public string TicketSurveyResponseSolutionName { get; set; }
            public string TicketSurveyResponseComment { get; set; }
            public string TicketSurveyResponseCenterCost { get; set; }
            public DateTime TimeStamp { get; set; }
        }

        public class SurveysTicDimensionsModel
        {
            public string Key { get; set; }
            public string Value { get; set; }
            public string Description { get; set; }
        }

        private List<VQtbSystemSurveyTicTicket> TicketList = new();

        // CASO DE USO 1 : Listar Encuestas Pendientes
        public List<VQtbSystemSurveyTicTicket> SystemSurveysTicPendingForUser(string username)
        {
            
            Conectar();

            this.TicketList = new();

            SqlCommand comando = new SqlCommand("VQspSystemSurveysTicPendingForUser", cnn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            comando.Parameters.AddWithValue("@username", username);
            SqlDataReader dr = comando.ExecuteReader();
            
            while (dr.Read())
            {
                var Ticket = new VQtbSystemSurveyTicTicket
                {
                    TicketId = Convert.ToInt32(dr[0]),
                    TicketTitle = dr.GetString(1),
                    TicketOwnerFullName = dr.GetString(2),
                    TicketPriorityName = dr.GetString(3),
                    TicketCategoryName = dr.GetString(4)
                };
                
                TicketList.Add(Ticket);

            }

            Desconectar();

            return TicketList;
        }

        // CASO DE USO 2 : Descencriptar código
        public SystemAdminUserADModel SystemSurveysTicDecryptCode(string codigo)
        {
            Conectar();
            SystemAdminUserADModel user = null;
            Console.WriteLine(codigo);

            using SqlCommand comando = new SqlCommand("VQspSystemSurveysTicDecryptCode", cnn)
            {
            CommandType = CommandType.StoredProcedure
            };

            comando.Parameters.AddWithValue("@codigo", codigo);
            using SqlDataReader dr = comando.ExecuteReader();

            if (dr.Read())
            {
            user = new SystemAdminUserADModel
            {
                Email = dr["Email"].ToString(),
                FullName = dr["FullName"].ToString()
            };
            }

            Desconectar();

            return user;
        }

        public static readonly List<SurveysTicDimensionsModel> SurveysTicDimensionsAvailables = new List<SurveysTicDimensionsModel>()
        {
          new SurveysTicDimensionsModel()
          {
              Key="1",
              Value="1",
              Description="Pésima"
          },
          new SurveysTicDimensionsModel()
          {
              Key="2",
              Value="2",
              Description="Mala"
          },
          new SurveysTicDimensionsModel()
          {
              Key="3",
              Value="3",
              Description="Aceptable"
          },
          new SurveysTicDimensionsModel()
          {
              Key="4",
              Value="4",
              Description="Buena"
          },
          new SurveysTicDimensionsModel()
          {
              Key="5",
              Value="5",
              Description="Excelente"
          }
        };

        // guardar encuesta
        public static void VQBulkSystemSurveyTicUploadSurveysTic(DataTable dataTable)
        {
            using var connection = new SqlConnection(cnnstr);
            connection.Open();
            using (var bulkCopy = new SqlBulkCopy(connection))
            {
                bulkCopy.DestinationTableName = "VQtbSystemSurveyTicTicketSurvey";
                bulkCopy.ColumnMappings.Add("ticketId", "ticketId");
                bulkCopy.ColumnMappings.Add("ticketSurveyResponseSolutionId", "ticketSurveyResponseSolutionId");
                bulkCopy.ColumnMappings.Add("ticketSurveyResponseSolutionName", "ticketSurveyResponseSolutionName");
                bulkCopy.ColumnMappings.Add("ticketSurveyResponseTimeId", "ticketSurveyResponseTimeId");
                bulkCopy.ColumnMappings.Add("ticketSurveyResponseTimeName", "ticketSurveyResponseTimeName");
                bulkCopy.ColumnMappings.Add("ticketSurveyResponseComment", "ticketSurveyResponseComment");
                bulkCopy.ColumnMappings.Add("ticketSurveyResponseCenterCost", "ticketSurveyResponseCenterCost");
                bulkCopy.WriteToServer(dataTable);
            }

            connection.Close();
        }

    }
}
