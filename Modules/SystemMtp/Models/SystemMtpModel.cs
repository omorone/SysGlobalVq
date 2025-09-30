using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Numerics;
using WebApplicationPlanta.Controllers;

namespace WebApplicationPlanta.Models
{
	// <summary>
	// Clase para administrar la conexión con la base de datos
	// </summary>
	public class SystemMtpModel : SystemMtpConnectionController
	{

		public static readonly Dictionary<int, string> GroupAccount = new()
		{
			{1, "GAV" },
			{2, "PRODUCTIVO" }
		};
		public static readonly Dictionary<int, string> GroupAccountResponsible = new()
		{
			{1, "GAV" },
            //{2, "Farming" },
            //{3, "Planta" },
            {4, "PRODUCTIVO" }
		};
		public static readonly Dictionary<int, string> YearsForMTP = new()
		{
			{1, "2020" },
			{2, "2021" },
			{3, "2022" },
			{4, "2023" },
			{5, "2024" },
			{6, "2025" },
			{7, "2026" },
			{8, "2027" },
			{9, "2028" },
			{10, "2029" }
		};
		public static readonly Dictionary<int, string> YearsForMTPHistory = new()
		{
			{1, "2020" },
			{2, "2021" },
			{3, "2022" },
			{4, "2023" },

		};


		//
		// modelos MTP
		//

		// Cuentas - Account
		public class VQSystemMtpAccount()
		{
			public string Id { get; set; }
			public string Clasificacion { get; set; }
			public Int64 ClCoste { get; set; }
			public string Responsable { get; set; }
			public string DenomClaseDeCoste { get; set; }
			public string Grupo { get; set; }
			public DateTime TimeStamp { get; set; }
		}

		// Cuentas Declaradas - Account Declared
		public class VQSystemMtpAccountDeclared()
		{
			public string Id { get; set; }
			public string Gerencia { get; set; }
			public string Ceco { get; set; }
			public string NombreCeco { get; set; }
			public string Grupo { get; set; }
			public string Clasificacion { get; set; }
			public Int64 ClCoste { get; set; }
			public string DenomClaseDeCoste { get; set; }
			public string Responsable { get; set; }
			public decimal Enero { get; set; }
			public decimal Febrero { get; set; }
			public decimal Marzo { get; set; }
			public decimal Abril { get; set; }
			public decimal Mayo { get; set; }
			public decimal Junio { get; set; }
			public decimal Julio { get; set; }
			public decimal Agosto { get; set; }
			public decimal Septiembre { get; set; }
			public decimal Octubre { get; set; }
			public decimal Noviembre { get; set; }
			public decimal Diciembre { get; set; }
			public int Anio { get; set; }
			public DateTime TimeStamp { get; set; }
		}

		// Ceco
		public class VQSystemMtpCeco()
		{
			public string Id { get; set; }
			public string Gerencia { get; set; }
			public string Ceco { get; set; }
			public string NombreCeco { get; set; }
			public string Grupo { get; set; }
			public DateTime TimeStamp { get; set; }
		}

		// Responsable de Cuentas - Responsibles Account
		public class VQSystemMtpResponsiblesAccount()
		{
			public string Id { get; set; }
			public string Nombre { get; set; }
			public string Correo { get; set; }
			public string Responsabilidad { get; set; }
			public DateTime TimeStamp { get; set; }
		}

		// Usuarios - User
		public class VQSystemMtpUser()
		{
			public string Id { get; set; }
			public string Nombre { get; set; }
			public string Correo { get; set; }
			public string Ceco { get; set; }
			public string NombreCeco { get; set; }
			public string Gerencia { get; set; }
			public DateTime TimeStamp { get; set; }
		}


		//
		// Lista de Usuarios
		//
		List<VQSystemMtpUser> _smu = new List<VQSystemMtpUser>();

		public List<VQSystemMtpUser> VQspSystemMtpUserList()
		{
			Conectar();
			this._smu = new();


			SqlCommand comando = new("VQspSystemMtpUserList", cnn)
			{
				CommandType = System.Data.CommandType.StoredProcedure
			};

			SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				VQSystemMtpUser dynData = new()
				{
					Nombre = dr[0].ToString(),
					Correo = dr[1].ToString(),
					Ceco = dr[2].ToString(),
					NombreCeco = dr[3].ToString(),
					Gerencia = dr[4].ToString()
				};

				_smu.Add(dynData);

			}
			dr.Close();

			Desconectar();


			return _smu;

		}


		//
		// Lista de Cecos
		//
		private List<VQSystemMtpCeco> _smc = new List<VQSystemMtpCeco>();

		public List<VQSystemMtpCeco> VQspSystemMtpCecoList()
		{
			Conectar();
			this._smc = new();


			SqlCommand comando = new("VQspSystemMtpCecoList", cnn)
			{
				CommandType = System.Data.CommandType.StoredProcedure
			};

			SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				VQSystemMtpCeco dynData = new()
				{
					Gerencia = dr[0].ToString(),
					Ceco = dr[1].ToString(),
					NombreCeco = dr[2].ToString(),
					Grupo = dr[3].ToString()
				};
				_smc.Add(dynData);
			}
			dr.Close();

			Desconectar();

			return _smc;

		}

		//
		// Lista de Cuentas
		//
		List<VQSystemMtpAccount> _sma = new List<VQSystemMtpAccount>();

		public List<VQSystemMtpAccount> VQspSystemMtpAccountList()
		{
			Conectar();
			this._sma = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpAccountList", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpAccount dynData = new()
					{
						ClCoste = (Int64)dr[0],
						Clasificacion = dr[1].ToString(),
						DenomClaseDeCoste = dr[2].ToString(),
						Responsable = dr[3].ToString(),
						Grupo = dr[4].ToString()
					};
					_sma.Add(dynData);
				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _sma;
		}

		//
		// Lista Responsables de Cuentas
		//
		List<VQSystemMtpResponsiblesAccount> _smra = new List<VQSystemMtpResponsiblesAccount>();

		public List<VQSystemMtpResponsiblesAccount> VQspSystemMtpResponsiblesAccountList()
		{
			Conectar();
			this._smra = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpResponsiblesAccountList", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpResponsiblesAccount dynData = new()
					{
						Nombre = dr[0].ToString(),
						Correo = dr[1].ToString(),
						Responsabilidad = dr[2].ToString()
					};
					_smra.Add(dynData);
				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _smra;
		}

		//
		// Estadísticas - Panel Principal [Perfil de Admin]
		//
		public class VQSystemMtpAdminStatistics
		{

			public int TotalAccount { get; set; }
			public int TotalCeco { get; set; }
			public int TotalUser { get; set; }
			public int TotalResponsiblesAccount { get; set; }

		}
		private VQSystemMtpAdminStatistics _smas = new VQSystemMtpAdminStatistics();

		public VQSystemMtpAdminStatistics VQspSystemMtpAdminStatistics()
		{
			Conectar();
			this._smas = new();

			SqlCommand comando = new("VQspSystemMtpAdminStatistics", cnn)
			{
				CommandType = System.Data.CommandType.StoredProcedure
			};

			SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				VQSystemMtpAdminStatistics dynData = new()
				{
					TotalAccount = (int)dr[0],
					TotalCeco = (int)dr[1],
					TotalUser = (int)dr[2],
					TotalResponsiblesAccount = (int)dr[3]
				};

				_smas = dynData;

			}
			dr.Close();

			Desconectar();


			return _smas;
		}



		// RESPONSABLE DE CECOS 

		//
		// Lista de Cecos Asignados al Usuario
		//
		List<VQSystemMtpUser> _smuc = new List<VQSystemMtpUser>();

		public List<VQSystemMtpUser> VQspSystemMtpUserCecoListByEmail(string Correo)
		{
			Conectar();
			this._smuc = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpUserCecoListByEmail", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};
				comando.Parameters.AddWithValue("@correo", Correo);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpUser dynData = new()
					{
						Nombre = dr[0].ToString(),
						Correo = dr[1].ToString(),
						Ceco = dr[2].ToString(),
						NombreCeco = dr[3].ToString(),
						Gerencia = dr[4].ToString()
					};

					_smuc.Add(dynData);

				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _smuc;

		}

		//
		// Lista de Cuentas Declaradas por Ceco, Año y Correo
		//
		private List<VQSystemMtpAccountDeclared> _smuabcay = new List<VQSystemMtpAccountDeclared>();

		public List<VQSystemMtpAccountDeclared> VQspSystemMtpUserMonitorAccountsByCecoAndYear(string Correo, string Ceco, int Year)
		{
			Conectar();
			this._smuabcay = new();


			SqlCommand comando = new("VQspSystemMtpUserMonitorAccountsByCecoAndYear", cnn)
			{
				CommandType = System.Data.CommandType.StoredProcedure
			};
			comando.Parameters.AddWithValue("@correo", Correo);
			comando.Parameters.AddWithValue("@ceco", Ceco);
			comando.Parameters.AddWithValue("@year", Year);
			SqlDataReader dr = comando.ExecuteReader();

			while (dr.Read())
			{
				VQSystemMtpAccountDeclared dynData = new()
				{
					Gerencia = dr[0].ToString(),
					Ceco = dr[1].ToString(),
					NombreCeco = dr[2].ToString(),
					Grupo = dr[3].ToString(),
					Clasificacion = dr[4].ToString(),
					ClCoste = (Int64)dr[5],
					DenomClaseDeCoste = dr[6].ToString(),
					Responsable = dr[7].ToString(),
					Enero = (decimal)dr[8],
					Febrero = (decimal)dr[9],
					Marzo = (decimal)dr[10],
					Abril = (decimal)dr[11],
					Mayo = (decimal)dr[12],
					Junio = (decimal)dr[13],
					Julio = (decimal)dr[14],
					Agosto = (decimal)dr[15],
					Septiembre = (decimal)dr[16],
					Octubre = (decimal)dr[17],
					Noviembre = (decimal)dr[18],
					Diciembre = (decimal)dr[19],
					Anio = (int)dr[20]
				};

				_smuabcay.Add(dynData);

			}
			dr.Close();


			Desconectar();


			return _smuabcay;

		}

		//
		// Lista de Cuentas Declaradas por Ceco, Año y Correo
		//
		private List<VQSystemMtpAccountDeclared> _smuabcayh = new List<VQSystemMtpAccountDeclared>();

		public List<VQSystemMtpAccountDeclared> VQspSystemMtpUserMonitorAccountsByCecoAndYearHistory(string Correo, string Ceco, int Year)
		{
			Conectar();
			this._smuabcayh = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpUserMonitorAccountsByCecoAndYearHistory", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};
				comando.Parameters.AddWithValue("@correo", Correo);
				comando.Parameters.AddWithValue("@ceco", Ceco);
				comando.Parameters.AddWithValue("@year", Year);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpAccountDeclared dynData = new()
					{

						Gerencia = dr[0].ToString(),
						Ceco = dr[1].ToString(),
						NombreCeco = dr[2].ToString(),
						Grupo = dr[3].ToString(),
						Clasificacion = dr[4].ToString(),
						ClCoste = (Int64)dr[5],
						DenomClaseDeCoste = dr[6].ToString(),
						Responsable = dr[7].ToString(),
						Enero = (decimal)dr[8],
						Febrero = (decimal)dr[9],
						Marzo = (decimal)dr[10],
						Abril = (decimal)dr[11],
						Mayo = (decimal)dr[12],
						Junio = (decimal)dr[13],
						Julio = (decimal)dr[14],
						Agosto = (decimal)dr[15],
						Septiembre = (decimal)dr[16],
						Octubre = (decimal)dr[17],
						Noviembre = (decimal)dr[18],
						Diciembre = (decimal)dr[19],
						Anio = (int)dr[20]

					};

					_smuabcayh.Add(dynData);

				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _smuabcayh;

		}

		public class VQSystemMtpSummaryByYear
		{
			public string Clasificacion { get; set; }
			public Int64 ClCoste { get; set; }
			public string DenomClaseDeCoste { get; set; }
			public string Responsable { get; set; }
			public decimal _2020 { get; set; }
			public decimal _2021 { get; set; }
			public decimal _2022 { get; set; }
			public decimal _2023 { get; set; }
			public decimal _2024 { get; set; }
			public decimal _2025 { get; set; }
			public decimal _2026 { get; set; }
			public decimal _2027 { get; set; }
			public decimal _2028 { get; set; }
			public decimal _2029 { get; set; }
		}

		private List<VQSystemMtpSummaryByYear> _smsby = new List<VQSystemMtpSummaryByYear>();

		public List<VQSystemMtpSummaryByYear> VQspSystemMtpUserMonitorAccountsByCecoAndYearSummary(string Correo, string Ceco)
		{
			Conectar();
			this._smsby = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpUserMonitorAccountsByCecoAndYearSummary", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};
				comando.Parameters.AddWithValue("@correo", Correo);
				comando.Parameters.AddWithValue("@ceco", Ceco);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpSummaryByYear dynData = new()
					{

						Clasificacion = dr[0].ToString(),
						ClCoste = (Int64)dr[1],
						DenomClaseDeCoste = dr[2].ToString(),
						Responsable = dr[3].ToString(),
						_2020 = (decimal)dr[4],
						_2021 = (decimal)dr[5],
						_2022 = (decimal)dr[6],
						_2023 = (decimal)dr[7],
						_2024 = (decimal)dr[8],
						_2025 = (decimal)dr[9],
						_2026 = (decimal)dr[10],
						_2027 = (decimal)dr[11],
						_2028 = (decimal)dr[12],
						_2029 = (decimal)dr[13],
					};

					_smsby.Add(dynData);

				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _smsby;

		}



		// RESPONSABLE DE CUENTAS

		// Lista de 'Denominación de Clase de Coste' asignados al usuario [usuarios con perfil transversal]
		//
		private List<VQSystemMtpAccount> _smadcdc = new List<VQSystemMtpAccount>();

		public List<VQSystemMtpAccount> VQspSystemMtpUserDenomClaseDeCosteListByEmail(string Correo)
		{
			Conectar();
			this._smadcdc = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpUserDenomClaseDeCosteListByEmail", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};
				comando.Parameters.AddWithValue("@correo", Correo);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpAccount dynData = new()
					{
						DenomClaseDeCoste = dr[0].ToString()
					};

					_smadcdc.Add(dynData);

				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _smadcdc;

		}


		//
		// RESPONSABLE DE CECO Y RESPONSABLE DE CUENTA 
		// Actualizar Cuenta declarada 
		// 
		public class SystemMtpAccountDeclaredUpdate
		{
			public string Month { get; set; }
			public decimal Value { get; set; }
			public string Ceco { get; set; }
			public int Year { get; set; }
			public Int64 ClCoste { get; set; }
			public string Usuario { get; set; }
		}

		public int VQspSystemMtpAccountDeclaredUpdate(SystemMtpAccountDeclaredUpdate dynData)
		{
			Conectar();
			int registro = 0;
			try
			{
				SqlCommand comando = new("VQspSystemMtpAccountDeclaredUpdate", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};

				comando.Parameters.AddWithValue("@_Month", dynData.Month);
				comando.Parameters.AddWithValue("@_Value", dynData.Value);
				comando.Parameters.AddWithValue("@_Ceco", dynData.Ceco);
				comando.Parameters.AddWithValue("@_Year", dynData.Year);
				comando.Parameters.AddWithValue("@_ClCoste", dynData.ClCoste);
				comando.Parameters.AddWithValue("@_Usuario", dynData.Usuario);
				comando.ExecuteNonQuery();
				registro = 1;
			}
			catch (Exception e)
			{
				Console.WriteLine($"Excepción controlada : {e.Message} {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}
			return registro;
		}



		// usuario responsable de cuentas
		public List<VQSystemMtpAccountDeclared> VQspSystemMtpUserResponsibleAccountsByCecoYearAndAccounts(string Correo, string Cecos, string Accounts, int Year)
		{
			Conectar();
			this._smuabcay = new();

			try
			{
				SqlCommand comando = new("VQspSystemMtpUserResponsibleAccountsByCecoYearAndAccounts", cnn)
				{
					CommandType = System.Data.CommandType.StoredProcedure
				};
				comando.Parameters.AddWithValue("@Correo", Correo);
				comando.Parameters.AddWithValue("@Cecos", Cecos);
				comando.Parameters.AddWithValue("@Year", Year);
				comando.Parameters.AddWithValue("@Accounts", Accounts);
				SqlDataReader dr = comando.ExecuteReader();

				while (dr.Read())
				{
					VQSystemMtpAccountDeclared dynData = new()
					{
						Gerencia = dr[0].ToString(),
						Ceco = dr[1].ToString(),
						NombreCeco = dr[2].ToString(),
						Grupo = dr[3].ToString(),
						Clasificacion = dr[4].ToString(),
						ClCoste = (Int64)dr[5],
						DenomClaseDeCoste = dr[6].ToString(),
						Responsable = dr[7].ToString(),
						Enero = (decimal)dr[8],
						Febrero = (decimal)dr[9],
						Marzo = (decimal)dr[10],
						Abril = (decimal)dr[11],
						Mayo = (decimal)dr[12],
						Junio = (decimal)dr[13],
						Julio = (decimal)dr[14],
						Agosto = (decimal)dr[15],
						Septiembre = (decimal)dr[16],
						Octubre = (decimal)dr[17],
						Noviembre = (decimal)dr[18],
						Diciembre = (decimal)dr[19],
						Anio = (int)dr[20]
					};

					_smuabcay.Add(dynData);


				}
				dr.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine($"excepcion modelo {e.Message}, {e.StackTrace}");
			}
			finally
			{
				Desconectar();
			}

			return _smuabcay;

		}


		// BULK USUARIOS
		public static void VQBulkSystemMtpAdminMonitorUserImportUpload(DataTable dataTable)
		{
			using var connection = new SqlConnection(cnnstr);
			connection.Open();
			using (var bulkCopy = new SqlBulkCopy(connection))
			{
				bulkCopy.DestinationTableName = "VQtbSystemMtpUserd";
				bulkCopy.ColumnMappings.Add("GERENCIA", "gerencia");
				bulkCopy.ColumnMappings.Add("CECO", "ceco");
				bulkCopy.ColumnMappings.Add("NOMBRE DE CECO", "nombrececo");
				bulkCopy.ColumnMappings.Add("NOMBRE", "nombre");
				bulkCopy.ColumnMappings.Add("CORREO", "correo");
				bulkCopy.ColumnMappings.Add("USUARIO", "usuario");
				bulkCopy.WriteToServer(dataTable);
			}
			connection.Close();
		}

		// BULK CECOS
		public static void VQBulkSystemMtpAdminMonitorCecoImportUpload(DataTable dataTable)
		{
			using var connection = new SqlConnection(cnnstr);
			connection.Open();
			using (var bulkCopy = new SqlBulkCopy(connection))
			{
				bulkCopy.DestinationTableName = "VQtbSystemMtpCecod";
				bulkCopy.ColumnMappings.Add("GERENCIA", "gerencia");
				bulkCopy.ColumnMappings.Add("CECO", "ceco");
				bulkCopy.ColumnMappings.Add("NOMBRE DE CECO", "nombrececo");
				bulkCopy.ColumnMappings.Add("GRUPO", "grupo");
				bulkCopy.ColumnMappings.Add("USUARIO", "usuario");
				bulkCopy.WriteToServer(dataTable);
			}
			connection.Close();
		}

		// BULK ACCOUNTS
		public static void VQBulkSystemMtpAdminMonitorAccountImportUpload(DataTable dataTable)
		{
			using var connection = new SqlConnection(cnnstr);
			connection.Open();
			using (var bulkCopy = new SqlBulkCopy(connection))
			{
				bulkCopy.DestinationTableName = "VQtbSystemMtpAccountd";
				bulkCopy.ColumnMappings.Add("CL.COSTE", "clcoste");
				bulkCopy.ColumnMappings.Add("CLASIFICACIÓN", "clasificacion");
				bulkCopy.ColumnMappings.Add("DENOM.CLASE DE COSTE", "denomclasedecoste");
				bulkCopy.ColumnMappings.Add("GRUPO", "grupo");
				bulkCopy.ColumnMappings.Add("RESPONSABLE", "responsable");
				bulkCopy.ColumnMappings.Add("USUARIO", "usuario");
				bulkCopy.WriteToServer(dataTable);
			}
			connection.Close();
		}

		// BULK RESPONSABLES DE CUENTAS
		public static void VQBulkSystemMtpAdminMonitorResponsibleAccountImportUpload(DataTable dataTable)
		{
			using var connection = new SqlConnection(cnnstr);
			connection.Open();

			using (var bulkCopy = new SqlBulkCopy(connection))
			{
				Console.WriteLine("dentro de bulk");
				bulkCopy.DestinationTableName = "VQtbSystemMtpResponsiblesAccountd";
				bulkCopy.ColumnMappings.Add("NOMBRE", "nombre");
				bulkCopy.ColumnMappings.Add("CORREO", "correo");
				bulkCopy.ColumnMappings.Add("RESPONSABILIDAD", "responsabilidad");
				bulkCopy.ColumnMappings.Add("USUARIO", "usuario");
				bulkCopy.WriteToServer(dataTable);
			}
			connection.Close();
		}

		// BULK DECLARACIÓN DE CUENTAS
		public static void VQSystemMtpUserMonitorAccountsUpload(DataTable dataTable)
		{
			using var connection = new SqlConnection(cnnstr);
			connection.Open();
			using (var bulkCopy = new SqlBulkCopy(connection))
			{

				bulkCopy.DestinationTableName = "VQtbSystemMtpAccountDeclaredd";
				bulkCopy.ColumnMappings.Add("Cl.COSTE", "clcoste");
				bulkCopy.ColumnMappings.Add("CECO", "ceco");
				bulkCopy.ColumnMappings.Add("YEAR", "anio");
				bulkCopy.ColumnMappings.Add("ENERO", "enero");
				bulkCopy.ColumnMappings.Add("FEBRERO", "febrero");
				bulkCopy.ColumnMappings.Add("MARZO", "marzo");
				bulkCopy.ColumnMappings.Add("ABRIL", "abril");
				bulkCopy.ColumnMappings.Add("MAYO", "mayo");
				bulkCopy.ColumnMappings.Add("JUNIO", "junio");
				bulkCopy.ColumnMappings.Add("JULIO", "julio");
				bulkCopy.ColumnMappings.Add("AGOSTO", "agosto");
				bulkCopy.ColumnMappings.Add("SEPTIEMBRE", "septiembre");
				bulkCopy.ColumnMappings.Add("OCTUBRE", "octubre");
				bulkCopy.ColumnMappings.Add("NOVIEMBRE", "noviembre");
				bulkCopy.ColumnMappings.Add("DICIEMBRE", "diciembre");
				bulkCopy.ColumnMappings.Add("USUARIO", "usuario");

				bulkCopy.WriteToServer(dataTable);

			}
			connection.Close();



		}



	}



}
