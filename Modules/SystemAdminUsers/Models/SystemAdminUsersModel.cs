using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WebApplicationPlanta.Controllers;
using WebApplicationPlanta.SystemConfig;

namespace WebApplicationPlanta.Models
{
    public class SystemForUsers
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public List<ModulesForSystem> Modules { get; set; }
    }
    public class ModulesForSystem
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string System { get; set; }
    }

    public class SystemAdminUsersModel : SystemAdminUsersConnectionController
    {



        public string VQspSystemAdminUsersPermissionByRun(string run)
        {

            Conectar();
            string recurso = "";


            SqlCommand comando = new SqlCommand("VQspSystemAdminUsersPermissionByRun", cnn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            comando.Parameters.AddWithValue("@Run", run);
            SqlDataReader dr = comando.ExecuteReader();

            while (dr.Read())
            {
                recurso = dr[0].ToString();
            }

            Desconectar();


            return recurso;
        }

        public int VQspSystemAdminUsersPermissionAdd(string Resource)
        {
            Conectar();
            int registro = 0;

            SqlCommand comando = new("VQspSystemAdminUsersPermissionAdd", cnn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            comando.Parameters.AddWithValue("@Resource", Resource);
            comando.ExecuteNonQuery();
            registro = 1;

            Desconectar();

            return registro;

        }

        public int VQspSystemAdminUsersAuthLogAdd(string Resource)
        {
            Conectar();
            int registro = 0;

            SqlCommand comando = new("VQspSystemAdminUsersAuthLogAdd", cnn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            comando.Parameters.AddWithValue("@Resource", Resource);
            comando.ExecuteNonQuery();
            registro = 1;

            Desconectar();

            return registro;

        }

        public class VQSystemAdminUserAuthLog
        {
            public string UserName { get; set; }
            public string Title { get; set; }
            public string Ceco { get; set; }
            public string Activity { get; set; }
            public string IpConection { get; set; }
            public DateTime TimeStamp { get; set; }

        }

        List<VQSystemAdminUserAuthLog> vQSystemAdminUserAuthLogs = new List<VQSystemAdminUserAuthLog>();


        public List<VQSystemAdminUserAuthLog> VQspSystemAdminUsersAuthLogList(string username)
        {
            Conectar();
            this.vQSystemAdminUserAuthLogs = new();


            SqlCommand comando = new("VQspSystemAdminUsersAuthLogList", cnn)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            Console.WriteLine($"sdasd {username}");
            comando.Parameters.AddWithValue("@username", username);
            SqlDataReader dr = comando.ExecuteReader();

            while (dr.Read())
            {
                VQSystemAdminUserAuthLog dynData = new()
                {
                    UserName = dr[0].ToString(),
                    Title = dr[1].ToString(),
                    Ceco = dr[2].ToString(),
                    Activity = dr[3].ToString(),
                    IpConection = dr[4].ToString(),
                    TimeStamp = (DateTime)dr[5]
                };
                vQSystemAdminUserAuthLogs.Add(dynData);

            }
            dr.Close();

            Desconectar();

            return vQSystemAdminUserAuthLogs;

        }

        // Sistemas Programados
        public static readonly List<SystemForUsers> SystemsAvailables = new()
        {

          new SystemForUsers()
          {
            Key="f52c5822-af5b-469a-b651-9f5a50648117",
            Value="SystemAdminUsers",
            Description="Administración de Usuarios",
            Modules=new List<ModulesForSystem>(){
                new ModulesForSystem(){Key="4412a23b-9e13-4442-9ad1-97375c6931b1",Value="SystemAdminUsersPermissions",Description="Asignar permisos en sistemas integrados", System="f52c5822-af5b-469a-b651-9f5a50648117"},
                new ModulesForSystem(){Key="e9d7fff9-ecc2-479c-a1cb-1ba601cb75bb",Value="SystemAdminUsersAD",Description="Usuarios AD", System="f52c5822-af5b-469a-b651-9f5a50648117"},
            }
          },
          new SystemForUsers()
          {
              Key="18203b66-660c-4d9e-b350-e8bc9be3dd60",
              Value="SystemOee",
              Description="OEE",
              Modules = new List<ModulesForSystem>() {

                  new ModulesForSystem() { Key="b1c8eaea-547a-450e-951b-30ba67608eed",Value="SecondaryPlantStandar", Description="Secundaria - Registrar Estándar"},
                  new ModulesForSystem() { Key="7dcf699a-1f29-4cfe-9c02-7f8b6c7804c5",Value="SecondaryPlantStandarList", Description="Secundaria - Estándar"},
                  new ModulesForSystem() { Key="2fe23b9e-e234-4737-9464-b7b31b205491",Value="SecondaryPlantOee", Description="Secundaria - Registrar OEE"},
                  new ModulesForSystem() { Key="d5cad248-bb24-4722-aee0-8d9e07577d43",Value="SecondaryPlantOeeList", Description="Secundaria - OEE"},
                  new ModulesForSystem() { Key="08c479a7-5dee-45c2-b209-a4c685a71dbb",Value="SecondaryPlantOeeUnscheduledStoppageList", Description="Secundaria - Paros no Programados"},

              }
          },
            new SystemForUsers(){
                Key="6f222132-a96e-4243-b918-26433d0dd5ae",
                Value="SystemMtp",
                Description="Sistema MTP",
                Modules = new List<ModulesForSystem>(){
                    new ModulesForSystem() { Key="c5a14246-4674-426e-ba45-f47465215c86",Value="SystemMtpAdminMonitor", Description="Administrador MTP"},
                    new ModulesForSystem() { Key="24a2931a-98cd-46d6-bf8e-29a0e589e5da",Value="SystemMtpUserMonitor", Description="Responsable de CECO"},
                    new ModulesForSystem() { Key="91d1a774-cb17-4ceb-85c3-f389507c3ac",Value="SystemMtpUserResponsibleAccounts", Description="Responsable de Cuentas"},
                   }
            },
            new SystemForUsers()
            {
                Key="46dd86b6-5522-4f6e-9ede-d92f999b5223",
                Value="SystemHcpro",
                Description="HCPRO",
                Modules=new List<ModulesForSystem>(){
                }
            },
            new SystemForUsers()
            {
                Key="72ac8faf-7817-41db-a2cd-a977982fae3a",
                Value="SystemSubasTicAdmin",
                Description="Administrador Subastas TIC",
                Modules=new List<ModulesForSystem>(){
                    
                }
            },

            SystemTrazaConfig.System,
            SystemComexConfig.System
        };
        
    }

}
