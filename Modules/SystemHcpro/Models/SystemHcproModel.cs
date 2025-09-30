using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApplicationPlanta.Controllers;

namespace WebApplicationPlanta.Models
{


	public class SystemHcproModel : SystemHcproConnectionController
	{

		#region Modelo Api Biostar

		public class RecordBioStar
		{
			public Device device { get; set; }
			public string datetime { get; set; }
			public int id { get; set; }
			public int index { get; set; }
			public string server_datetime { get; set; }
			public UserGroup user_group { get; set; }
			public BioStarUser user { get; set; }
			public EventType event_type { get; set; }
			public string type { get; set; }
			public string level { get; set; }
		}

		public class Device
		{
			public int id { get; set; }
			public string name { get; set; }
		}

		public class UserGroup
		{
			public int id { get; set; }
			public string name { get; set; }
		}

		public class BioStarUser
		{
			public string user_id { get; set; }
			public string name { get; set; }
		}

		public class EventType
		{
			public int code { get; set; }
			public string name { get; set; }
			public bool alertable { get; set; }
			public bool enable_alert { get; set; }
			public string description { get; set; }
			public string message_key { get; set; }
		}

		public class RootBioStar
		{
			public List<RecordBioStar> records { get; set; }
			public bool is_next { get; set; }
			public string message { get; set; }
			public string status_code { get; set; }
		}

		#endregion




		public class SystemHcproConfigUserBSApi
		{
			public string name { get; set; }
			public string password { get; set; }
			public string user_id { get; set; }

			public string endpoint { get; set; }
		}

		public class SystemHcproConfigUserGVApi
		{
			public string token { get; set; }

			public string endpoint { get; set; }
		}

		public class SystemHcproConfigUserGVApiCasino
		{
			public string token { get; set; }

			public string endpoint { get; set; }
		}



		public class ProcessPlantOperator()
		{
			public string Id { get; set; }
			public string Identifier { get; set; }
			public string Name { get; set; }
			public string LastName { get; set; }
			public string Enabled { get; set; }
			public string PositionId { get; set; }
			public string PositionDescription { get; set; }
			public string WeeklyWorkingHoursCodeId { get; set; }
			public string WeeklyWorkingHoursCodeDescription { get; set; }
			public string Email { get; set; }
			public string CustomColumn1 { get; set; }
			public string SchedulerId { get; set; }
			public string SchedulerStart { get; set; }
			public string SchedulerPeriodStart { get; set; }
			public string ContractDate { get; set; }
			public string EndContractDate { get; set; }
			public string Supervisor { get; set; }

		}

		//
		// 20240529
		//
		public class ProccessPlantOperatorsAdvancesSearchDto
		{
			public string OperatorIdentifier { get; set; }
			public string Name { get; set; }
			public string LastName { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string TiempoDentro { get; set; }
			public string TiempoProgramado { get; set; }
			public string TiempoFuera { get; set; }
			public string CantidadSalidas { get; set; }
		}

		

	
		//
		// 20240603
		//
		public class VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public DateTime OperatorShiftBegin { get; set; }
			public DateTime OperatorShiftEnd { get; set; }
			public string OperatorShiftDescription { get; set; }
			public DateTime OperatorLastOutDate { get; set; }
			public string OperatorLastOutDeviceName { get; set; }
			public string OperatorTimeInside { get; set; }

		}

		List<VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday> _oipa = new List<VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday>();

		public List<VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday> VQspSystemHcproProcessPlantOperatorsInsideProcessAreaToday()
		{
			Conectar();
			this._oipa = new();

			try
			{
				SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsInsideProcessAreaToday", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday dynData = new()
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
						OperatorTimeInside = dr[11].ToString(),
					};

					_oipa.Add(dynData);

				}
				dr.Close();

			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}

			return _oipa;

		}

		//
		// 20240613
		//
		public List<VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday> VQspSystemHcproProcessPlantOperatorsInsideProcessAreaTodayByOperatorGroup(string OperatorGroupDescription)
		{
			Conectar();
			this._oipa = new();

			try
			{
				SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsInsideProcessAreaTodayByOperatorGroup", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				comando.Parameters.AddWithValue("@OperatorGroupDescription", OperatorGroupDescription);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{

					VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday dynData = new()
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
						OperatorTimeInside = dr[11].ToString(),
					};

					_oipa.Add(dynData);

				}
				dr.Close();

			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}

			return _oipa;

		}


		//
		// 20240613
		//
		public class ProcessPlantOperatorPunchTodayWithTime()
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string PunchDeviceId { get; set; }
			public string PunchDeviceName { get; set; }
			public DateTime PunchDate { get; set; }
			public string PunchSystem { get; set; }
			public string ShiftDisplay { get; set; }
			public DateTime PunchDateForward { get; set; }
			public string OperatorTime { get; set; }
		}

		private List<ProcessPlantOperatorPunchTodayWithTime> _ppoptwt = new List<ProcessPlantOperatorPunchTodayWithTime>();


		public List<ProcessPlantOperatorPunchTodayWithTime> VQspSystemHcproProcessPlantOperatorsPunchsWithTimeToday()
		{
			Conectar();
			this._ppoptwt = new();

			try
			{
				SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsPunchsWithTimeToday", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{

					ProcessPlantOperatorPunchTodayWithTime dynData = new()
					{
						OperatorIdentifier = dr[0].ToString(),
						OperatorName = dr[1].ToString(),
						OperatorLastName = dr[2].ToString(),
						OperatorGroupDescription = dr[3].ToString(),
						OperatorPositionDescription = dr[4].ToString(),
						OperatorSupervisor = dr[5].ToString(),
						ShiftDisplay = dr[6].ToString(),
						PunchSystem = dr[7].ToString(),
						PunchDeviceId = dr[8].ToString(),
						PunchDeviceName = dr[9].ToString(),
						PunchDate = (DateTime)dr[10],
						PunchDateForward = (DateTime)dr[11],
						OperatorTime = dr[12].ToString(),
					};
					_ppoptwt.Add(dynData);
				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}
			return _ppoptwt;
		}

		//
		// 20240617
		//
		public class ProcessPlantOperatorAbroadToday
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public string OperatorShiftId { get; set; }
			public string OperatorShiftDisplay { get; set; }
			public DateTime OperatorShiftBegins { get; set; }
			public DateTime OperatorShiftEnds { get; set; }
			public DateTime LastOut { get; set; }
			public string TimeAbroad { get; set; }
			public string LastDevice { get; set; }
		}

		private List<ProcessPlantOperatorAbroadToday> _ppoat = new();

		public List<ProcessPlantOperatorAbroadToday> VQspSystemHcproProcessPlantOperatorsAbroadToday()
		{
			Conectar();
			this._ppoat = new();


			using SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsAbroadToday", cnn)
			{
				CommandType = CommandType.StoredProcedure
			};

			using SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				ProcessPlantOperatorAbroadToday dynData = new()
				{
					OperatorIdentifier = dr.GetString(0),
					OperatorName = dr.GetString(1),
					OperatorLastName = dr.GetString(2),
					OperatorGroupDescription = dr.GetString(3),
					OperatorPositionDescription = dr.GetString(4),
					OperatorSupervisor = dr.GetString(5),
					OperatorShiftId = dr.GetString(6),
					OperatorShiftDisplay = dr.GetString(7),
					OperatorShiftBegins = dr.GetDateTime(8),
					OperatorShiftEnds = dr.GetDateTime(9),
					LastOut = dr.GetDateTime(10),
					TimeAbroad = dr.GetString(11),
					LastDevice = dr.GetString(12)
				};
				_ppoat.Add(dynData);
			}


			Desconectar();


			return _ppoat;
		}


		public List<ProcessPlantOperatorPunchTodayWithTime> VQspSystemHcproProcessPlantOperatorsPunchsTodayListWithTimeByIdentifier(string Identifier)
		{
			Conectar();
			this._ppoptwt = new();

			try
			{
				SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsPunchsTodayListWithTimeByIdentifier", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				comando.Parameters.AddWithValue("@OperatorIdentifier", Identifier);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					ProcessPlantOperatorPunchTodayWithTime dynData = new()
					{
						OperatorIdentifier = dr[0].ToString(),
						OperatorName = dr[1].ToString(),
						OperatorLastName = dr[2].ToString(),
						OperatorGroupDescription = dr[3].ToString(),
						OperatorPositionDescription = dr[4].ToString(),
						OperatorSupervisor = dr[5].ToString(),
						ShiftDisplay = dr[6].ToString(),
						PunchSystem = dr[7].ToString(),
						PunchDeviceId = dr[8].ToString(),
						PunchDeviceName = dr[9].ToString(),
						PunchDate = (DateTime)dr[10],
						PunchDateForward = (DateTime)dr[11],
						OperatorTime = dr[12].ToString(),
					};
					_ppoptwt.Add(dynData);
				}
				dr.Close();

			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}

			return _ppoptwt;

		}


		//
		// 20240618 
		//
		public class ProcessPlantOperatorNoStartedDayToday
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public string OperatorShiftId { get; set; }
			public string OperatorShiftDisplay { get; set; }
			public DateTime OperatorShiftBegins { get; set; }
			public DateTime OperatorShiftEnds { get; set; }
			public string LastDevice { get; set; }
			public DateTime LastPunch { get; set; }
			public string TimeLastPunch { get; set; }
		}

		private List<ProcessPlantOperatorNoStartedDayToday> _pponsdt = new();

		public List<ProcessPlantOperatorNoStartedDayToday> VQspSystemHcproProcessPlantOperatorsNoStartedDayToday()
		{
			Conectar();
			this._pponsdt = new();

			try
			{
				using SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsNoStartedDayToday", cnn)
				{
					CommandType = CommandType.StoredProcedure
				};

				using SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					ProcessPlantOperatorNoStartedDayToday dynData = new()
					{
						OperatorIdentifier = dr.GetString(0),
						OperatorName = dr.GetString(1),
						OperatorLastName = dr.GetString(2),
						OperatorGroupDescription = dr.GetString(3),
						OperatorPositionDescription = dr.GetString(4),
						OperatorSupervisor = dr.GetString(5),
						OperatorShiftId = dr.GetString(6),
						OperatorShiftDisplay = dr.GetString(7),
						OperatorShiftBegins = dr.GetDateTime(8),
						OperatorShiftEnds = dr.GetDateTime(9),
						LastDevice = dr.GetString(10),
						LastPunch = dr.GetDateTime(11),
						TimeLastPunch = dr.GetString(12),
					};
					_pponsdt.Add(dynData);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}

			return _pponsdt;
		}

		//
		// 19062024
		//
		public class ProccessPlantOperatorsGoalExitEvents
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorGroupDescription { get; set; }
			public DateTime DateOut { get; set; }
			public DateTime? DateIn { get; set; }
			public string TimeOut { get; set; }
			public string ShiftDisplay { get; set; }
			public string DateOutFormatted => DateOut.ToString("dd-MM-yyyy HH:mm:ss");
			public string DateInFormatted => DateIn?.ToString("dd-MM-yyyy HH:mm:ss");
		}

		private List<ProccessPlantOperatorsGoalExitEvents> _ppogee = new();

		public List<ProccessPlantOperatorsGoalExitEvents> VQspSystemHcproProcessPlantOperatorsGoalExitEvents(string Inicio, string Fin)
		{
			Conectar();
			this._ppogee = new();

			using SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsGoalExitEvents", cnn)
			{
				CommandType = CommandType.StoredProcedure
			};

			comando.Parameters.AddWithValue("@Inicio", Inicio);
			comando.Parameters.AddWithValue("@Fin", Fin);

			using SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				ProccessPlantOperatorsGoalExitEvents dynData = new()
				{
					OperatorIdentifier = dr.GetString(0),
					OperatorName = dr.GetString(1),
					OperatorLastName = dr.GetString(2),
					OperatorGroupDescription = dr.GetString(3),
					DateOut = dr.GetDateTime(4),
					DateIn = dr.GetDateTime(5),
					TimeOut = dr.GetString(6),
					ShiftDisplay = dr.GetString(7),
				};
				_ppogee.Add(dynData);
			}

			Desconectar();

			return _ppogee;
		}

		//
		// 20240621
		//
		public class ProccessPlantOperatorsPediluvioExitEvents
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorGroupDescription { get; set; }
			public DateTime DateOut { get; set; }
			public DateTime? DateIn { get; set; }
			public string TimeOut { get; set; }
			public string ShiftDisplay { get; set; }
			public string DateOutFormatted => DateOut.ToString("dd-MM-yyyy HH:mm:ss");
			public string DateInFormatted => DateIn?.ToString("dd-MM-yyyy HH:mm:ss");


		}

		private List<ProccessPlantOperatorsPediluvioExitEvents> _ppopee = new();

		public List<ProccessPlantOperatorsPediluvioExitEvents> VQspSystemHcproProcessPlantOperatorsPediluvioExitEvents(string Inicio, string Fin)
		{
			Conectar();
			this._ppopee = new();


			using SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsPediluvioExitEvents", cnn)
			{
				CommandType = CommandType.StoredProcedure
			};

			comando.Parameters.AddWithValue("@Inicio", Inicio);
			comando.Parameters.AddWithValue("@Fin", Fin);

			using SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				ProccessPlantOperatorsPediluvioExitEvents dynData = new()
				{
					OperatorIdentifier = dr.GetString(0),
					OperatorName = dr.GetString(1),
					OperatorLastName = dr.GetString(2),
					OperatorGroupDescription = dr.GetString(3),
					DateOut = dr.GetDateTime(4),
					DateIn = dr.GetDateTime(5),
					TimeOut = dr.GetString(6),
					ShiftDisplay = dr.GetString(7),
				};
				_ppopee.Add(dynData);
			}

			Desconectar();


			return _ppopee;
		}

		//
		// 20240627
		//
		private List<ProcessPlantOperator> _ppo = new List<ProcessPlantOperator>();
		public List<ProcessPlantOperator> VQspSystemHcproProcessPlantOperators()
		{
			Conectar();
			this._ppo = new();
			Console.WriteLine("buscando OP");
			try
			{
				SqlCommand comando = new("VQspSystemHcproProcessPlantOperators", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					ProcessPlantOperator dynData = new()
					{
						Identifier = dr[0].ToString(),
						Name = dr[1].ToString(),
						LastName = dr[2].ToString(),
						PositionDescription = dr[3].ToString(),
						Supervisor = dr[4].ToString()
					};
					_ppo.Add(dynData);
				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			{
				Desconectar();
			}

			return _ppo;

		}





		// 20240704
		public class ProcessPlantOperatorPunchToday()
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public string ShiftDisplay { get; set; }
			public string PunchSystem { get; set; }
			public string PunchDeviceId { get; set; }
			public string PunchDeviceName { get; set; }
			public DateTime PunchDate { get; set; }
		}

		public class ProcessPlantOperatorPresentToday()
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public string ShiftId { get; set; }
			public string ShiftDisplay { get; set; }
			public DateTime Begins { get; set; }
			public DateTime Ends { get; set; }
		}

		private List<ProcessPlantOperatorPresentToday> _ppoptt = new List<ProcessPlantOperatorPresentToday>();

		public List<ProcessPlantOperatorPresentToday> VQspSystemHcproProcessPlantOperatorsPresentToday()
		{
			Conectar();
			this._ppoptt = new();

			try
			{
				using SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsPresentTodayList", cnn)
				{
					CommandType = CommandType.StoredProcedure
				};

				using SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					ProcessPlantOperatorPresentToday dynData = new()
					{
						OperatorIdentifier = dr.GetString(0),
						OperatorName = dr.GetString(1),
						OperatorLastName = dr.GetString(2),
						OperatorGroupDescription = dr.GetString(3),
						OperatorPositionDescription = dr.GetString(4),
						OperatorSupervisor = dr.GetString(5),
						ShiftId = dr.GetString(6),
						ShiftDisplay = dr.GetString(7),
						Begins = dr.GetDateTime(8),
						Ends = dr.GetDateTime(9)
					};
					_ppoptt.Add(dynData);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}

			return _ppoptt;
		}










		public class ProccessPlantOperatorsEntryTimes
		{
			public string OperatorIdentifier { get; set; }
			public string Name { get; set; }
			public string LastName { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string Supervisor { get; set; }
			public DateTime GoalEntryDate { get; set; }
			public DateTime StartOfTheDay { get; set; }
			public DateTime FootBathEntry { get; set; }
			public string AdmissioTime { get; set; }
			public string LookerRoomTime { get; set; }

			public string ShiftDisplay { get; set; }
			public string GoalEntryDatetFormatted => GoalEntryDate.ToString("dd-MM-yyyy HH:mm:ss");
			public string StartOfTheDayFormatted => StartOfTheDay.ToString("dd-MM-yyyy HH:mm:ss");
			public string FootBathEntryFormatted => FootBathEntry.ToString("dd-MM-yyyy HH:mm:ss");


		}

		List<ProccessPlantOperatorsEntryTimes> _ppoet = new();
		//
		// formato de fecha : año-mes-día
		//
		public List<ProccessPlantOperatorsEntryTimes> VQspSystemHcproProcessPlantOperatorsEntryTimes(string Inicio, string Fin)
		{
			Conectar();
			this._ppoet = new();


			SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsEntryTimes", cnn)
			{
				CommandType = System.Data.CommandType.StoredProcedure
			};

			comando.Parameters.AddWithValue("@Inicio", Inicio);
			comando.Parameters.AddWithValue("@Fin", Fin);
			SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				ProccessPlantOperatorsEntryTimes dynData = new()
				{
					OperatorIdentifier = dr.GetString(0),
					Name = dr.GetString(1),
					LastName = dr.GetString(2),
					OperatorGroupDescription = dr.GetString(3),
					Supervisor = dr.GetString(4),
					GoalEntryDate = dr.GetDateTime(5),
					StartOfTheDay = dr.GetDateTime(6),
					FootBathEntry = dr.GetDateTime(7),
					AdmissioTime = dr.GetString(8),
					LookerRoomTime = dr.GetString(9),
					ShiftDisplay = dr.GetString(10),
				};
				_ppoet.Add(dynData);
			}



			Desconectar();


			return _ppoet;

		}

		// 20240719
		// VQspSystemHcproProcessPlantOperatorsTimeOff
		public class ProcessPlantOperatorTimeOff
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public int Absences { get; set; }
		}

		private List<ProcessPlantOperatorTimeOff> _ppostoto = new();

		public List<ProcessPlantOperatorTimeOff> VQspSystemHcproProcessPlantOperatorsTimeOff(string Inicio, string Fin)
		{
			Conectar();
			this._ppostoto = new();


			using SqlCommand comando = new("VQspSystemHcproProcessPlantOperatorsTimeOff", cnn)
			{
				CommandType = CommandType.StoredProcedure
			};

			comando.Parameters.AddWithValue("@Inicio", Inicio);
			comando.Parameters.AddWithValue("@Fin", Fin);

			using SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				ProcessPlantOperatorTimeOff dynData = new()
				{
					OperatorIdentifier = dr.GetString(0),
					OperatorName = dr.GetString(1),
					OperatorLastName = dr.GetString(2),
					OperatorGroupDescription = dr.GetString(3),
					OperatorSupervisor = dr.GetString(4),
					OperatorPositionDescription = dr.GetString(5),
					Absences = dr.GetInt16(6)
				};
				_ppostoto.Add(dynData);
			}

			Desconectar();

			return _ppostoto;
		}


		public class ProccessPlantOperatorsDashboardWithStaffing
		{
			public DateTime ShiftDate { get; set; }
			public string ShiftDisplay { get; set; }
			public string ShiftGroup { get; set; }
			public int ShiftPersonCount { get; set; }
		}
		private List<ProccessPlantOperatorsDashboardWithStaffing> _ppodws = new List<ProccessPlantOperatorsDashboardWithStaffing>();

		public List<ProccessPlantOperatorsDashboardWithStaffing> VQspSystemHcproProccessPlantOperatorsDashboardWithStaffing(string Inicio, string Fin)
		{
			Conectar();
			this._ppodws = new();

			try
			{
				SqlCommand comando = new("VQspSystemHcproProccessPlantOperatorsDashboardWithStaffing", cnn)
				{

					CommandType = System.Data.CommandType.StoredProcedure
				};

				comando.Parameters.AddWithValue("@Inicio", Inicio);
				comando.Parameters.AddWithValue("@Fin", Fin);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					ProccessPlantOperatorsDashboardWithStaffing dynData = new()
					{
						ShiftDate = (DateTime)dr[0],
						ShiftDisplay = dr[1].ToString(),
						ShiftGroup = dr[2].ToString(),
						ShiftPersonCount = (int)dr[3]
					};
					_ppodws.Add(dynData);
				}
				dr.Close();

			}
			catch (Exception e)
			{
				Console.WriteLine(e.Message);
				Console.WriteLine("excepcion modelo ");
				Console.WriteLine(e.StackTrace);
			}
			finally
			{
				Desconectar();
			}

			return _ppodws;
		}












	}


	#region Modelo Ingesta API GeoVictoria 

	// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
	public class AccomplishedExtraTime
	{
	}

	public class AccomplishedExtraTimeAfter
	{
	}

	public class AccomplishedExtraTimeBefore
	{
	}

	public class AssignedExtraTime
	{
	}

	public class AssignedExtraTimeAfter
	{
	}

	public class AssignedExtraTimeBefore
	{
	}

	public class TimeOffsI
	{
		public string TimeOffTypeDescription { get; set; }
	}

	public class PlannedInterval
	{
		public string Date { get; set; }
		public List<Punch> Punches { get; set; }
		public List<Shift> Shifts { get; set; }
		public string Delay { get; set; }
		public string BreakDelay { get; set; }
		public string EarlyLeave { get; set; }
		public List<TimeOffsI> TimeOffs { get; set; }
		public string WorkedHours { get; set; }
		public string Absent { get; set; }
		public string Holiday { get; set; }
		public string Worked { get; set; }
		public string NonWorkedHours { get; set; }
		public string ActuallyNocturnalWorkedHours { get; set; }
		public string CoveredNonWorkingHours { get; set; }
		public string AuthorizedOvertimeBefore { get; set; }
		public string AuthorizedOvertimeAfter { get; set; }
		public string TotalAuthorizedOvertime { get; set; }
		public AccomplishedExtraTimeBefore AccomplishedExtraTimeBefore { get; set; }
		public AccomplishedExtraTimeAfter AccomplishedExtraTimeAfter { get; set; }
		public AccomplishedExtraTime AccomplishedExtraTime { get; set; }
		public AssignedExtraTimeBefore AssignedExtraTimeBefore { get; set; }
		public AssignedExtraTimeAfter AssignedExtraTimeAfter { get; set; }
		public AssignedExtraTime AssignedExtraTime { get; set; }
		public string ExtraTimeBeforeShift { get; set; }
		public string ExtraTimeAfterShift { get; set; }

		public static implicit operator List<object>(PlannedInterval v)
		{
			throw new NotImplementedException();
		}
	}

	public class Punch
	{
		public string Type { get; set; }
		public string Date { get; set; }
		public string Origin { get; set; }
		public string GroupDescription { get; set; }
		public string UploadDate { get; set; }
		public string ShiftPunchType { get; set; }
		public bool? AssignedInBook { get; set; }
		public string BoxSn { get; set; }
		public string IdTask { get; set; }
		public string IdProject { get; set; }
		public string Checksum { get; set; }
		public string UserIdentifier { get; set; }
	}

	public class RootGV
	{
		public List<User> Users { get; set; }
	}

	public class Shift
	{
		public string Ends { get; set; }
		public string Begins { get; set; }
		public string Id { get; set; }
		public string StartTime { get; set; }
		public string MaxStartTime { get; set; }
		public string ExitTime { get; set; }
		public string Type { get; set; }
		public string FixedShiftHours { get; set; }
		public string ShiftDisplay { get; set; }
		public string BreakType { get; set; }
		public string BreakMinutes { get; set; }
		public string BreakStart { get; set; }
		public string BreakEnd { get; set; }
		public string Status { get; set; }
		public string Custom { get; set; }
	}

	public class User
	{
		public List<PlannedInterval> PlannedInterval { get; set; }
		public string GroupDescription { get; set; }
		public string Identifier { get; set; }

	}



	#endregion

	#region Modelo Ingesta API GeoVictoria - Casino

	public class RootGVCasino
	{
		public List<UserCasinoGV> Users { get; set; }
	}

	public class UserCasinoGV
	{
		public string UserIdentifier { get; set; }
		public string UploadDate { get; set; }
		public string FoodType { get; set; }
		public string BoxSn { get; set; }
	}




	#endregion

	// reestructuración 
	// 20250204
	public class ProcessPlantOperatorDto()
	{
		public string Id { get; set; }
		public string Identifier { get; set; }
		public string Name { get; set; }
		public string LastName { get; set; }
		public string Enabled { get; set; }
		public string PositionId { get; set; }
		public string PositionDescription { get; set; }
		public string WeeklyWorkingHoursCodeId { get; set; }
		public string WeeklyWorkingHoursCodeDescription { get; set; }
		public string Email { get; set; }
		public string CustomColumn1 { get; set; }
		public string SchedulerId { get; set; }
		public string SchedulerStart { get; set; }
		public string SchedulerPeriodStart { get; set; }
		public string ContractDate { get; set; }
		public string EndContractDate { get; set; }
		public string Supervisor { get; set; }

	}



	public class ProcessPlantOperatorShiftsDto()
	{
		public string OperatorIdentifier { get; set; }
		public string Name { get; set; }
		public string LastName { get; set; }
		public string PositionDescription { get; set; }
		public string OperatorGroupDescription { get; set; }
		public string Supervisor { get; set; }
		public string ShiftId { get; set; }
		public string ShiftDisplay { get; set; }
		public DateTime Begins { get; set; }
		public DateTime Ends { get; set; }
	}

	public class ProcessPlantOperatorAssignmentDto()
	{
		public string OperatorIdentifier { get; set; }
		public string OperatorSupervisor { get; set; }
		public string OperatorGroupDescription { get; set; }
		public string Allocator { get; set; }

	}


	public class ProcessPlantOperatorPositionIndicatorsDto()
	{
		public int OpPresent { get; set; }
		public int OpAbsent { get; set; }
		public int OpAsigned { get; set; }
		public int OpAbroad { get; set; }
		public int OpOutsideProcessArea { get; set; }
		public int OpNoDayStarted { get; set; }
	}

	public class ProcessPlantOperatorGroupByGroupDto
	{
		public string OperatorGroupDescription { get; set; }
		public int Total;
	}

	public class ProcessPlantOperatorMaxPunchBSDto
	{
		public DateTime MaxDatePunch { get; set; }
	}

	public class ProcessPlantOperatorsOutsideProcessAreaTodayDto
	{
		public string OperatorIdentifier { get; set; }
		public string OperatorName { get; set; }
		public string OperatorLastName { get; set; }
		public string OperatorGroupDescription { get; set; }
		public string OperatorPositionDescription { get; set; }
		public string OperatorSupervisor { get; set; }
		public DateTime OperatorShiftBegin { get; set; }
		public DateTime OperatorShiftEnd { get; set; }
		public string OperatorShiftDescription { get; set; }
		public DateTime OperatorLastOutDate { get; set; }
		public string OperatorLastOutDeviceName { get; set; }
		public string OperatorTimeOutside { get; set; }

	}

		public class ProcessPlantOperatorShiftsAbsentTodayDto()
		{
			public string OperatorIdentifier { get; set; }
			public string OperatorName { get; set; }
			public string OperatorLastName { get; set; }
			public string OperatorPositionDescription { get; set; }
			public string OperatorGroupDescription { get; set; }
			public string OperatorSupervisor { get; set; }
			public string ShiftId { get; set; }
			public string ShiftDisplay { get; set; }
			public DateTime Begins { get; set; }
			public DateTime Ends { get; set; }
			public string TimeOffDescription { get; set; }

		}





}
