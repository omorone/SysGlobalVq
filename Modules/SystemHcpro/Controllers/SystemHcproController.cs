using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using WebApplicationPlanta.Models;
using WebApplicationPlanta.Repository;
using static WebApplicationPlanta.Models.SystemHcproModel;

namespace WebApplicationPlanta.Controllers
{

	public class SystemHcproController : Controller
	{

		static readonly DateTime DateNow = DateTime.Now;
		protected static SystemAdminUserADModel UserAD = new();
		protected static List<SystemForUsers> SistemasDelUsuario = new();
		TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific SA Standard Time");

		private readonly SystemHcproRepository _systemHcproRepository = new();

		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("46dd86b6-5522-4f6e-9ede-d92f999b5223")]
		public IActionResult Index()
		{
			var user = HttpContext.User;

			UserAD = UserService.GetUserDataAsync(user);

			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return RedirectToAction("HcproAdminMonitor", "SystemHcpro");

		}

		// <summary>
		// H0 - Panel Principal
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("c464c68c-a254-4bf8-a879-e1c5401f263a")]
		public IActionResult HcproAdminMonitor()
		{

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;

			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			var PositionIndicator = _systemHcproRepository.SystemHcproProcessPlantOperatorsPositionIndicatorsToday();

			ViewBag.OpPresent = PositionIndicator.OpPresent;
			ViewBag.OpAbsent = PositionIndicator.OpAbsent;
			ViewBag.OpAsigned = PositionIndicator.OpAsigned;
			ViewBag.OpAbroad = PositionIndicator.OpAbroad;
			ViewBag.OpOutsideProcessArea = PositionIndicator.OpOutsideProcessArea;
			ViewBag.OpNoDayStarted = PositionIndicator.OpNoDayStarted;


			var OperatorGroupByGroup = _systemHcproRepository.SystemHcproProcessPlantOperatorsPresentTodayGroupByGroupList();

			ViewBag.OpGroupByGroup = OperatorGroupByGroup;

			var MaxPunchBS = _systemHcproRepository.SystemHcproProcessPlantOperatorsPunchsMaxDate();

			ViewBag.LastActualization = MaxPunchBS.MaxDatePunch.ToString("dd-MM-yyyy HH:mm:ss");

			var OperatorsOutsideProcessAreaToday = _systemHcproRepository.SystemHcproProcessPlantOperatorsOutsideProcessAreaToday();

			ViewBag.GroupedData = OperatorsOutsideProcessAreaToday.GroupBy(o => o.OperatorGroupDescription).Select(g => new
			{
				OperatorGroupDescription = g.Key,
				Count = g.Count()
			}).ToList();


			return View();

		}

		// <summary>
		// H01 - Personas Asignadas en el día actual
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("e720a303-8dc0-41af-91bf-419bfb23bb4e")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorShiftsToday()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			var _ppos = _systemHcproRepository.SystemHcproShiftsTodayList();

			ViewBag.Sf = _ppos;

			return View();
		}



		//<summary>>
		// H10 - Marcas con tiempo calculado en el día actual
		//</summary>>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("df5a8266-8c95-49aa-9a8f-6ea834b7cbee/{id?}")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorPunchsTodayWithTime(string id)
		{

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;


			SystemHcproModel obj = new();
			List<ProcessPlantOperatorPunchTodayWithTime> _ppoptwt = new();

			if (null != id && id.Length > 0)
			{

				_ppoptwt = obj.VQspSystemHcproProcessPlantOperatorsPunchsTodayListWithTimeByIdentifier(id);
			}
			else
			{
				_ppoptwt = obj.VQspSystemHcproProcessPlantOperatorsPunchsWithTimeToday();
			}

			ViewBag.Sf = null;
			if (_ppoptwt.Count > 0)
			{
				ViewBag.Sf = _ppoptwt;
			}

			return View();
		}

		//<summary>
		//H02 - Personas Presentes en el turno actual
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("01d20aac-7a5a-44b7-935f-17e0f124441c")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorPresentToday()
		{

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			var objM = new SystemHcproModel();
			List<ProcessPlantOperatorPresentToday> _ppopt = new();
			_ppopt = objM.VQspSystemHcproProcessPlantOperatorsPresentToday();
			ViewBag.Sf = null;
			if (_ppopt.Count > 0)
			{
				ViewBag.Sf = _ppopt;
			}
			return View();
		}

		//<summary>
		// H03 - Personas Ausentes en el turno actual
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("aafe0c8e-16a2-40fd-ba4b-41359c794a2a")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorAbsentToday()
		{

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			var OperatorsAbsentsToday = _systemHcproRepository.SystemHcproProcessPlantOperatorsAbsentToday();
			ViewBag.Sf = OperatorsAbsentsToday;

			return View();

		}

		//<summary>
		//H09 - Búsqueda Avanzada
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("05d6cf04-211c-499a-8a08-3697d5353bf5")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorAdvancedSearches()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return View();

		}

		// <summary>
		// H09.1 - Búsqueda Avanzada
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("f983b61e-8cd4-4399-aa51-b3ac38c89f7a")]
		public string HcproAdminMonitorProcessPlantOperatorAdvancedSearchesConfig(string jsonEstandar)
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			ViewBag.User = UserAD;

			dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

			var OperatorsAdvancesSearch = _systemHcproRepository.SystemHcproProcessPlantOperatorsAdvancesSearch($"{dynData.from}", $"{dynData.to}");

			respuesta.estado = "ok";
			respuesta.msg = "Datos Encontrados";

			respuesta.datos = JsonSerializer.Serialize(OperatorsAdvancesSearch);

			return (string)JsonSerializer.Serialize(respuesta);

		}

		//<summary>
		//HU06 - Personas fuera del área de proceso en el turno actual
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("b85adc08-d9ec-4b34-b934-96c16d9185f2")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorOutsideProcessAreaToday(string Id)
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;


			var GroupName = "";
			var _oopa = _systemHcproRepository.SystemHcproProcessPlantOperatorsOutsideProcessAreaToday();

			if (!string.IsNullOrEmpty(Id))
			{
				_oopa = _oopa.Where(o => o.OperatorGroupDescription.Equals(Id, StringComparison.OrdinalIgnoreCase)).ToList();
				GroupName = Id;
			}
			
			ViewBag.Sf = _oopa;
			ViewBag.GroupName = GroupName;

			return View();

		}

		//<summary>
		//HU07 - Personas dentro del área de proceso en el turno actual
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("53e4f690-ebd8-45dd-ab4f-4bb253055c7e/{Id?}")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorInsideProcessAreaToday(string Id)
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			SystemHcproModel obj = new();
			List<VQSystemHcproProcessPlantOperatorsInsideProcessAreaToday> _oipa = new();
			ViewBag.GroupName = "";
			if (string.IsNullOrEmpty(Id))
			{
				_oipa = obj.VQspSystemHcproProcessPlantOperatorsInsideProcessAreaToday();
			}
			else
			{
				_oipa = obj.VQspSystemHcproProcessPlantOperatorsInsideProcessAreaTodayByOperatorGroup(Id);
				ViewBag.GroupName = Id;
			}

			ViewBag.Sf = _oipa;

			return View();

		}

		//<summary>
		//HU04 - Personas en el exterior en el turno actual
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("84af6c43-a232-4f18-b416-6c947cdfb560")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorAbroadToday()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			SystemHcproModel obj = new();
			List<ProcessPlantOperatorAbroadToday> _ppoat = new();
			_ppoat = obj.VQspSystemHcproProcessPlantOperatorsAbroadToday();
			ViewBag.Sf = null;
			if (_ppoat.Count > 0)
			{
				ViewBag.Sf = _ppoat;
			}

			return View();

		}

		//<summary>
		//HU05 - Personas que no han iniciado el turno en el día actual
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("9a3ce4d6-3ee1-4083-9293-1862fd75fb05")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorNoStartedDayToday()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			SystemHcproModel obj = new();
			List<ProcessPlantOperatorNoStartedDayToday> _pponsdt = new();
			_pponsdt = obj.VQspSystemHcproProcessPlantOperatorsNoStartedDayToday();

			ViewBag.Sf = null;
			if (_pponsdt.Count > 0)
			{
				ViewBag.Sf = _pponsdt;
			}

			return View();

		}

		//<summary>
		//H11 - Eventos de salida de porteria
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("4b2c8e54-720b-40ca-ae4a-a87a629a4e70")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorsGoalExitEvents()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;



			return View();

		}

		//<summary>
		//H11.1 - Eventos de salida de porteria
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("e4f847a0-270c-4b62-8f63-ce7ff5b94be1")]
		public string HcproAdminMonitorProcessPlantOperatorsGoalExitEventsConfig(string jsonEstandar)
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			try
			{
				var user = HttpContext.User;
				UserAD = UserService.GetUserDataAsync(user);
				ViewBag.User = UserAD;


				dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

				var objM = new SystemHcproModel();
				DateTime diaActual = DateNow;
				List<ProccessPlantOperatorsGoalExitEvents> _ppogee = new();
				_ppogee = objM.VQspSystemHcproProcessPlantOperatorsGoalExitEvents($"{dynData.from}", $"{dynData.to}");

				foreach (ProccessPlantOperatorsGoalExitEvents item in _ppogee)
				{
					//item.DateOutFormatted =  //DateTime.ParseExact(item.DateOut.ToString(), "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
				}

				if (_ppogee.Count > 0)
				{
					respuesta.datos = JsonSerializer.Serialize(_ppogee);
					respuesta.estado = "ok";
					respuesta.msg = "Datos Encontrados";
				}
				else
				{
					respuesta.msg = "No encontramos datos";
				}


			}
			catch (Exception e)
			{
				Console.WriteLine($"Excepción : {e.Message} ");
				Console.WriteLine($"Excepción : {e.StackTrace} ");

			}


			return (string)JsonSerializer.Serialize(respuesta);

		}

		//<summary>
		//H12- Eventos de salida de pediluvio
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("fd7d232d-3916-40b2-8e1a-3025d1a837d5")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorsPediluvioExitEvents()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return View();

		}

		//<summary>
		//H12.1- Eventos de salida de pediluvio
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("a0e6ad93-3706-4504-b81e-5cdb8f76b8a1")]
		public string HcproAdminMonitorProcessPlantOperatorsPediluvioExitEventsConfig(string jsonEstandar)
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			try
			{

				dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

				var objM = new SystemHcproModel();
				DateTime diaActual = DateNow;
				List<ProccessPlantOperatorsPediluvioExitEvents> _ppopee = new();
				_ppopee = objM.VQspSystemHcproProcessPlantOperatorsPediluvioExitEvents($"{dynData.from}", $"{dynData.to}");

				if (_ppopee.Count > 0)
				{

					respuesta.datos = JsonSerializer.Serialize(_ppopee);
					respuesta.estado = "ok";
					respuesta.msg = "Datos Encontrados";

				}
				else
				{

					respuesta.msg = "No encontramos datos";

				}

			}
			catch (Exception e)
			{
				Console.WriteLine($"Excepción : {e.Message} ");
				Console.WriteLine($"Excepción : {e.StackTrace} ");
			}


			return (string)JsonSerializer.Serialize(respuesta);

		}



		// <summary>
		// H13- Tiempo de entrada de operarios
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("1f7e2143-ce44-48d8-870b-5ff526837e79")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorEntryTimes()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			ViewBag.User = UserAD;

			return View();

		}

		// <summary>
		// H13.1- Tiempo de entrada de operarios
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("4e190c57-1abe-487f-ba4c-e100a52c7de6")]
		public string HcproAdminMonitorProcessPlantOperatorEntryTimesConfig(string jsonEstandar)
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			try
			{

				dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

				var objM = new SystemHcproModel();
				DateTime diaActual = DateNow;
				List<ProccessPlantOperatorsEntryTimes> _ppoet = new();
				_ppoet = objM.VQspSystemHcproProcessPlantOperatorsEntryTimes($"{dynData.from}", $"{dynData.to}");

				respuesta.estado = "ok";
				respuesta.msg = "Datos Encontrados";

				respuesta.datos = JsonSerializer.Serialize(_ppoet);

			}
			catch (Exception e)
			{
				Console.WriteLine($"Excepción : {e.Message} ");
				Console.WriteLine($"Excepción : {e.StackTrace} ");

			}

			return (string)JsonSerializer.Serialize(respuesta);

		}

		// <summary>
		// H14- Ausencias
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("be3b0111-5902-43b8-9202-f23113525db7")]
		public IActionResult HcproAdminMonitorProcessPlantOperatorTimeOff()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return View();

		}

		// <summary>
		// H14.1- Ausencias
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("a5bd33f0-8fff-41d4-a313-5bb58f274943")]
		public string HcproAdminMonitorProcessPlantOperatorTimeOffConfig(string jsonEstandar)
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			try
			{

				dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

				var objM = new SystemHcproModel();
				DateTime diaActual = DateNow;
				List<ProcessPlantOperatorTimeOff> _ppostoto = new();
				_ppostoto = objM.VQspSystemHcproProcessPlantOperatorsTimeOff($"{dynData.from}", $"{dynData.to}");

				respuesta.estado = "ok";
				respuesta.msg = "Datos Encontrados";

				respuesta.datos = JsonSerializer.Serialize(_ppostoto);

			}
			catch (Exception e)
			{
				Console.WriteLine($"Excepción : {e.Message} ");
				Console.WriteLine($"Excepción : {e.StackTrace} ");
			}

			return (string)JsonSerializer.Serialize(respuesta);

		}

		// <summary>
		// H08 - Grafico con dotación de personas por grupo
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("e445a637-c19b-49f1-b439-804fef649b14")]
		public IActionResult HcproProccessPlantOperatorsDashboardWithStaffing()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return View();

		}

		// <summary>
		// H08.1 - Grafico con dotación de personas por grupo
		// </summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("ad5b6eff-ce0c-4060-b68a-2f16b8ff14b0")]
		public string HcproProccessPlantOperatorsDashboardWithStaffingConfig(string jsonEstandar)
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			try
			{

				dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

				var objM = new SystemHcproModel();
				DateTime diaActual = DateNow;
				List<ProccessPlantOperatorsDashboardWithStaffing> _ppodws = new();
				_ppodws = objM.VQspSystemHcproProccessPlantOperatorsDashboardWithStaffing($"{dynData.from}", $"{dynData.to}");

				respuesta.estado = "ok";
				respuesta.msg = "Datos Encontrados";

				respuesta.datos = JsonSerializer.Serialize(_ppodws);

			}
			catch (Exception e)
			{
				Console.WriteLine($"Excepción : {e.Message} ");
				Console.WriteLine($"Excepción : {e.StackTrace} ");
			}

			return (string)JsonSerializer.Serialize(respuesta);

		}



		#region API0






		/**
		*
		**
		**
		**
		** PARA RECARGA DIARIA
		**
		**
		**
		*/

		// MARCAS DE TORNIQUETES BIOSTAR 
		//<summary>
		//H17 - Obtener marcas del turno actual por concepto de torniquetes Biostar
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("ef81eacc-f094-4da1-96c2-be985708c45c")]
		public async Task<string> SystemHcproProcessPlantOperatorPunchBioStarTodayAdd()
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";


			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;



			DateTime startDate = DateTime.Now; //new DateTime(DateTime.Now.Year, 2, 25); // Start from February 1st of current year
			var WithDv = false;

			await SystemHcproApiBsInsertaMarcas(startDate, WithDv);


			respuesta.estado = "ok";
			respuesta.msg = "Datos Encontrados";



			return (string)JsonSerializer.Serialize(respuesta);

		}


		// MARCAS DE ASISTENCIA GEOVICTORIA
		//<summary>
		//H18 - Obtener marcas por asistencia API geovictoria (turno actual)
		//</summary>
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("c0a42c7e-5c18-43e1-b919-b15b1b280631")]
		public async Task<string> SystemHcproProcessPlantOperatorsGeoVictoriaPunchTodayAdd()
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			await SystemHcproApiGvPunchs();


			/**
			*
			* comentado para medir rendimiento
			*

			// carga de operarios del día
			var objM = new SystemHcproModel();
			List<ProcessPlantOperatorShifts> _ppo = new();
			_ppo = objM.VQspSystemHcproProcessPlantOperatorsShiftsToday();

			

			if (_ppo.Count > 0)
			{


				DateTime startDate = DateTime.Today;
				DateTime endDate = DateTime.Now;

				Console.WriteLine($" Periodo {startDate.ToString("yyyyMMddHHmmss")} - {endDate.ToString("yyyyMMddHHmmss")}");

				int tamanioPartes = 190;
				int totalPartes = (int)Math.Ceiling((double)_ppo.Count / tamanioPartes);

				var partes = Enumerable.Range(0, totalPartes).Select(i => _ppo.Skip(i * tamanioPartes).Take(tamanioPartes).ToList()).ToList();

				// DataTable para almacenar las marcas de asistencia
				var dataTable = new DataTable();
				dataTable.Columns.Add("PunchType");
				dataTable.Columns.Add("PunchOrigin");
				dataTable.Columns.Add("PunchDate");
				dataTable.Columns.Add("PunchUploadDate");
				dataTable.Columns.Add("PunchShiftPunchType");
				dataTable.Columns.Add("PunchBoxSn");
				dataTable.Columns.Add("PunchChecsum");
				dataTable.Columns.Add("OperatorIdentifier");
				dataTable.Columns.Add("OperatorGroupDescription");


				#region consumo de api

				var contador = 0;

				while (contador < partes.Count)
				{

					var identificadores = string.Join(',', partes[contador].Select(x => x.OperatorIdentifier));

					// Consumo de api

					dynamic payload = new ExpandoObject();

					payload.StartDate = $"{startDate.ToString("yyyyMMddHHmmss")}";
					payload.EndDate = $"{endDate.ToString("yyyyMMddHHmmss")}";
					payload.UserIds = $"{identificadores}";


					HttpClient httpClient = new();

					string authValue = $"{SystemHcproConfigController.HcproUserGVApi.token}";

					httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authValue);


					string payloadjson = JsonSerializer.Serialize(payload);

					StringContent sc = new(payloadjson, Encoding.UTF8, "application/json");

					HttpResponseMessage httpResponse = await httpClient.PostAsync($"{SystemHcproConfigController.HcproUserGVApi.endpoint}Punch/ListByUsersDates", sc);

					if (httpResponse.IsSuccessStatusCode == true)
					{
						string httpResponseBody = await httpResponse.Content.ReadAsStringAsync();

						List<Punch> dynData = JsonSerializer.Deserialize<List<Punch>>(httpResponseBody);

						Console.WriteLine($"Cantidad de marcas {dynData.Count}");

						var updatedPunches = dynData.Select(p =>
						{
							if (p.Type == "Ingreso")
							{
								p.Type = "Entrada";
							}
							return p;
						}).ToList();


						var ContadorUsuarios = 0;

						while (ContadorUsuarios < updatedPunches.Count)
						{
							Punch oo = updatedPunches[ContadorUsuarios];

							var PunchType = oo.Type;

							Console.WriteLine($"Usuario {ContadorUsuarios} {oo.UserIdentifier} {PunchType}");

							if (PunchType == "Entrada" || PunchType == "Salida")
							{

								string dinicio = oo.Date;
								string uploadDate = oo.UploadDate;

								string ianio = dinicio[..4];
								string imes = dinicio[4..6];
								string idia = dinicio[6..8];
								string ih = dinicio[8..10];
								string im = dinicio[10..12];


								DateTime PunchDate = new DateTime(int.Parse(ianio), int.Parse(imes), int.Parse(idia), int.Parse(ih), int.Parse(im), 0);
								var PunchOrigin = oo.Origin;
								var PunchBoxSn = oo.BoxSn;
								var PunchCheckSum = oo.Checksum;

								var GroupDescription = oo.GroupDescription == null ? "" : oo.GroupDescription;

								var dataRow2 = dataTable.NewRow();

								dataRow2[0] = PunchType;
								dataRow2[1] = PunchOrigin;
								dataRow2[2] = PunchDate;

								if (uploadDate.Length == 0)
								{
									dataRow2[3] = PunchDate;
								}
								else
								{
									string uanio = dinicio[..4];
									string umes = dinicio[4..6];
									string udia = dinicio[6..8];
									string uh = dinicio[8..10];
									string um = dinicio[10..12];
									DateTime PunchUploadDate = new DateTime(int.Parse(uanio), int.Parse(umes), int.Parse(udia), int.Parse(uh), int.Parse(um), 0);
									dataRow2[3] = PunchUploadDate;
								}

								dataRow2[4] = PunchType;
								dataRow2[5] = PunchBoxSn;
								dataRow2[6] = PunchCheckSum;
								dataRow2[7] = oo.UserIdentifier;
								dataRow2[8] = GroupDescription;
								dataTable.Rows.Add(dataRow2);

							}
							ContadorUsuarios++;
						}



						if (dataTable.Rows.Count > 0)
						{
							_systemHcproRepository.VQBulkSystemHcProOperatorShiftPunchGVImportUpload(dataTable);
							dataTable.Clear();
						}

					}

					contador++;
					await Task.Delay(2000);
				}

				#endregion


			}
				
			*/

			respuesta.msg = "Datos encontrados";
			respuesta.estado = "ok";

			return (string)JsonSerializer.Serialize(respuesta);

		}


		#endregion

		//
		// refactorización de código
		//
		#region "Operarios"
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("dd37c5ff-a5f5-4007-9a4b-10794848519e")]
		public IActionResult HcproAdminMonitorProcessPlantOperator()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			var Operadores = _systemHcproRepository.SystemHcproOperatorsList();
			//Console.WriteLine($"Operadores : {Operadores.Count}");
			ViewBag.Operators = Operadores;

			return View();

		}

		#endregion


		#region Configuraciones Avanzadas


		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpGet("72c76e6b-f344-4672-a86a-76489a37e6c0")]
		public IActionResult HcproAdminPanel()
		{

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return View();

		}

		#region "GEOVICTORIA"



		// api geovictoria - Obtener marcas de asistencia
		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("854ab394-3751-44e2-a3eb-bdf108811d46")]
		public async Task<string> SystemHcproApiGvPunchs()
		{

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			//
			// Todos los usuarios activos
			//

			var Operadores = _systemHcproRepository.SystemHcproOperatorsList();


			if (Operadores.Count > 0)
			{

				Console.WriteLine($"Cantidad de operadores {Operadores.Count}");

				DateTime startDate = DateTime.Now;

				int tamanioPartes = 190;
				int totalPartes = (int)Math.Ceiling((double)Operadores.Count / tamanioPartes);

				var partes = Enumerable.Range(0, totalPartes).Select(i => Operadores.Skip(i * tamanioPartes).Take(tamanioPartes).ToList()).ToList();

				//
				// Punchs
				//
				var dataTable = new DataTable();
				dataTable.Columns.Add("PunchType");
				dataTable.Columns.Add("PunchOrigin");
				dataTable.Columns.Add("PunchDate");
				dataTable.Columns.Add("PunchUploadDate");
				dataTable.Columns.Add("PunchShiftPunchType");
				dataTable.Columns.Add("PunchBoxSn");
				dataTable.Columns.Add("PunchChecsum");
				dataTable.Columns.Add("OperatorIdentifier");
				dataTable.Columns.Add("OperatorGroupDescription");

				#region consumo de api

				var contador = 0;

				while (contador < partes.Count)
				{

					var identificadores = string.Join(',', partes[contador].Select(x => x.Identifier));

					// Consumo de api

					dynamic payload = new ExpandoObject();


					payload.StartDate = $"{startDate.ToString("yyyyMMdd")}000000";
					payload.EndDate = $"{startDate.ToString("yyyyMMdd")}235959";

					payload.UserIds = $"{identificadores}";


					HttpClient httpClient = new();

					string authValue = $"{SystemHcproConfigController.HcproUserGVApi.token}";

					httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authValue);


					string payloadjson = JsonSerializer.Serialize(payload);

					StringContent sc = new(payloadjson, Encoding.UTF8, "application/json");

					HttpResponseMessage httpResponse = await httpClient.PostAsync($"{SystemHcproConfigController.HcproUserGVApi.endpoint}Punch/ListByUsersDates", sc);

					if (httpResponse.IsSuccessStatusCode == true)
					{
						string httpResponseBody = await httpResponse.Content.ReadAsStringAsync();

						List<Punch> dynData = JsonSerializer.Deserialize<List<Punch>>(httpResponseBody);

						var updatedPunches = dynData.Select(p =>
						{
							if (p.Type == "Ingreso")
							{
								p.Type = "Entrada";
							}
							return p;
						}).ToList();


						var ContadorUsuarios = 0;

						while (ContadorUsuarios < updatedPunches.Count)
						{
							Punch oo = updatedPunches[ContadorUsuarios];

							var PunchType = oo.Type;

							if (PunchType == "Entrada" || PunchType == "Salida")
							{

								string dinicio = oo.Date;
								string uploadDate = oo.UploadDate;

								string ianio = dinicio[..4];
								string imes = dinicio[4..6];
								string idia = dinicio[6..8];
								string ih = dinicio[8..10];
								string im = dinicio[10..12];


								DateTime PunchDate = new DateTime(int.Parse(ianio), int.Parse(imes), int.Parse(idia), int.Parse(ih), int.Parse(im), 0);
								var PunchOrigin = oo.Origin;
								var PunchBoxSn = oo.BoxSn;
								var PunchCheckSum = oo.Checksum;

								var GroupDescription = oo.GroupDescription == null ? "" : oo.GroupDescription;

								var dataRow2 = dataTable.NewRow();

								dataRow2[0] = PunchType;
								dataRow2[1] = PunchOrigin;
								dataRow2[2] = PunchDate;

								if (uploadDate.Length == 0)
								{
									dataRow2[3] = PunchDate;
								}
								else
								{
									string uanio = dinicio[..4];
									string umes = dinicio[4..6];
									string udia = dinicio[6..8];
									string uh = dinicio[8..10];
									string um = dinicio[10..12];
									DateTime PunchUploadDate = new DateTime(int.Parse(uanio), int.Parse(umes), int.Parse(udia), int.Parse(uh), int.Parse(um), 0);
									dataRow2[3] = PunchUploadDate;
								}

								dataRow2[4] = PunchType;
								dataRow2[5] = PunchBoxSn;
								dataRow2[6] = PunchCheckSum;
								dataRow2[7] = oo.UserIdentifier;
								dataRow2[8] = GroupDescription;
								dataTable.Rows.Add(dataRow2);

							}

							ContadorUsuarios++;

						}

						if (dataTable.Rows.Count > 0)
						{
							_systemHcproRepository.VQBulkSystemHcProOperatorShiftPunchGVImportUpload(dataTable);
							dataTable.Clear();
						}

					}

					contador++;
					await Task.Delay(2000);

				}

				#endregion

				respuesta.msg = "Datos encontrados";
				respuesta.estado = "ok";

			}

			return (string)JsonSerializer.Serialize(respuesta);

		}



		#endregion

		#endregion

		#region "CONSUMO DE API"


		private async Task<string> SystemHcproApiBsInsertaMarcas(DateTime findDate, Boolean isWithDv = false)
		{


			if (findDate == DateTime.MinValue || findDate == DateTime.MaxValue)
			{
				findDate = DateTime.Now;
			}


			Console.WriteLine($"*******************************************************");
			var InicioDeProceso = DateTime.Now;

			Console.WriteLine($"Inicio {InicioDeProceso.ToString("yyyy-MM-dd HH:mm:ss")}");
			Console.WriteLine($"Fecha de búsqueda {findDate.ToString("yyyy-MM-dd")}");

			Console.WriteLine($"Obteniendo operadores {(isWithDv ? "con" : "sin")} dígito verificador");

			//	carga de operarios del día
			//	var objM = new SystemHcproModel();
			//	List<ProcessPlantOperatorShifts> _ppos = new();
			//	_ppos = objM.VQspSystemHcproProcessPlantOperatorsShiftsToday();


			//
			// Todos los usuarios activos
			//
			var Operadores = _systemHcproRepository.SystemHcproOperatorsList();

			Console.WriteLine($"Cantidad de operadores {Operadores.Count}");

			if (Operadores.Count > 0)
			{

				int tamanioPartes = 190;
				int totalPartes = (int)Math.Ceiling((double)Operadores.Count / tamanioPartes);

				var partes = Enumerable.Range(0, totalPartes).Select(i => Operadores.Skip(i * tamanioPartes).Take(tamanioPartes).ToList()).ToList();

				Console.WriteLine($"Cantidad de partes {partes.Count} de {tamanioPartes} cada una");

				// punchs
				var dataTable = new DataTable();
				dataTable.Columns.Add("DeviceId");
				dataTable.Columns.Add("DeviceName");
				dataTable.Columns.Add("DateTime");
				dataTable.Columns.Add("ServerDateTime");
				dataTable.Columns.Add("OperatorIdentifier");


				#region consumo de api

				var contador = 0;
				DateTime InicioConsumoApi = DateTime.Now;
				Console.WriteLine($"Inicio de consumo de API {InicioConsumoApi.ToString("yyyy-MM-dd HH:mm:ss")}");

				while (contador < partes.Count)
				{

					DateTime InicioIteracion = DateTime.Now;
					Console.WriteLine($"Inicio de iteración {InicioIteracion.ToString("yyyy-MM-dd HH:mm:ss")} parte {contador}");

					HttpClient LocalHttpClient = new();

					StringContent sc = new(JsonSerializer.Serialize(SystemHcproConfigController.HcproUserBSApi), Encoding.UTF8, "application/json");

					HttpResponseMessage httpResponse = await LocalHttpClient.PostAsync($"{SystemHcproConfigController.HcproUserBSApi.endpoint}login", sc);

					if (httpResponse.IsSuccessStatusCode)
					{

						MemoryStream responseMemoryStream = new MemoryStream();
						StreamWriter sw = new StreamWriter(responseMemoryStream);
						sw.Write(httpResponse.ToString());
						sw.Flush();

						bool isSessionIDContained = httpResponse.Headers.Contains("Set-Cookie");

						if (isSessionIDContained)
						{
							IEnumerable<string> sessionEnum = httpResponse.Headers.GetValues("Set-Cookie");

							foreach (string element in sessionEnum)
							{

								string[] strCookieArr = element.Split(new string[] { "bs-cloud-session-id=" }, StringSplitOptions.None);
								string[] strCookieArr2 = strCookieArr[1].Split(new string[] { ";" }, StringSplitOptions.None);


								//  Obtener marcas 

								CookieContainer cookieContainer = new();

								HttpClientHandler handler = new()
								{
									CookieContainer = cookieContainer
								};

								HttpClient client = new(handler);

								cookieContainer.Add(new Uri($"{SystemHcproConfigController.HcproUserBSApi.endpoint}"), new Cookie("bs-cloud-session-id", strCookieArr2[0]));


								// payload

								string[] date_time = [$"{findDate.ToString("yyyy-MM-dd")}T00:00:00.00Z", $"{findDate.ToString("yyyy-MM-dd")}T23:59:59.00Z"];
								Console.WriteLine($"rango {date_time[0]} - {date_time[1]}");
								dynamic payload = new ExpandoObject();
								string[] type_code = ["4867"];

								payload.user_id = isWithDv ? partes[contador].Select(x => x.Identifier).ToArray() : partes[contador].Select(x => x.Identifier[..^1]).ToArray();

								payload.limit = 20000;
								payload.offset = 0;
								payload.event_type_code = type_code.ToArray();
								payload.datetime = date_time.ToArray();

								string payloadsend = JsonSerializer.Serialize(payload);


								StringContent sc2 = new(payloadsend, Encoding.UTF8, "application/json");
								HttpResponseMessage httpResponse2 = await client.PostAsync($"{SystemHcproConfigController.HcproUserBSApi.endpoint}monitoring/event_log/search_more", sc2);

								if (httpResponse2.IsSuccessStatusCode)
								{

									string httpResponseBody2 = await httpResponse2.Content.ReadAsStringAsync();

									RootBioStar dynData = JsonSerializer.Deserialize<RootBioStar>(httpResponseBody2);

									Console.WriteLine($"Cantidad de marcas encontradas {dynData.records.Count()}");

									if (dynData.records.Count() > 0)
									{

										foreach (RecordBioStar oo in dynData.records)
										{

											DateTime fechaMarca = DateTime.Parse(oo.datetime);
											DateTime fechaMarcaUTC = fechaMarca.ToUniversalTime();
											DateTime fechaMarcaChile = TimeZoneInfo.ConvertTimeFromUtc(fechaMarcaUTC, timeZone);

											var dataRow = dataTable.NewRow();
											dataRow[0] = oo.device.id;
											dataRow[1] = oo.device.name;
											dataRow[2] = fechaMarcaChile;
											dataRow[3] = oo.server_datetime.Replace("T", " ").Replace(".00Z", "");

											var matchingIdentifier = isWithDv ? partes[contador].FirstOrDefault(x => x.Identifier == oo.user.user_id)?.Identifier : partes[contador].FirstOrDefault(x => x.Identifier[..^1] == oo.user.user_id)?.Identifier;

											dataRow[4] = matchingIdentifier;
											dataTable.Rows.Add(dataRow);

										}

										if (dataTable.Rows.Count > 0)
										{
											_systemHcproRepository.VQBulkSystemHcProOperatorPunchBioStarImportUpload(dataTable);
											Console.WriteLine($"Marcas importadas {dataTable.Rows.Count}");
											dataTable.Clear();
										}

									}

								}

							}

						}

					}

					DateTime TerminoIteracion = DateTime.Now;
					Console.WriteLine($"Término de iteración {TerminoIteracion.ToString("yyyy-MM-dd HH:mm:ss")}  parte {contador}");

					contador++;
					await Task.Delay(5000);

				}

				DateTime TerminoConsumoApi = DateTime.Now;
				Console.WriteLine($"Término de consumo de API {TerminoConsumoApi.ToString("yyyy-MM-dd HH:mm:ss")}");

				#endregion

			}

			return "ok";


		}

		private async Task<string> SystemHcproApiGvInsertaTurnos(DateTime findDate)
		{

			if (findDate == DateTime.MinValue || findDate == DateTime.MaxValue)
			{
				findDate = DateTime.Now;
			}


			Console.WriteLine($"*******************************************************");
			var InicioDeProceso = DateTime.Now;

			Console.WriteLine($"Inicio {InicioDeProceso.ToString("yyyy-MM-dd HH:mm:ss")}");
			Console.WriteLine($"Fecha de búsqueda {findDate.ToString("yyyy-MM-dd")}");
			Console.WriteLine($"Obteniendo operadores");


			//
			// Todos los usuarios activos
			//

			var Operadores = _systemHcproRepository.SystemHcproOperatorsList();

			Console.WriteLine($"Cantidad de operadores {Operadores.Count}");


			if (Operadores.Count > 0)
			{

				int tamanioPartes = 190;
				int totalPartes = (int)Math.Ceiling((double)Operadores.Count / tamanioPartes);

				var partes = Enumerable.Range(0, totalPartes).Select(i => Operadores.Skip(i * tamanioPartes).Take(tamanioPartes).ToList()).ToList();

				// shifts
				var dataTable = new DataTable();
				dataTable.Columns.Add("ShiftId");
				dataTable.Columns.Add("ShiftDisplay");
				dataTable.Columns.Add("Begins");
				dataTable.Columns.Add("Ends");
				dataTable.Columns.Add("OperatorIdentifier");
				dataTable.Columns.Add("OperatorGroupDescription");

				//timeoff
				var dataTableTimeOff = new DataTable();
				dataTableTimeOff.Columns.Add("ShiftId");
				dataTableTimeOff.Columns.Add("ShiftDisplay");
				dataTableTimeOff.Columns.Add("Begins");
				dataTableTimeOff.Columns.Add("Ends");
				dataTableTimeOff.Columns.Add("OperatorIdentifier");
				dataTableTimeOff.Columns.Add("OperatorGroupDescription");
				dataTableTimeOff.Columns.Add("TimeOffDescription");


				Console.WriteLine($"Cantidad de partes {partes.Count}");


				#region consumo de api

				var contador = 0;

				while (contador < partes.Count)
				{

					var identificadores = string.Join(',', partes[contador].Select(x => x.Identifier));

					// Consumo de api

					dynamic payload = new ExpandoObject();

					payload.StartDate = $"{findDate.ToString("yyyyMMddHHmmss")}";
					payload.EndDate = $"{findDate.ToString("yyyyMMddHHmmss")}";
					payload.UserIds = $"{identificadores}";


					HttpClient httpClientLocal = new();

					string authValue = $"{SystemHcproConfigController.HcproUserGVApi.token}";

					httpClientLocal.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authValue);


					string payloadjson = JsonSerializer.Serialize(payload);

					StringContent sc = new(payloadjson, Encoding.UTF8, "application/json");

					HttpResponseMessage httpResponse = await httpClientLocal.PostAsync($"{SystemHcproConfigController.HcproUserGVApi.endpoint}AttendanceBook", sc);

					if (httpResponse.IsSuccessStatusCode)
					{
						string httpResponseBody = await httpResponse.Content.ReadAsStringAsync();

						RootGV dynData = JsonSerializer.Deserialize<RootGV>(httpResponseBody);

						var ContadorUsuarios = 0;

						while (ContadorUsuarios < dynData.Users.Count)
						{
							User oo = dynData.Users[ContadorUsuarios];

							if (oo.PlannedInterval.Count > 0)
							{
								// Planificación
								foreach (PlannedInterval pi in oo.PlannedInterval)
								{
									// Turnos
									foreach (Shift sh in pi.Shifts)
									{

										string dinicio = sh.Begins;
										string hinicio = sh.StartTime;

										string ianio = dinicio[..4];
										string imes = dinicio[4..6];
										string idia = dinicio[6..8];
										string ih = hinicio[..2];
										string im = hinicio.Substring(3, 2);

										DateTime inicio = new DateTime(int.Parse(ianio), int.Parse(imes), int.Parse(idia), int.Parse(ih), int.Parse(im), 0);

										string dfin = sh.Ends;
										string hfin = sh.ExitTime;
										string fanio = dfin[..4];
										string fmes = dfin[4..6];
										string fdia = dfin[6..8];
										string fh = hfin[..2];
										string fm = hfin.Substring(3, 2);

										DateTime fin = new DateTime(int.Parse(fanio), int.Parse(fmes), int.Parse(fdia), int.Parse(fh), int.Parse(fm), 0);

										var ShiftId = sh.Id;
										var ShiftDisplay = sh.ShiftDisplay;
										var ShiftBegins = inicio;
										var ShiftEnds = fin;
										var ShiftOperatorIdentifier = oo.Identifier;
										var ShiftOperatorGroupDescription = oo.GroupDescription ?? "";

										if (ShiftId != "EhKM7eLolc9WkWAmVCjZcw") // Turno de descanso
										{
											// Turno
											var dataRow = dataTable.NewRow();
											dataRow[0] = ShiftId;
											dataRow[1] = ShiftDisplay;
											dataRow[2] = ShiftBegins;
											dataRow[3] = ShiftEnds;
											dataRow[4] = ShiftOperatorIdentifier;
											dataRow[5] = ShiftOperatorGroupDescription;
											dataTable.Rows.Add(dataRow);

											// TimeOff
											if (pi.TimeOffs.Count > 0)
											{
												var dataRowTimeOff = dataTableTimeOff.NewRow();
												dataRowTimeOff[0] = ShiftId;
												dataRowTimeOff[1] = ShiftDisplay;
												dataRowTimeOff[2] = ShiftBegins;
												dataRowTimeOff[3] = ShiftEnds;
												dataRowTimeOff[4] = ShiftOperatorIdentifier;
												dataRowTimeOff[5] = ShiftOperatorGroupDescription;
												dataRowTimeOff[6] = pi.TimeOffs[0].TimeOffTypeDescription;
												dataTableTimeOff.Rows.Add(dataRowTimeOff);
											}


										}
									}
								}
							}
							ContadorUsuarios++;
						}
					}

					// Turnos
					if (dataTable.Rows.Count > 0)
					{
						_systemHcproRepository.VQBulkSystemHcProOperatorShiftImportUpload(dataTable);
						Console.WriteLine($"Turnos importados {dataTable.Rows.Count}");
						dataTable.Clear();
					}

					// TimeOff
					if (dataTableTimeOff.Rows.Count > 0)
					{
						_systemHcproRepository.VQBulkSystemHcProOperatorShiftTimeOffImportUpload(dataTableTimeOff);
						Console.WriteLine($"TimeOff importados {dataTableTimeOff.Rows.Count}");
						dataTableTimeOff.Clear();
					}



					DateTime TerminoIteracion = DateTime.Now;
					Console.WriteLine($"Término de iteración {TerminoIteracion.ToString("yyyy-MM-dd HH:mm:ss")}  parte {contador}");

					contador++;
					await Task.Delay(5000);

				}

				#endregion

			}

			return "ok";

		}

		private async Task<string> SystemHcproApiGvInsertaOperarios()
		{

			Console.WriteLine($"*******************************************************");
			var InicioDeProceso = DateTime.Now;

			Console.WriteLine($"Inicio {InicioDeProceso.ToString("yyyy-MM-dd HH:mm:ss")}");
			Console.WriteLine($"Fecha de búsqueda {DateTime.Now.ToString("yyyy-MM-dd")}");
			Console.WriteLine($"Obteniendo operadores");


			HttpClient httpClientLocal = new();

			string authValue = $"{SystemHcproConfigController.HcproUserGVApi.token}";
			httpClientLocal.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authValue);
			HttpResponseMessage httpResponse = await httpClientLocal.PostAsync($"{SystemHcproConfigController.HcproUserGVApi.endpoint}User/ActiveUsers", null);

			if (httpResponse.IsSuccessStatusCode == true)
			{

				string httpResponseBody = await httpResponse.Content.ReadAsStringAsync();
				List<ProcessPlantOperatorDto> dynData = JsonSerializer.Deserialize<List<ProcessPlantOperatorDto>>(httpResponseBody);

				var objPersonasGV = dynData
				.Where(x => x.PositionDescription != null)
				.Where(x =>
				 x.PositionDescription.ToString().StartsWith("Operario Planta de Procesos") ||
				 x.PositionDescription.ToString().StartsWith("Operario de Planta de Procesos") ||
				 x.PositionDescription.ToString().StartsWith("Supervisor de Planta de Procesos") ||
				 x.PositionDescription.ToString().StartsWith("Asistente de Planta")
				).ToList();

				if (objPersonasGV.Count > 0)
				{

					Console.WriteLine($"Cantidad de personas {objPersonasGV.Count}");

					var dataTable = new DataTable();
					dataTable.Columns.Add("Identifier");
					dataTable.Columns.Add("Name");
					dataTable.Columns.Add("LastName");
					dataTable.Columns.Add("PositionId");
					dataTable.Columns.Add("PositionDescription");
					dataTable.Columns.Add("Enabled");
					dataTable.Columns.Add("Supervisor");

					// Recorrer registros
					foreach (ProcessPlantOperatorDto oo in objPersonasGV)
					{
						var supervisor = oo.PositionDescription; // Asumiendo que oo.Supervisor contiene el texto del supervisor
						string cargo;
						string nombreSupervisor;

						if (supervisor.Contains('('))
						{
							var partes = supervisor.Split(['('], 2);
							cargo = partes[0].Trim().ToUpper();
							nombreSupervisor = partes[1].Replace(")", "").Trim().ToUpper();
						}
						else
						{
							cargo = supervisor.Trim().ToUpper();
							nombreSupervisor = string.Empty;
						}

						var dataRow = dataTable.NewRow();
						dataRow[0] = oo.Identifier;
						dataRow[1] = oo.Name.ToUpper();
						dataRow[2] = oo.LastName.ToUpper();
						dataRow[3] = oo.PositionId;
						dataRow[4] = cargo;
						dataRow[5] = oo.Enabled;
						dataRow[6] = nombreSupervisor;
						dataTable.Rows.Add(dataRow);

					}

					// Enviamos a la base  de datos
					if (dataTable.Rows.Count > 0)
					{
						_systemHcproRepository.VQBulkSystemHcProOperatorImportUpload(dataTable);
						Console.WriteLine("Datos encontrados");
					}

				}
				else
				{
					Console.WriteLine("no encontramos operadores en la api");
				}

			}

			return "ok";

		}

		private async Task<string> SystemHcproApiGvInsertaMarcasCasino()
		{

			var Operadores = _systemHcproRepository.SystemHcproOperatorsList();

			Console.WriteLine($"Cantidad de operadores {Operadores.Count}");

			if (Operadores.Count > 0)
			{
				DateTime dateStart = DateTime.Now;

				dynamic marcas = new ExpandoObject();

				marcas.FechaInicio = $"{dateStart.ToString("yyyy-MM-dd")}";
				marcas.FechaFin = $"{dateStart.AddDays(1).ToString("yyyy-MM-dd")}";

				HttpClient httpClientLocal = new();

				string authValue = $"{SystemHcproConfigController.HcproUserGVApiCasino.token}";
				httpClientLocal.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authValue);
				string marcasjson = JsonSerializer.Serialize(marcas);
				StringContent sc = new(marcasjson, Encoding.UTF8, "application/json");
				HttpResponseMessage httpResponse = await httpClientLocal.PostAsync($"{SystemHcproConfigController.HcproUserGVApiCasino.endpoint}", sc);

				if (httpResponse.IsSuccessStatusCode)
				{

					string httpResponseBody = await httpResponse.Content.ReadAsStringAsync();

					List<UserCasinoGV> dynData = JsonSerializer.Deserialize<List<UserCasinoGV>>(httpResponseBody);

					if (dynData.Count > 0)
					{
						var dataTable = new DataTable();

						dataTable.Columns.Add("UserIdentifier");
						dataTable.Columns.Add("UploadDate");
						dataTable.Columns.Add("FoodType");
						dataTable.Columns.Add("BoxSn");

						foreach (UserCasinoGV oo in dynData.Where(d => Operadores.Any(o => o.Identifier == d.UserIdentifier.Replace("-", ""))))
						{
							var dataRow = dataTable.NewRow();

							string fechaTexto = oo.UploadDate;
							string formato = "M/d/yyyy h:mm:ss tt"; // Formato que coincide con el texto
							DateTime fecha = DateTime.ParseExact(fechaTexto, formato, System.Globalization.CultureInfo.InvariantCulture);

							dataRow[0] = oo.UserIdentifier.Replace("-", "");
							dataRow[1] = fecha;
							dataRow[2] = oo.FoodType;
							dataRow[3] = oo.BoxSn;

							dataTable.Rows.Add(dataRow);

						}

						if (dataTable.Rows.Count > 0)
						{
							_systemHcproRepository.VQBulkSystemHcProPunchCasinoImportUpload(dataTable);
							Console.WriteLine($"Marcas de casino importadas {dataTable.Rows.Count}");
							dataTable.Clear();

						}

					}

				}

			}

			return "ok";

		}


		private async Task<string> SystemHcproApiGvInsertaMarcasAsistencia()
		{

			Console.WriteLine($"*******************************************************");
			var InicioDeProceso = DateTime.Now;

			Console.WriteLine($"Inicio {InicioDeProceso.ToString("yyyy-MM-dd HH:mm:ss")}");
			Console.WriteLine($"Obteniendo operadores");

			var Operadores = _systemHcproRepository.SystemHcproOperatorsList();

			Console.WriteLine($"Cantidad de operadores {Operadores.Count}");



			if (Operadores.Count > 0)
			{


				DateTime startDate = DateTime.Now;

				int tamanioPartes = 190;
				int totalPartes = (int)Math.Ceiling((double)Operadores.Count / tamanioPartes);

				var partes = Enumerable.Range(0, totalPartes).Select(i => Operadores.Skip(i * tamanioPartes).Take(tamanioPartes).ToList()).ToList();

				//
				// Punchs
				//
				var dataTable = new DataTable();
				dataTable.Columns.Add("PunchType");
				dataTable.Columns.Add("PunchOrigin");
				dataTable.Columns.Add("PunchDate");
				dataTable.Columns.Add("PunchUploadDate");
				dataTable.Columns.Add("PunchShiftPunchType");
				dataTable.Columns.Add("PunchBoxSn");
				dataTable.Columns.Add("PunchChecsum");
				dataTable.Columns.Add("OperatorIdentifier");
				dataTable.Columns.Add("OperatorGroupDescription");

				Console.WriteLine($"Cantidad de partes {partes.Count}");

				#region consumo de api

				var contador = 0;

				while (contador < partes.Count)
				{

					var identificadores = string.Join(',', partes[contador].Select(x => x.Identifier));

					// Consumo de api

					dynamic payload = new ExpandoObject();


					payload.StartDate = $"{startDate.ToString("yyyyMMdd")}000000";
					payload.EndDate = $"{startDate.ToString("yyyyMMdd")}235959";

					payload.UserIds = $"{identificadores}";


					HttpClient httpClientLocal = new();

					string authValue = $"{SystemHcproConfigController.HcproUserGVApi.token}";

					httpClientLocal.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authValue);


					string payloadjson = JsonSerializer.Serialize(payload);

					StringContent sc = new(payloadjson, Encoding.UTF8, "application/json");

					HttpResponseMessage httpResponse = await httpClientLocal.PostAsync($"{SystemHcproConfigController.HcproUserGVApi.endpoint}Punch/ListByUsersDates", sc);

					if (httpResponse.IsSuccessStatusCode)
					{
						string httpResponseBody = await httpResponse.Content.ReadAsStringAsync();

						List<Punch> dynData = JsonSerializer.Deserialize<List<Punch>>(httpResponseBody);

						var updatedPunches = dynData.Select(p =>
						{
							if (p.Type == "Ingreso")
							{
								p.Type = "Entrada";
							}
							return p;
						}).ToList();


						var ContadorUsuarios = 0;

						while (ContadorUsuarios < updatedPunches.Count)
						{
							Punch oo = updatedPunches[ContadorUsuarios];

							var PunchType = oo.Type;

							if (PunchType == "Entrada" || PunchType == "Salida")
							{

								string dinicio = oo.Date;
								string uploadDate = oo.UploadDate;

								string ianio = dinicio[..4];
								string imes = dinicio[4..6];
								string idia = dinicio[6..8];
								string ih = dinicio[8..10];
								string im = dinicio[10..12];


								DateTime PunchDate = new DateTime(int.Parse(ianio), int.Parse(imes), int.Parse(idia), int.Parse(ih), int.Parse(im), 0);
								var PunchOrigin = oo.Origin;
								var PunchBoxSn = oo.BoxSn;
								var PunchCheckSum = oo.Checksum;

								var GroupDescription = oo.GroupDescription == null ? "" : oo.GroupDescription;

								var dataRow2 = dataTable.NewRow();

								dataRow2[0] = PunchType;
								dataRow2[1] = PunchOrigin;
								dataRow2[2] = PunchDate;

								if (uploadDate.Length == 0)
								{
									dataRow2[3] = PunchDate;
								}
								else
								{
									string uanio = dinicio[..4];
									string umes = dinicio[4..6];
									string udia = dinicio[6..8];
									string uh = dinicio[8..10];
									string um = dinicio[10..12];
									DateTime PunchUploadDate = new DateTime(int.Parse(uanio), int.Parse(umes), int.Parse(udia), int.Parse(uh), int.Parse(um), 0);
									dataRow2[3] = PunchUploadDate;
								}

								dataRow2[4] = PunchType;
								dataRow2[5] = PunchBoxSn;
								dataRow2[6] = PunchCheckSum;
								dataRow2[7] = oo.UserIdentifier;
								dataRow2[8] = GroupDescription;
								dataTable.Rows.Add(dataRow2);

							}

							ContadorUsuarios++;

						}

						if (dataTable.Rows.Count > 0)
						{
							_systemHcproRepository.VQBulkSystemHcProOperatorShiftPunchGVImportUpload(dataTable);
							Console.WriteLine($"Asistencia importada {dataTable.Rows.Count}");
							dataTable.Clear();
						}

					}

					DateTime TerminoIteracion = DateTime.Now;
					Console.WriteLine($"Término de iteración {TerminoIteracion.ToString("yyyy-MM-dd HH:mm:ss")}  parte {contador}");

					contador++;
					await Task.Delay(5000);

				}

				#endregion


			}




			return "ok";


		}


		// api biostar - Obtener marcas biostar operadores con dígito verificador
		[HttpPost("c7d8e9f0-1a2b-3c4d-5e6f-7g8h9i0j1k2l")]
		public async Task<IActionResult> CustomApiEndpointAsyncA([FromHeader(Name = "X-API-Key")] string apiKey, [FromBody] dynamic payload)
		{
			// Validate API key
			if (string.IsNullOrEmpty(apiKey) || apiKey != SystemHcproConfigController.ApiKeyIngestaBioStar)
			{
				return await Task.FromResult(Unauthorized(new { message = "Invalid API key" }));
			}

			try
			{
				// Process the payload asynchronously
				var response = await Task.Run(() => new
				{
					status = "success",
					message = "Request processed successfully",
					data = payload
				});

				DateTime startDate = DateTime.Now; //new DateTime(DateTime.Now.Year, 2, 25); // Start from February 1st of current year
				DateTime endDate = DateTime.Now;    //new DateTime(DateTime.Now.Year, 2, 26); // Until March 1st
				var WithDv = true;

				while (startDate <= endDate)
				{
					await SystemHcproApiBsInsertaMarcas(startDate, WithDv);
					startDate = startDate.AddDays(1);
					await Task.Delay(5000); // Add delay between days to avoid overwhelming the API
				}

				return Ok(response);

			}
			catch (Exception ex)
			{
				return await Task.FromResult(BadRequest(new { message = ex.Message }));
			}

		}

		// api biostar - Obtener marcas biostar operadores sin dígito verificador
		[HttpPost("e11a8bda-9f01-4710-8a2d-8b2e7f0dff3f")]
		public async Task<IActionResult> CustomApiEndpointAsyncB([FromHeader(Name = "X-API-Key")] string apiKey, [FromBody] dynamic payload)
		{
			// Validate API key
			if (string.IsNullOrEmpty(apiKey) || apiKey != SystemHcproConfigController.ApiKeyIngestaBioStar)
			{
				return await Task.FromResult(Unauthorized(new { message = "Invalid API key" }));
			}

			try
			{
				// Process the payload asynchronously
				var response = await Task.Run(() => new
				{
					status = "success",
					message = "Request processed successfully",
					data = payload
				});

				DateTime startDate = DateTime.Now;   // new DateTime(DateTime.Now.Year, 2, 25); // Start from February 1st of current year
				DateTime endDate = DateTime.Now;     // new DateTime(DateTime.Now.Year, 2, 26); // Until March 1st
				var WithDv = false;

				while (startDate <= endDate)
				{
					await SystemHcproApiBsInsertaMarcas(startDate, WithDv);
					startDate = startDate.AddDays(1);
					await Task.Delay(5000); // Add delay between days to avoid overwhelming the API
				}

				return Ok(response);

			}
			catch (Exception ex)
			{
				return await Task.FromResult(BadRequest(new { message = ex.Message }));
			}

		}

		// api geovictoria - Obtener operarios
		[HttpPost("9691bd0c-93ea-4045-9ff5-080c6e594667")]
		public async Task<IActionResult> CustomApiEndpointAsyncC([FromHeader(Name = "X-API-Key")] string apiKey, [FromBody] dynamic payload)
		{
			// Validate API key
			if (string.IsNullOrEmpty(apiKey) || apiKey != SystemHcproConfigController.ApiKeyIngestaBioStar)
			{
				return await Task.FromResult(Unauthorized(new { message = "Invalid API key" }));
			}

			try
			{
				// Process the payload asynchronously
				var response = await Task.Run(() => new
				{
					status = "success",
					message = "Request processed successfully",
					data = payload
				});

				await SystemHcproApiGvInsertaOperarios();

				return Ok(response);

			}
			catch (Exception ex)
			{
				return await Task.FromResult(BadRequest(new { message = ex.Message }));
			}

		}

		// api geovictoria - Obtener turnos de operadores
		[HttpPost("9f8c0b44-c9f5-4eab-8883-d450a35ac505")]
		public async Task<IActionResult> CustomApiEndpointAsyncD([FromHeader(Name = "X-API-Key")] string apiKey, [FromBody] dynamic payload)
		{
			// Validate API key
			if (string.IsNullOrEmpty(apiKey) || apiKey != SystemHcproConfigController.ApiKeyIngestaBioStar)
			{
				return await Task.FromResult(Unauthorized(new { message = "Invalid API key" }));
			}

			try
			{
				// Process the payload asynchronously
				var response = await Task.Run(() => new
				{
					status = "success",
					message = "Request processed successfully",
					data = payload
				});

				DateTime startDate = new DateTime(2025,3,31); // DateTime.Now;

				await SystemHcproApiGvInsertaTurnos(startDate);

				return Ok(response);

			}
			catch (Exception ex)
			{
				return await Task.FromResult(BadRequest(new { message = ex.Message }));
			}

		}

		// api geovictoria - Obtener marcas de casino de operadores
		[HttpPost("5d60a08c-7f60-4c97-9604-297a8289a5f6")]
		public async Task<IActionResult> CustomApiEndpointAsyncE([FromHeader(Name = "X-API-Key")] string apiKey, [FromBody] dynamic payload)
		{
			// Validate API key
			if (string.IsNullOrEmpty(apiKey) || apiKey != SystemHcproConfigController.ApiKeyIngestaBioStar)
			{
				return await Task.FromResult(Unauthorized(new { message = "Invalid API key" }));
			}

			try
			{
				// Process the payload asynchronously
				var response = await Task.Run(() => new
				{
					status = "success",
					message = "Request processed successfully",
					data = payload
				});

				await SystemHcproApiGvInsertaMarcasCasino();

				return Ok(response);


			}
			catch (Exception ex)
			{
				return await Task.FromResult(BadRequest(new { message = ex.Message }));
			}

		}

		// api geovictoria - Obtener marcas de asistencia
		[HttpPost("708b9f5d-c9d7-4f9e-85e1-2ca6d6cdbd8f")]
		public async Task<IActionResult> CustomApiEndpointAsyncF([FromHeader(Name = "X-API-Key")] string apiKey, [FromBody] dynamic payload)
		{
			// Validate API key
			if (string.IsNullOrEmpty(apiKey) || apiKey != SystemHcproConfigController.ApiKeyIngestaBioStar)
			{
				return await Task.FromResult(Unauthorized(new { message = "Invalid API key" }));
			}

			try
			{
				// Process the payload asynchronously
				var response = await Task.Run(() => new
				{
					status = "success",
					message = "Request processed successfully",
					data = payload
				});

				await SystemHcproApiGvInsertaMarcasAsistencia();

				return Ok(response);

			}
			catch (Exception ex)
			{
				return await Task.FromResult(BadRequest(new { message = ex.Message }));
			}

		}


		[Authorize(Policy = "Policy_SystemHcpro")]
		[HttpPost("baae91dd-eae8-4d04-9e5e-d4cb8701fc79")]
		public IActionResult SystemHcproAssignInsert(string Identificador, string Supervisor, string Grupo)
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

			dynamic respuesta = new ExpandoObject();
			respuesta.estado = "error";
			respuesta.msg = "Contacte con el administrador del sistema";

			/**

            SystemTrazaAocsAlmacenDto SystemTrazaAocsAlmacenNew = new();
            SystemTrazaAocsAlmacenNew.Codigo = Codigo;
            SystemTrazaAocsAlmacenNew.Nombre = Nombre;
            SystemTrazaAocsAlmacenNew.Direccion = Direccion;
            SystemTrazaAocsAlmacenNew.Estado = Estado;
            SystemTrazaAocsAlmacenNew.Usuario = UserAD.UserName;

            _repositorio.SystemTrazaPrepararAocsInsertarAlmacen(SystemTrazaAocsAlmacenNew);

			*/

			ProcessPlantOperatorAssignmentDto OperatorAssignmentDto = new();
			OperatorAssignmentDto.OperatorIdentifier = Identificador;
			OperatorAssignmentDto.OperatorSupervisor = Supervisor;
			OperatorAssignmentDto.OperatorGroupDescription = Grupo;


			var options = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };


			OperatorAssignmentDto.Allocator = JsonSerializer.Serialize(UserAD, options);




			Console.WriteLine($"*******************************************************");
			Console.WriteLine($"Inicio {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
			Console.WriteLine(Identificador);
			Console.WriteLine(Supervisor);
			Console.WriteLine(Grupo);
			Console.WriteLine(OperatorAssignmentDto.Allocator);

			_systemHcproRepository.SystemHcproOperatorAssignmentInsert(OperatorAssignmentDto);


			respuesta.estado = "ok";
			respuesta.msg = "Datos guardados correctamente";

			return Ok(respuesta);
		}


		#endregion


	}
}
