using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WebApplicationPlanta.Controllers;


namespace WebApplicationPlanta.Models
{
    public class SystemOeeSecondaryPlantModel : SystemOeeConnectionController
    {

        // secciones
        public static readonly Dictionary<int, string> Sections = new()
        {
            {1000854, "Línea 1 (BAADER 200)" },
            {1000844, "Línea 2 (BAADER 200)" },
            {1004789, "Línea 34 (BAADER 581)" },
        };
        // turnos
        public static readonly Dictionary<string, string> Shifts = new()
        {
            {"1", "Día" },
            {"2", "Tarde" }
        };

        // paros programados
        public static readonly Dictionary<string, string> ScheduledStoppages = new()
        {
            { "1", "Colación" },
            { "2", "Ejercicio Compensatorio" },
            { "3", "Cambio de Lote" },
            { "4", "Charla de Seguridad" },
            { "5", "Puesta en Marcha (x2)" },
            { "6", "Término de Marcha (x2)" },
            { "7", "Muestras (rendimiento)" },
            { "8", "Cambio de trim" }
        };
        // mano de obra asociada
        public static readonly Dictionary<string, string> AssociatedWorkforce = new()
        {
            { "1", "Supervisor" },
            { "2", "Planillera" },
            { "3", "Traspaletero" },
            { "4", "C.Cabezas" },
            { "5", "Baaderista" },
            { "6", "Operador" },
            { "7", "Recorteros" },
            { "8", "Despinadora" },
            {"9","Clasificadoras" },
            {"10","Recuperadoras" },
            {"11","Pesador de degradación" },
            {"12","Revisión de espínas" },
            {"13","APOYOS" }
        };
        // paros no programados en máquinas
        public static readonly Dictionary<string, string> UnscheduledStoppagesOfMachines = new()
        {
            {"20","Volteador"},
            {"21","Baader"},
            {"22","Despinadora"},
            {"23","Despieladora"},
            {"24","Embolsadora"},
            {"25","Túnel Continuo Fres"},
            {"26","Túnel Continuo 1"},
            {"27","Túnel Continuo 2"},
            {"28","Cintas"},
            {"29","Whizard"},
            {"30","Porcionadora"},
            {"31","Selladora"},
            {"32","Balanza dinamica"}
        };
        // paros no programados
        public static readonly Dictionary<string, string> UnscheduledStoppages = new()
        {
           // {"1","Arranque / Preparación"},
            //{"2","Aseo Programado"},
            {"3","Aseo No Programado"},
            //{"4","Ajuste Cambio de Producto"},
            //{"5","Ajuste Cambio de Calibre"},
            {"6","Ajuste Mecánico"},
            {"7","Falla de Proceso"},
            {"8","Falla Técnica"},
            {"9","Falta MMPP"},
            {"10","Liberación de línea"},
            {"11","Falta de Personal"},
            {"12","Pérdida de Velocidad"}
        };

        //
        // planta secundaria
        //
        // registro de estándar
        public int VQspSystemOeeSecondaryPlantStandarAdd(string Resource)
        {
            Conectar();
            int registro = 0;
            try
            {
                SqlCommand comando = new("VQspSystemOeeSecondaryPlantStandarAdd", cnn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                comando.Parameters.AddWithValue("@Resource", Resource);
                comando.ExecuteNonQuery();
                registro = 1;
            }
            catch (Exception e)
            {

                Console.WriteLine($"Excepcion controlada SystemOeeSecondaryPlantModel::VQspSystemOeeSecondaryPlantStandarAdd: {e.Message} {e.StackTrace} ");

            }
            finally
            {
                Desconectar();
            }
            return registro;

        }
        // obtener estándar por línea y turno
        public string VQspSystemOeeSecondaryPlantStandarGetForLineAndShift(int Linea, int Turno)
        {
            Conectar();
            string recurso = null;
            try
            {
                SqlCommand comando = new("VQspSystemOeeSecondaryPlantStandarGetForLineAndTurn", cnn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                comando.Parameters.AddWithValue("@Line", Linea);
                comando.Parameters.AddWithValue("@Turno", Turno);
                SqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    recurso = dr[0].ToString();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
            finally
            {
                Desconectar();
            }

            return recurso;
        }

        // registro de oee en planta secundaria
        public int VQspSystemOeeSecondaryPlantOeeAdd(string Resource)
        {
            Conectar();
            int registro = 0;
            try
            {
                SqlCommand comando = new("VQspSystemOeeSecondaryPlantOeeAdd", cnn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                comando.Parameters.AddWithValue("@Resource", Resource);
                comando.ExecuteNonQuery();
                registro = 1;
            }
            catch (Exception e)
            {

                Console.WriteLine($"Excepcion controlada SystemOeeSecondaryPlantModel::VQspSystemOeeSecondaryPlantOeeAdd: {e.Message} {e.StackTrace} ");

            }
            finally
            {
                Desconectar();
            }
            return registro;

        }
        
        // 
        // Obtener lista de oee en planta secundaria
        public class VQSystemOeeSecondaryPlantOee
        {

            public int Id { get; set; }
            public string uuid { get; set; }
            public int Semana { get; set; }
            public DateTime Fecha { get; set; }
            public string Supervisor { get; set; }
            public double HorasDelTurno { get; set; }
            public string Seccion { get; set; }
            public string Turno { get; set; }
            public double NumeroDePersonasDuranteElTurno { get; set; }
            public double NumeroDePersonasObjetivo { get; set; }
            public double ProductividadEfectivaUniPersonas { get; set; }
            public double ObjetivoProductividadUniPersonas { get; set; }
            public double CumplimientoProductividad { get; set; }
            public double TiempoDisponibleTurno { get; set; }
            public double TiempoDeParoProgramado { get; set; }
            public double TiempoDeParoNoProgramado { get; set; }
            public double TiempoLineaSinProduccion { get; set; }
            public double TiempoOperativo { get; set; }
            public double TiempoDeCiclo { get; set; }
            public double UnidadesEntrantes { get; set; }
            public double DegradacionPlanta { get; set; }
            public double Disponibilidad { get; set; }
            public double Eficiencia { get; set; }
            public double Calidad { get; set; }
            public double Oee { get; set; }
            public double Productividad { get; set; }
            public DateTime TimeStamp { get; set; }

        }

        private List<VQSystemOeeSecondaryPlantOee> _ospo = new List<VQSystemOeeSecondaryPlantOee>();
        public List<VQSystemOeeSecondaryPlantOee> VQspSystemOeeSecondaryPlantOeeList()
        {
            Conectar();
            this._ospo = new();
          
                SqlCommand comando = new("VQspSystemOeeSecondaryPlantOeeList", cnn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                //comando.Parameters.AddWithValue("@Line", Linea);
                //comando.Parameters.AddWithValue("@Turno", Turno);
                SqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    //recurso = dr[0].ToString();
                    VQSystemOeeSecondaryPlantOee dynData = new()
                    {
                        Id = (int)dr[0],
                        uuid = dr[1].ToString(),
                        Semana = (int)dr[2],
                        Fecha = (DateTime)dr[3],
                        Supervisor = dr[4].ToString(),
                        HorasDelTurno = (double)dr[5],
                        Seccion = dr[6].ToString(),
                        Turno = dr[7].ToString(),
                        NumeroDePersonasDuranteElTurno = (double)dr[8],
                        NumeroDePersonasObjetivo = (double)dr[9],
                        ProductividadEfectivaUniPersonas = (double)dr[10],
                        ObjetivoProductividadUniPersonas = (double)dr[11],
                        CumplimientoProductividad = (double)dr[12],
                        TiempoDisponibleTurno = (double)dr[13],
                        TiempoDeParoProgramado = (double)dr[14],
                        TiempoDeParoNoProgramado = (double)dr[15],
                        TiempoLineaSinProduccion = (double)dr[16],
                        TiempoOperativo = (double)dr[17],
                        TiempoDeCiclo = (double)dr[18],
                        UnidadesEntrantes = (double)dr[19],
                        DegradacionPlanta = (double)dr[20],
                        Disponibilidad = (double)dr[21],
                        Eficiencia = (double)dr[22],
                        Calidad = (double)dr[23],
                        Oee = (double)dr[24],
                        Productividad = (double)dr[25]


                    };
                    _ospo.Add(dynData);
                }
           

            return _ospo;
        }
        //
        // obtener lista de paros no programado en planta secundaria
        public class VQSystemOeeSecondaryPlantOeeUnscheduledStoppage{
            public int Id { get; set; }
            public string UuidOee { get; set; }
            public string HoraInicioParo { get; set; }
            public string HoraTerminoDelParo { get; set; }
            public string TiempoDeParoMin { get; set; }
            public string TiempoDeParoPorcentaje { get; set; }
            public string CodigoDeMaquina { get; set; }
            public string CodigoDeParo { get; set; }
            public string AfectaAcuelloDeBotella { get; set; }
            public string ComentarioParoNoProgramado { get; set; }
            public string MedidaCorrectivaPropuesta { get; set; }
            public string Quien { get; set; }
            public string Cuando { get; set; }
            public string ComentarioPlanDeAccion { get; set; }
            //public DateTime TimeStamp { get; set; }
            public DateTime Fecha {get;set;}
            public string Supervisor {get; set;}
            public string Seccion {get; set;}
            public string Turno {get;set;} 
            public int Semana {get;set;}

        }
        private List<VQSystemOeeSecondaryPlantOeeUnscheduledStoppage> _ospous = new List<VQSystemOeeSecondaryPlantOeeUnscheduledStoppage>();
        //
        public List<VQSystemOeeSecondaryPlantOeeUnscheduledStoppage> VQspSystemOeeSecondaryPlantOeeUnscheduledStoppageList()
        {
            Conectar();
            this._ospous = new();
            try
            {
                SqlCommand comando = new("VQspSystemOeeSecondaryPlantOeeUnscheduledStoppageList", cnn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                
                SqlDataReader dr = comando.ExecuteReader();

                while (dr.Read())
                {
                    VQSystemOeeSecondaryPlantOeeUnscheduledStoppage dynData = new()
                    {
                        Id = (int)dr[0],
                        UuidOee = dr[1].ToString(),
                        HoraInicioParo = dr[2].ToString(),
                        HoraTerminoDelParo = dr[3].ToString(),
                        TiempoDeParoMin = dr[4].ToString(),
                        TiempoDeParoPorcentaje = dr[5].ToString(),
                        CodigoDeMaquina = dr[6].ToString(),
                        CodigoDeParo = dr[7].ToString(),
                        AfectaAcuelloDeBotella = dr[8].ToString(),
                        ComentarioParoNoProgramado = dr[9].ToString(),
                        MedidaCorrectivaPropuesta = dr[10].ToString(),
                        Quien = dr[11].ToString(),
                        Cuando = dr[12].ToString(),
                        ComentarioPlanDeAccion = dr[13].ToString(),
                        Semana = (int)dr[14],
                        Fecha = (DateTime)dr[15],
                        Supervisor = dr[16].ToString(),
                        Seccion = dr[17].ToString(),
                        Turno = dr[18].ToString()
                    };
                    _ospous.Add(dynData);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
            finally
            {
                Desconectar();
            }

            return _ospous;
        }
       



    }
}
