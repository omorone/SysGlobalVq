using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApplicationPlanta.Models;
using WebApplicationPlanta.SystemConfig;
using static WebApplicationPlanta.Models.SystemHcproModel;

namespace WebApplicationPlanta.Repository
{
    public class SystemHcproRepository : IDisposable
    {

        #region "configuración base de datos"
        private static readonly string Server = SystemHcproConfig.Configuration["DbServer"];
        private static readonly string Bd = SystemHcproConfig.Configuration["DbName"];
        private static readonly string User = SystemHcproConfig.Configuration["DbUser"];
        private static readonly string Password = SystemHcproConfig.Configuration["DbPassword"];
        private readonly SqlConnection _connection;

        public SystemHcproRepository()
        {
            _connection = new SqlConnection($"Data Source={Server};initial catalog={Bd};persist security info=True;user id={User};password={Password};");
            _connection.Open(); // abrimos la conexión una vez
        }


        #endregion

        #region "configuración biostar"
        private static readonly string SystemHcproConfigUserBSApiName = SystemHcproConfig.Configuration["BsUserName"];
        private static readonly string SystemHcproConfigUserBSApiNamePassword = SystemHcproConfig.Configuration["BsUserPassword"];
        private static readonly string SystemHcproConfigUserBSApiNameUserId = SystemHcproConfig.Configuration["BsUserId"];
        private static readonly string SystemHcproConfigUserBSApiNameEndPoint = SystemHcproConfig.Configuration["BsEndPoint"];
        static private readonly SystemHcproConfigUserBSApi HcproUserBSApi = new()
        {
            name = SystemHcproConfigUserBSApiName,
            password = SystemHcproConfigUserBSApiNamePassword,
            user_id = SystemHcproConfigUserBSApiNameUserId,
            endpoint = SystemHcproConfigUserBSApiNameEndPoint
        };

        public static SystemHcproConfigUserBSApi HcproUserBSApiProperty
        {
            get { return HcproUserBSApi; }
        }
        #endregion

        #region "configuración geovictoria"
        private static readonly string SystemHcproConfigUserGVApiNameEndPoint = SystemHcproConfig.Configuration["GvEndPoint"];
        private static readonly string SystemHcproConfigUserGVApiToken = SystemHcproConfig.Configuration["GvApiToken"];
        private static readonly string SystemHcproConfigUserGVApiNameEndPointCasino = SystemHcproConfig.Configuration["GvEndPointCasino"];
        private static readonly string SystemHcproConfigUserGVApiTokenCasino = SystemHcproConfig.Configuration["GvApiTokenCasino"];

        private readonly SystemHcproConfigUserGVApi _hcproUserGVApi = new()
        {
            token = SystemHcproConfigUserGVApiToken,
            endpoint = SystemHcproConfigUserGVApiNameEndPoint
        };

        public SystemHcproConfigUserGVApi HcproUserGVApi
        {
            get { return _hcproUserGVApi; }
        }

        static readonly private SystemHcproConfigUserGVApiCasino _hcproUserGVApiCasino = new()
        {
            token = SystemHcproConfigUserGVApiTokenCasino,
            endpoint = SystemHcproConfigUserGVApiNameEndPointCasino
        };

        public static SystemHcproConfigUserGVApiCasino HcproUserGVApiCasino
        {
            get { return _hcproUserGVApiCasino; }
        }
        #endregion




        public List<ProcessPlantOperatorDto> SystemHcproOperatorsList()
        {
            List<ProcessPlantOperatorDto> Operators = [];

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperators", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ProcessPlantOperatorDto Operator = new();
                Operator.Identifier = dr[0].ToString();
                Operator.Name = dr[1].ToString();
                Operator.LastName = dr[2].ToString();
                Operator.PositionDescription = dr[3].ToString();
                Operator.Supervisor = dr[4].ToString();
                Operators.Add(Operator);
            }
            dr.Close(); // cerramos el lector

            return Operators;

        }

        public void VQBulkSystemHcProOperatorImportUpload(DataTable dataTable)
        {
            // Deshabilitar todos los registros existentes
            using (var command = new SqlCommand("UPDATE VQtbSystemHcproProcessPlantOperatorsd SET Enabled = 0", _connection))
            {
                command.ExecuteNonQuery();
            }

            // Cargar los nuevos datos usando SqlBulkCopy
            using var bulkCopy = new SqlBulkCopy(_connection)
            {
                DestinationTableName = "VQtbSystemHcproProcessPlantOperatorsd"
            };

            bulkCopy.ColumnMappings.Add("Identifier", "Identifier");
            bulkCopy.ColumnMappings.Add("Name", "Name");
            bulkCopy.ColumnMappings.Add("LastName", "LastName");
            bulkCopy.ColumnMappings.Add("PositionId", "PositionId");
            bulkCopy.ColumnMappings.Add("PositionDescription", "PositionDescription");
            bulkCopy.ColumnMappings.Add("Enabled", "Enabled");
            bulkCopy.ColumnMappings.Add("Supervisor", "Supervisor");

            bulkCopy.WriteToServer(dataTable);

        }

        public void VQBulkSystemHcProOperatorShiftImportUpload(DataTable dataTable)
        {
            using var bulkCopy = new SqlBulkCopy(_connection)
            {
                DestinationTableName = "VQtbSystemHcproProcessPlantOperatorsShifts"
            };

            bulkCopy.ColumnMappings.Add("ShiftId", "ShiftId");
            bulkCopy.ColumnMappings.Add("ShiftDisplay", "ShiftDisplay");
            bulkCopy.ColumnMappings.Add("Begins", "Begins");
            bulkCopy.ColumnMappings.Add("Ends", "Ends");
            bulkCopy.ColumnMappings.Add("OperatorIdentifier", "OperatorIdentifier");
            bulkCopy.ColumnMappings.Add("OperatorGroupDescription", "OperatorGroupDescription");

            bulkCopy.WriteToServer(dataTable);

        }



        public void VQBulkSystemHcProOperatorShiftPunchGVImportUpload(DataTable dataTable)
        {
            using var bulkCopy = new SqlBulkCopy(_connection)
            {
                DestinationTableName = "VQtbSystemHcproProcessPlantOperatorsPunchGeoVictoria"
            };

            bulkCopy.ColumnMappings.Add("PunchType", "PunchType");
            bulkCopy.ColumnMappings.Add("PunchOrigin", "PunchOrigin");
            bulkCopy.ColumnMappings.Add("PunchDate", "PunchDate");
            bulkCopy.ColumnMappings.Add("PunchUploadDate", "PunchUploadDate");
            bulkCopy.ColumnMappings.Add("PunchShiftPunchType", "PunchShiftPunchType");
            bulkCopy.ColumnMappings.Add("PunchBoxSn", "PunchBoxSn");
            bulkCopy.ColumnMappings.Add("PunchChecsum", "PunchChecsum");
            bulkCopy.ColumnMappings.Add("OperatorIdentifier", "OperatorIdentifier");
            bulkCopy.ColumnMappings.Add("OperatorGroupDescription", "OperatorGroupDescription");
            bulkCopy.WriteToServer(dataTable);

        }


        public void VQBulkSystemHcProPunchCasinoImportUpload(DataTable dataTable)
        {
            using var bulkCopy = new SqlBulkCopy(_connection)
            {
                DestinationTableName = "VQtbSystemHcproProcessPlantOperatorsPunchGeoVictoriaCasino"
            };

            bulkCopy.ColumnMappings.Add("UserIdentifier", "UserIdentifier");
            bulkCopy.ColumnMappings.Add("UploadDate", "UploadDate");
            bulkCopy.ColumnMappings.Add("FoodType", "FoodType");
            bulkCopy.ColumnMappings.Add("BoxSn", "BoxSn");
            bulkCopy.WriteToServer(dataTable);

        }

        public void VQBulkSystemHcProOperatorShiftTimeOffImportUpload(DataTable dataTable)
        {
            using var bulkCopy = new SqlBulkCopy(_connection)
            {
                DestinationTableName = "VQtbSystemHcproProcessPlantOperatorsShiftsTimeOff"
            };

            bulkCopy.ColumnMappings.Add("ShiftId", "ShiftId");
            bulkCopy.ColumnMappings.Add("ShiftDisplay", "ShiftDisplay");
            bulkCopy.ColumnMappings.Add("Begins", "Begins");
            bulkCopy.ColumnMappings.Add("Ends", "Ends");
            bulkCopy.ColumnMappings.Add("OperatorIdentifier", "OperatorIdentifier");
            bulkCopy.ColumnMappings.Add("OperatorGroupDescription", "OperatorGroupDescription");
            bulkCopy.ColumnMappings.Add("TimeOffDescription", "TimeOffDescription");
            bulkCopy.WriteToServer(dataTable);


        }

        public void VQBulkSystemHcProOperatorPunchBioStarImportUpload(DataTable dataTable)
        {
            using var bulkCopy = new SqlBulkCopy(_connection)
            {
                DestinationTableName = "VQtbSystemHcproProcessPlantOperatorsPunchBioStard"
            };

            bulkCopy.ColumnMappings.Add("DeviceId", "DeviceId");
            bulkCopy.ColumnMappings.Add("DeviceName", "DeviceName");
            bulkCopy.ColumnMappings.Add("DateTime", "DateTime");
            bulkCopy.ColumnMappings.Add("ServerDateTime", "ServerDateTime");
            bulkCopy.ColumnMappings.Add("OperatorIdentifier", "OperatorIdentifier");
            bulkCopy.WriteToServer(dataTable);

        }


        public List<ProcessPlantOperatorShiftsDto> SystemHcproShiftsTodayList()
        {

            List<ProcessPlantOperatorShiftsDto> Shifts = [];

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsShiftsToday", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ProcessPlantOperatorShiftsDto Shift = new();
                Shift.OperatorIdentifier = dr[0].ToString();
                Shift.Name = dr[1].ToString();
                Shift.LastName = dr[2].ToString();
                Shift.PositionDescription = dr[3].ToString();
                Shift.OperatorGroupDescription = dr[4].ToString();
                Shift.Supervisor = dr[5].ToString();
                Shift.ShiftId = dr[6].ToString();
                Shift.ShiftDisplay = dr[7].ToString();
                Shift.Begins = (DateTime)dr[8];
                Shift.Ends = (DateTime)dr[9];
                Shifts.Add(Shift);
            }
            dr.Close(); // cerramos el lector
            return Shifts;
        }

        public void SystemHcproOperatorAssignmentInsert(ProcessPlantOperatorAssignmentDto AocsUpdateDto)
        {
            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsAssignmentInsert", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OperatorIdentifier", AocsUpdateDto.OperatorIdentifier);
            cmd.Parameters.AddWithValue("@OperatorSupervisor", AocsUpdateDto.OperatorSupervisor);
            cmd.Parameters.AddWithValue("@OperatorGroupDescription", AocsUpdateDto.OperatorGroupDescription);
            cmd.Parameters.AddWithValue("@Allocator", AocsUpdateDto.Allocator);
            cmd.ExecuteNonQuery();

        }

        public ProcessPlantOperatorPositionIndicatorsDto SystemHcproProcessPlantOperatorsPositionIndicatorsToday()
        {

            ProcessPlantOperatorPositionIndicatorsDto PositionIndicators = new();

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsPositionIndicatorsToday", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                PositionIndicators = new()
                {
                    OpPresent = (int)dr[0],
                    OpAbsent = (int)dr[1],
                    OpAsigned = (int)dr[2],
                    OpAbroad = (int)dr[3],
                    OpOutsideProcessArea = (int)dr[4],
                    OpNoDayStarted = (int)dr[5]
                };
            }

            dr.Close(); // cerramos el lector
            return PositionIndicators;

        }

        public List<ProcessPlantOperatorGroupByGroupDto> SystemHcproProcessPlantOperatorsPresentTodayGroupByGroupList()
        {
            List<ProcessPlantOperatorGroupByGroupDto> OperatorsGroupByGroup = [];

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsPresentTodayGroupByGroupList", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ProcessPlantOperatorGroupByGroupDto dynData = new()
                {
                    OperatorGroupDescription = dr[0].ToString(),
                    Total = (int)dr[1]
                };
                OperatorsGroupByGroup.Add(dynData);
            }
            dr.Close();
            return OperatorsGroupByGroup;

        }

        public ProcessPlantOperatorMaxPunchBSDto SystemHcproProcessPlantOperatorsPunchsMaxDate()
        {

            ProcessPlantOperatorMaxPunchBSDto MaxPunchBS = new();

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsPunchsMaxDate", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                MaxPunchBS = new ProcessPlantOperatorMaxPunchBSDto
                {
                    MaxDatePunch = dr.GetDateTime(0)
                };
            }
            dr.Close();
            return MaxPunchBS;
        }

        public List<ProcessPlantOperatorsOutsideProcessAreaTodayDto> SystemHcproProcessPlantOperatorsOutsideProcessAreaToday()
        {

            List<ProcessPlantOperatorsOutsideProcessAreaTodayDto> OperatorsOutsideProcessAreaToday = [];

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsOutsideProcessAreaToday", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {

                ProcessPlantOperatorsOutsideProcessAreaTodayDto OperatorOutsideProcessAreaToday = new()
                {
                    OperatorIdentifier = dr[0].ToString(),
                    OperatorName = dr[1].ToString(),
                    OperatorLastName = dr[2].ToString(),
                    OperatorGroupDescription = dr[3].ToString(),
                    OperatorPositionDescription = dr[4].ToString(),
                    OperatorSupervisor = dr[5].ToString(),
                    OperatorShiftBegin = (DateTime)dr[6],
                    OperatorShiftEnd = (DateTime)dr[7],
                    OperatorShiftDescription = dr[8].ToString(),
                    OperatorLastOutDate = (DateTime)dr[9],
                    OperatorLastOutDeviceName = dr[10].ToString(),
                    OperatorTimeOutside = dr[11].ToString(),
                };

                OperatorsOutsideProcessAreaToday.Add(OperatorOutsideProcessAreaToday);

            }

            dr.Close();

            return OperatorsOutsideProcessAreaToday;

        }

        public List<ProcessPlantOperatorShiftsAbsentTodayDto> SystemHcproProcessPlantOperatorsAbsentToday()
        {

            List<ProcessPlantOperatorShiftsAbsentTodayDto> ProcessPlantOperatorShiftsAbsentToday = new();

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsAbsentTodayList", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataReader dr = cmd.ExecuteReader();


            while (dr.Read())
            {
                ProcessPlantOperatorShiftsAbsentTodayDto OperatorShiftsAbsent = new()
                {
                    OperatorIdentifier = dr[0].ToString(),
                    OperatorName = dr[1].ToString(),
                    OperatorLastName = dr[2].ToString(),
                    OperatorGroupDescription = dr[3].ToString(),
                    OperatorPositionDescription = dr[4].ToString(),
                    OperatorSupervisor = dr[5].ToString(),
                    ShiftId = dr[6].ToString(),
                    ShiftDisplay = dr[7].ToString(),
                    Begins = (DateTime)dr[8],
                    Ends = (DateTime)dr[9],
                    TimeOffDescription = dr[10].ToString(),
                };
                ProcessPlantOperatorShiftsAbsentToday.Add(OperatorShiftsAbsent);
            }
            dr.Close();

            return ProcessPlantOperatorShiftsAbsentToday;

        }

        //
        // formato de fecha : año-mes-día
        //
        public List<ProccessPlantOperatorsAdvancesSearchDto> SystemHcproProcessPlantOperatorsAdvancesSearch(string Inicio, string Fin)
        {

            List<ProccessPlantOperatorsAdvancesSearchDto> OperatorsAdvancesSearch = new();

            SqlCommand cmd = new("VQspSystemHcproProcessPlantOperatorsAdvancesSearch", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Inicio", Inicio);
            cmd.Parameters.AddWithValue("@Fin", Fin);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ProccessPlantOperatorsAdvancesSearchDto ProccessPlantOperator = new()
                {
                    OperatorIdentifier = dr[0].ToString(),
                    Name = dr[1].ToString(),
                    LastName = dr[2].ToString(),
                    OperatorGroupDescription = dr[3].ToString(),
                    TiempoDentro = dr[4].ToString(),
                    TiempoProgramado = dr[5].ToString(),
                    TiempoFuera = dr[6].ToString(),
                    CantidadSalidas = dr[7].ToString()
                };
                OperatorsAdvancesSearch.Add(ProccessPlantOperator);
            }

            dr.Close();

            return OperatorsAdvancesSearch;

        }



        public void Dispose()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();

            }
            _connection.Dispose();
        }


    }
}