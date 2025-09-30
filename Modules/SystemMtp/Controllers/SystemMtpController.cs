using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text.Json;
using WebApplicationPlanta.Models;
using static WebApplicationPlanta.Models.SystemMtpModel;

using ClosedXML.Excel;

namespace WebApplicationPlanta.Controllers
{
    //<summary>
    // Controlador para el sistema MTP
    //</summary>
    public class SystemMtpController : Controller
    {

        static readonly DateTime DateNow = DateTime.Now;
        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();

        //<summary>
        // HU28 - Visualizar Carta Gantt de MTP
        // como usuario necesito visualizar la carta gantt del mtp
        //</summary>
        [Authorize(Policy = "Policy_SystemMtp")]
        [HttpGet("472f1356-b99c-4a34-85c5-ae7ff26e6a10")]
        public IActionResult Index()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            return View();
        }

        #region PERFIL ADMINISTRADOR


        //<summary>
        // HU01 - Visualizar Estadísticas
        // como administrador necesito visualizar las estadísticas
        // </summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("c5a14246-4674-426e-ba45-f47465215c86")]
        public IActionResult SystemMtpAdminMonitor()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;
            ViewBag.OpAccountTotal = null;

            var objM = new SystemMtpModel();

            VQSystemMtpAdminStatistics _smas = new();
            _smas = objM.VQspSystemMtpAdminStatistics();

            ViewBag.OpAccountTotal = _smas.TotalAccount;
            ViewBag.OpCecoTotal = _smas.TotalCeco;
            ViewBag.OpUserTotal = _smas.TotalUser;
            ViewBag.OpResponsiblesAccountTotal = _smas.TotalResponsiblesAccount;

            // AÑOS DEL MTP
            ViewBag.Years = SystemMtpModel.YearsForMTP.Where(x => x.Key >= 5).ToDictionary(x => x.Key, x => x.Value);

            return View();
        }

        #region USUARIOS

        //<summary>
        // HU02 - Importar Usuarios
        // como administrador necesito importar los usuarios
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("02d5ffbd-570c-4a75-92c0-f4fa520c3b6e")]
        public IActionResult SystemMtpAdminMonitorUserImport()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            string token = Guid.NewGuid().ToString();

            TempData["UploadToken"] = token;
            ViewBag.UploadToken = token;

            return View();

        }

        //<summary>
        // HU02.1 - Importar Usuarios Upload
        // como sistema necesito almacenar los usuarios
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpPost("8b6c4318-2b5f-4a73-9966-25900585a10b")]
        public IActionResult SystemMtpAdminMonitorUserImportUpload(IFormFile file, string UploadToken = null)
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            if (UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return BadRequest("Formulario ya procesado o token no válido.");
            }

            // subida
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha subido ningún archivo");
            }

            //Console.WriteLine($"ceco {Ceco}, año {Year}");
            // Leer el archivo Excel

            using (var stream = new MemoryStream())
            {

                file.CopyTo(stream);

                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                var dataTable = new DataTable();

                // Recorrer las filas y columnas para leer los datos

                string cellValue01 = worksheet.Cell(1, 1).Value.ToString(); // gerencia
                string cellValue02 = worksheet.Cell(1, 2).Value.ToString(); // ceco
                string cellValue03 = worksheet.Cell(1, 3).Value.ToString(); // nombre de ceco
                string cellValue04 = worksheet.Cell(1, 4).Value.ToString(); // nombre
                string cellValue05 = worksheet.Cell(1, 5).Value.ToString(); // correo

                if (
                    cellValue01 == "GERENCIA" &&
                    cellValue02 == "CECO" &&
                    cellValue03 == "NOMBRE DE CECO" &&
                    cellValue04 == "NOMBRE" &&
                    cellValue05 == "CORREO"
                    )
                {

                    bool firstRow = true;

                    var visibleRows = worksheet.RowsUsed(x => x.IsHidden == false);
                    foreach (IXLRow row in visibleRows)
                    {

                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dataTable.Columns.Add(cell.Value.ToString());
                            }
                            dataTable.Columns.Add("USUARIO");
                            firstRow = false;
                        }
                        else
                        {
                            var dataRow = dataTable.NewRow();
                            int i = 0;
                            foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber, row.LastCellUsed().Address.ColumnNumber))
                            {
                                dataRow[i] = cell.Value.ToString();
                                i++;
                            }
                            dataRow["USUARIO"] = UserAD.UserName;
                            dataTable.Rows.Add(dataRow);
                        }

                    }

                    SystemMtpModel.VQBulkSystemMtpAdminMonitorUserImportUpload(dataTable);

                }
                else
                {
                    return BadRequest("La estructura del archivo no es correcta");
                }
            }


            TempData.Remove("UploadToken");

            return Ok("Archivo procesado correctamente");




        }

        //<summary>
        // HU03 - Listar Usuarios
        // como administrador necesito listar los usuarios
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("355bbe14-ee5e-42d3-89ee-5a4d56151b91")]
        public IActionResult SystemMtpAdminMonitorUserList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;



            var objM = new SystemMtpModel();

            List<VQSystemMtpUser> _smu = new List<VQSystemMtpUser>();
            _smu = objM.VQspSystemMtpUserList();
            ViewBag.Op = _smu;
            return View();

        }

        //<summary>
        // HU04 - Descargar Usuarios
        // como administrador necesito descargar la lista de usuarios
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("7c1973ff-da5c-4967-893a-63f1ff22f8aa")]
        public IActionResult SystemMtpAdminMonitorUserDownload()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            SystemMtpModel obj = new();
            List<VQSystemMtpUser> _smu = new();
            _smu = obj.VQspSystemMtpUserList();
            if (_smu.Count > 0)
            {

                using (var woorkbook = new XLWorkbook())
                {
                    var worksheet = woorkbook.Worksheets.Add("Hoja1");
                    worksheet.Cell(1, 1).Value = "GERENCIA"; // A
                    worksheet.Cell(1, 2).Value = "CECO"; // B
                    worksheet.Cell(1, 3).Value = "NOMBRE DE CECO"; // C
                    worksheet.Cell(1, 4).Value = "NOMBRE"; // D
                    worksheet.Cell(1, 5).Value = "CORREO"; // E

                    int row = 2;
                    foreach (var u in _smu)
                    {
                        worksheet.Cell(row, 1).Value = u.Gerencia;
                        worksheet.Cell(row, 2).Value = u.Ceco;
                        worksheet.Cell(row, 3).Value = u.NombreCeco;
                        worksheet.Cell(row, 4).Value = u.Nombre;
                        worksheet.Cell(row, 5).Value = u.Correo;

                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    var tableRange = worksheet.Range($"A1:E{row - 1}").CreateTable().Resize($"A1:E{row - 1}");


                    var stream = new MemoryStream();
                    woorkbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MTP 2025 USUARIOS.xlsx");

                }

            }
            return Ok("No encontramos usuarios");
        }

        #endregion

        #region CECOS

        //<summary>
        // HU05 - Importar Centros de Costo
        // como administrador necesito importar los centros de costo
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("e54b03e0-a4b0-402d-b112-7e7866070c13")]
        public IActionResult SystemMtpAdminMonitorCecoImport()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            string token = Guid.NewGuid().ToString();

            TempData["UploadToken"] = token;
            ViewBag.UploadToken = token;

            return View();

        }

        //<summary>
        // HU05.1 - Importar Centros de Costo Upload
        // como sistema necesito almacenar los centros de costo
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpPost("4134bc50-0ca7-4f58-add6-6a06bd6259aa")]
        public IActionResult SystemMtpAdminMonitorCecoImportUpload(IFormFile file, string UploadToken = null)
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            if (UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return BadRequest("Formulario ya procesado o token no válido.");
            }

            // subida
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha subido ningún archivo");
            }

            //Console.WriteLine($"ceco {Ceco}, año {Year}");
            // Leer el archivo Excel

            using (var stream = new MemoryStream())
            {

                file.CopyTo(stream);
                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var dataTable = new DataTable();

                // Recorrer las filas y columnas para leer los datos
                string cellValue01 = worksheet.Cell(1, 1).Value.ToString(); // gerencia
                string cellValue02 = worksheet.Cell(1, 2).Value.ToString(); // ceco
                string cellValue03 = worksheet.Cell(1, 3).Value.ToString(); // nombre de ceco
                string cellValue04 = worksheet.Cell(1, 4).Value.ToString(); // grupo
                if (
                    cellValue01 == "GERENCIA" &&
                    cellValue02 == "CECO" &&
                    cellValue03 == "NOMBRE DE CECO" &&
                    cellValue04 == "GRUPO"
                )
                {

                    bool firstRow = true;
                    var visibleRows = worksheet.RowsUsed(x => x.IsHidden == false);
                    foreach (IXLRow row in visibleRows)
                    {
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dataTable.Columns.Add(cell.Value.ToString());
                            }
                            dataTable.Columns.Add("USUARIO");
                            firstRow = false;
                        }
                        else
                        {
                            var dataRow = dataTable.NewRow();
                            int i = 0;
                            foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber, row.LastCellUsed().Address.ColumnNumber))
                            {
                                dataRow[i] = cell.Value.ToString();
                                i++;
                            }
                            dataRow["USUARIO"] = UserAD.UserName;
                            dataTable.Rows.Add(dataRow);
                        }
                    }

                }
                else
                {
                    return BadRequest("La estructura del archivo no es correcta");
                }
            }

            TempData.Remove("UploadToken");

            return Ok("Archivo procesado correctamente");

        }

        //<summary>
        // HU06 - Lista de Centros de Costo
        // como administrador necesito listar los centros de costo
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("ce703ea0-a90e-44ed-99ce-7b9fecd230ca")]
        public IActionResult SystemMtpAdminMonitorCecoList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            ViewBag.User = UserAD;


            var objM = new SystemMtpModel();
            List<VQSystemMtpCeco> _smc = new();
            _smc = objM.VQspSystemMtpCecoList();

            ViewBag.Op = _smc;


            return View();

        }

        //<summary>
        // HU07 - Descargar Centros de Costo
        // como administrador necesito descargar la lista de centros de costo
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("58355a9b-9ac2-45df-bba3-e31a5de3e89f")]
        public IActionResult SystemMtpAdminMonitorCecoDownload()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var objM = new SystemMtpModel();
            List<VQSystemMtpCeco> _smc = new();
            _smc = objM.VQspSystemMtpCecoList();
            if (_smc.Count > 0)
            {


                using (var woorkbook = new XLWorkbook())
                {
                    var worksheet = woorkbook.Worksheets.Add("Hoja1");
                    worksheet.Cell(1, 1).Value = "GERENCIA"; // A
                    worksheet.Cell(1, 2).Value = "CECO"; // B
                    worksheet.Cell(1, 3).Value = "NOMBRE DE CECO"; // C
                    worksheet.Cell(1, 4).Value = "GRUPO"; // D
                    int row = 2;
                    foreach (var u in _smc)
                    {
                        worksheet.Cell(row, 1).Value = u.Gerencia;
                        worksheet.Cell(row, 2).Value = u.Ceco;
                        worksheet.Cell(row, 3).Value = u.NombreCeco;
                        worksheet.Cell(row, 4).Value = u.Grupo;
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    var tableRange = worksheet.Range($"A1:D{row - 1}").CreateTable().Resize($"A1:D{row - 1}");
                    var stream = new MemoryStream();

                    woorkbook.SaveAs(stream);
                    stream.Position = 0;

                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MTP 2025 CECOS.xlsx");

                }

            }
            return Ok("No encontramos CECOS");
        }


        #endregion

        #region CUENTAS

        //<summary>
        // HU08 - Importar Cuentas
        // como administrador necesito importar las cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("994d1a81-5ee6-4bd9-9587-96c7b1f313c4")]
        public IActionResult SystemMtpAdminMonitorAccountImport()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            string token = Guid.NewGuid().ToString();

            TempData["UploadToken"] = token;
            ViewBag.UploadToken = token;

            return View();

        }

        //<summary>
        // HU08.1 - Importar Cuentas Upload
        // como sistema necesito almacenar las cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpPost("8fb6482b-150a-4718-916c-2bc953156b44")]
        public IActionResult SystemMtpAdminMonitorAccountImportUpload(IFormFile file, string UploadToken = null)
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            if (UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return BadRequest("Formulario ya procesado o token no válido.");
            }

            // subida
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha subido ningún archivo");
            }

            // Console.WriteLine($"ceco {Ceco}, año {Year}");
            // Leer el archivo Excel

            using (var stream = new MemoryStream())
            {

                file.CopyTo(stream);
                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var dataTable = new DataTable();
                string cellValue01 = worksheet.Cell(1, 1).Value.ToString(); // cl.coste
                string cellValue02 = worksheet.Cell(1, 2).Value.ToString(); // clasificación
                string cellValue03 = worksheet.Cell(1, 3).Value.ToString(); // denom.clase de coste
                string cellValue04 = worksheet.Cell(1, 4).Value.ToString(); // responsable
                string cellValue05 = worksheet.Cell(1, 5).Value.ToString(); // grupo

                if (
                    cellValue01 == "CL.COSTE" &&
                    cellValue02 == "CLASIFICACIÓN" &&
                    cellValue03 == "DENOM.CLASE DE COSTE" &&
                    cellValue04 == "RESPONSABLE" &&
                    cellValue05 == "GRUPO"
                    )
                {

                    bool firstRow = true;
                    var visibleRows = worksheet.RowsUsed(x => x.IsHidden == false);
                    foreach (IXLRow row in visibleRows)
                    {
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dataTable.Columns.Add(cell.Value.ToString());
                            }
                            dataTable.Columns.Add("USUARIO");
                            firstRow = false;
                        }
                        else
                        {
                            var dataRow = dataTable.NewRow();
                            int i = 0;
                            foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber, row.LastCellUsed().Address.ColumnNumber))
                            {
                                dataRow[i] = cell.Value.ToString();
                                i++;
                            }
                            dataRow["USUARIO"] = UserAD.UserName;
                            dataTable.Rows.Add(dataRow);
                        }
                    }

                    SystemMtpModel.VQBulkSystemMtpAdminMonitorAccountImportUpload(dataTable);

                }
                else
                {
                    return BadRequest("La estructura del archivo no es correcta");
                }


            }

            TempData.Remove("UploadToken");

            return Ok("Archivo procesado correctamente");




        }

        //<summary>
        // HU09 - Listar Cuentas
        // como administrador necesito listar las cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("ecbf5525-3852-4095-a0d9-4c8478e8e5dc")]
        public IActionResult SystemMtpAdminMonitorAccountList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;

            ViewBag.Op = null;

            var objM = new SystemMtpModel();

            List<VQSystemMtpAccount> _smc = new();
            _smc = objM.VQspSystemMtpAccountList();
            if (_smc.Count > 0)
            {
                ViewBag.Op = _smc;
            }

            return View();

        }

        //<summary>
        // HU10 - Descargar Cuentas
        // como administrador necesito descargar la lista de cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("8dd59503-2b4a-4645-8a1d-273e28942abe")]
        public IActionResult SystemMtpAdminMonitorAccountDownload()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var objM = new SystemMtpModel();
            List<VQSystemMtpAccount> _smc = new();
            _smc = objM.VQspSystemMtpAccountList();
            if (_smc.Count > 0)
            {

                using (var woorkbook = new XLWorkbook())
                {
                    var worksheet = woorkbook.Worksheets.Add("Hoja1");
                    worksheet.Cell(1, 1).Value = "CL.COSTE"; // A
                    worksheet.Cell(1, 2).Value = "CLASIFICACIÓN"; // B
                    worksheet.Cell(1, 3).Value = "DENOM.CLASE DE COSTE"; // C
                    worksheet.Cell(1, 4).Value = "RESPONSABLE"; // D
                    worksheet.Cell(1, 5).Value = "GRUPO"; // E
                    int row = 2;
                    foreach (var u in _smc)
                    {
                        worksheet.Cell(row, 1).Value = u.ClCoste;
                        worksheet.Cell(row, 2).Value = u.Clasificacion;
                        worksheet.Cell(row, 3).Value = u.DenomClaseDeCoste;
                        worksheet.Cell(row, 4).Value = u.Responsable;
                        worksheet.Cell(row, 5).Value = u.Grupo;
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    var tableRange = worksheet.Range($"A1:E{row - 1}").CreateTable().Resize($"A1:E{row - 1}");
                    var stream = new MemoryStream();

                    woorkbook.SaveAs(stream);
                    stream.Position = 0;

                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MTP 2025 CUENTAS.xlsx");

                }



            }
            return Ok("No encontramos CUENTAS");
        }

        #endregion

        #region RESPONSABLE DE CUENTAS

        //<summary>
        // HU11 - Importar Responsables de Cuentas
        // como administrador necesito importar los responsables de cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("199fe55c-9b7a-4365-8234-7f3f5cea7622")]
        public IActionResult SystemMtpAdminMonitorResponsiblesAccountImport()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            string token = Guid.NewGuid().ToString();

            TempData["UploadToken"] = token;
            ViewBag.UploadToken = token;

            return View();

        }

        //<summary>
        // HU11.1 - Importar Responsables de Cuentas Upload
        // como sistema necesito almacenar los responsables de cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpPost("9f538a64-cd7b-41cc-8653-a66cbc119254")]
        public IActionResult SystemMtpAdminMonitorResponsiblesAccountImportUpload(IFormFile file, string UploadToken = null)
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            if (UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return BadRequest("Formulario ya procesado o token no válido.");
            }

            // subida
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha subido ningún archivo");
            }

            //Console.WriteLine($"ceco {Ceco}, año {Year}");
            // Leer el archivo Excel

            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);

                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var dataTable = new DataTable();

                // Recorrer las filas y columnas para leer los datos

                string cellValue01 = worksheet.Cell(1, 1).Value.ToString(); // nombre
                string cellValue02 = worksheet.Cell(1, 2).Value.ToString(); // correo
                string cellValue03 = worksheet.Cell(1, 3).Value.ToString(); // responsabilidad

                if (
                    cellValue01 == "NOMBRE" &&
                    cellValue02 == "CORREO" &&
                    cellValue03 == "RESPONSABILIDAD"
                )
                {

                    bool firstRow = true;
                    var visibleRows = worksheet.RowsUsed(x => x.IsHidden == false);
                    foreach (IXLRow row in visibleRows)
                    {
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dataTable.Columns.Add(cell.Value.ToString());
                            }
                            dataTable.Columns.Add("USUARIO");
                            firstRow = false;
                        }
                        else
                        {
                            var dataRow = dataTable.NewRow();
                            int i = 0;
                            foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber, row.LastCellUsed().Address.ColumnNumber))
                            {
                                dataRow[i] = cell.Value.ToString();
                                i++;
                            }
                            dataRow["USUARIO"] = UserAD.UserName;
                            dataTable.Rows.Add(dataRow);
                        }
                    }

                    SystemMtpModel.VQBulkSystemMtpAdminMonitorResponsibleAccountImportUpload(dataTable);

                }
                else
                {
                    return BadRequest("La estructura del archivo no es correcta");

                }

            }

            TempData.Remove("UploadToken");

            return Ok("Archivo procesado correctamente");




        }

        //<summary>
        // HU12 - Listar Responsables de Cuentas
        // como administrador necesito listar los responsables de cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("c873998a-b5c0-4ddb-8f1c-0aa3388cc4c9")]
        public IActionResult SystemMtpAdminMonitorResponsiblesAccountList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            // Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;

            var objM = new SystemMtpModel();
            List<VQSystemMtpResponsiblesAccount> _smra = new();
            _smra = objM.VQspSystemMtpResponsiblesAccountList();

            ViewBag.Op = _smra;


            return View();

        }

        //<summary>
        // HU13 - Descargar Responsables de Cuentas
        // como administrador necesito descargar la lista de responsables de cuentas
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpGet("a839ae8b-bac4-47df-a63d-a13414d79ad7")]
        public IActionResult SystemMtpAdminMonitorResponsiblesAccountDownload()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var objM = new SystemMtpModel();
            List<VQSystemMtpResponsiblesAccount> _smra = new();
            _smra = objM.VQspSystemMtpResponsiblesAccountList();
            if (_smra.Count > 0)
            {

                using (var workbook = new XLWorkbook())
                {

                    var worksheet = workbook.Worksheets.Add("Hoja1");
                    worksheet.Cell(1, 1).Value = "NOMBRE"; // A
                    worksheet.Cell(1, 2).Value = "CORREO"; // B
                    worksheet.Cell(1, 3).Value = "RESPONSABILIDAD"; // C
                    int row = 2;
                    foreach (var u in _smra)
                    {
                        worksheet.Cell(row, 1).Value = u.Nombre;
                        worksheet.Cell(row, 2).Value = u.Correo;
                        worksheet.Cell(row, 3).Value = u.Responsabilidad;
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    var tableRange = worksheet.Range($"A1:C{row - 1}").CreateTable().Resize($"A1:C{row - 1}");
                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MTP 2025 RESPONSABLES DE CUENTAS.xlsx");
                }
            }

            return Ok("No encontramos RESPONSABLES DE CUENTAS");

        }



        #endregion

        #region CONFIGURACIÓN (experimental no productivo...)
        [Authorize(Policy = "Policy_SystemMtpAdminMonitor")]
        [HttpPost("da9301ae-b9c1-42ce-81e0-2ca5eb19a315")]
        public string SystemMtpAdminConfigYearAndMonthUpdate(string jsonEstandar)
        {

            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";
            try
            {
                var user = HttpContext.User;
                UserAD = UserService.GetUserDataAsync(user);
                SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
                ViewBag.User = UserAD;
                ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

                Console.WriteLine($"json: {jsonEstandar}");
                respuesta.msg = jsonEstandar;

                /**
                SystemMtpAccountDeclaredUpdate _smadu = JsonSerializer.Deserialize<SystemMtpAccountDeclaredUpdate>(jsonEstandar);
                _smadu.Usuario = UserAD.UserName;
                //Console.WriteLine($"jsonEstandar : {jsonEstandar}");

                SystemMtpModel obM = new();
                if (1 == obM.VQspSystemMtpAccountDeclaredUpdate(_smadu))
                {
                    respuesta.estado = "ok";
                    respuesta.msg = "Datos Almacenados";
                }*/


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }


            return (string)JsonSerializer.Serialize(respuesta);
        }

        #endregion

        #endregion

        #region PERFIL RESPONSABLE DE CECO

        //<summary>
        // HU14 - Visualizar Lista de CECOS por Responsable
        // como responsable de ceco necesito visualizar la lista de cecos
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpGet("24a2931a-98cd-46d6-bf8e-29a0e589e5da")]
        public IActionResult SystemMtpUserMonitor()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;

            SystemMtpModel obj = new();
            List<VQSystemMtpUser> Cecos = obj.VQspSystemMtpUserCecoListByEmail(UserAD.Email);

            ViewBag.Registros = Cecos;
            ViewBag.YearNow = DateTime.Now.Year;

            List<VQSystemMtpCeco> _smc = new List<VQSystemMtpCeco>();
            _smc = obj.VQspSystemMtpCecoList();

            return View();

        }

        //<summary>
        // HU15 - Visualizar CECO seleccionado
        // como responsable de ceco necesito visualizar el ceco seleccionado
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpGet("b8863ea3-079c-47e9-85bb-21254aa420f6/{Ceco?}/{Year?}")]
        public IActionResult SystemMtpUserMonitorAccountsByCecoAndYear(int Year, string Ceco = null)
        {

            if (string.IsNullOrEmpty(Ceco) || false == SystemMtpModel.YearsForMTP.ContainsValue(Year.ToString()))
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            ViewBag.User = UserAD;
            ViewBag.Ceco = Ceco;
            ViewBag.Years = SystemMtpModel.YearsForMTP;
            ViewBag.Year = Year.ToString();
            // obtener las declaraciones
            SystemMtpModel obj = new();
            List<VQSystemMtpAccountDeclared> _smuabcay = new List<VQSystemMtpAccountDeclared>();
            _smuabcay = obj.VQspSystemMtpUserMonitorAccountsByCecoAndYear(UserAD.Email, Ceco, Year);

            ViewBag.AccountDeclared = _smuabcay;

            return View();
        }

        //<summary>
        // HU15.1 - Actualizar MTP en CECO seleccionado
        // como responsable de ceco necesito actualizar el MTP en el ceco seleccionado
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpPost("d0b54fd1-751d-4d5f-9239-36f291955bd5")]
        public string SystemMtpUserMonitorAccountsByCecoAndYearUpdate(string jsonEstandar)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            Console.WriteLine($"json: {jsonEstandar}");

            SystemMtpAccountDeclaredUpdate _smadu = JsonSerializer.Deserialize<SystemMtpAccountDeclaredUpdate>(jsonEstandar);
            _smadu.Usuario = UserAD.UserName;
            //Console.WriteLine($"jsonEstandar : {jsonEstandar}");

            SystemMtpModel obM = new();
            if (1 == obM.VQspSystemMtpAccountDeclaredUpdate(_smadu))
            {
                respuesta.estado = "ok";
                respuesta.msg = "Datos Almacenados";
            }


            return (string)JsonSerializer.Serialize(respuesta);
        }

        //<summary>
        // HU16 - Importar MTP en CECO seleccionado
        // como responsable de ceco necesito importar el MTP en el ceco seleccionado
        //</summary>
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpGet("58b45643-d64d-482e-9b23-37c33bd8348f/{Ceco?}/{Year?}")]
        public IActionResult SystemMtpUserMonitorAccountsByCecoAndYearImport(int Year, string Ceco = null)
        {

            if (string.IsNullOrEmpty(Ceco))
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            //Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;
            // Console.WriteLine($"ceco {Ceco}, año {Year}");

            ViewBag.Ceco = Ceco;
            ViewBag.Years = SystemMtpModel.YearsForMTP;
            ViewBag.Year = Year.ToString();
            string token = Guid.NewGuid().ToString();

            TempData["UploadToken"] = token;
            ViewBag.UploadToken = token;

            return View();

        }

        //<summary>
        // HU16.1 - Importar MTP en CECO seleccionado Upload
        // como sistema necesito almacenar el MTP en el ceco seleccionado
        //</summary>        
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpPost("05ea840f-4672-40da-85cc-dbc2371ba6f3")]
        public IActionResult SystemMtpUserMonitorAccountsByCecoAndYearImportUpload(IFormFile file, int Year, string Ceco = null, string UploadToken = null)
        {

            if (UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return BadRequest("Formulario ya procesado o token no válido.");
            }

            if (Year < 2024 || Year > 2025 || string.IsNullOrEmpty(Ceco) || UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }


            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            // subida
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha subido ningún archivo");
            }

            //Console.WriteLine($"ceco {Ceco}, año {Year}");
            // Leer el archivo Excel

            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);

                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                var dataTable = new DataTable();

                // Recorrer las filas y columnas para leer los datos

                string cellValue01 = worksheet.Cell(1, 1).Value.ToString();
                string cellValue02 = worksheet.Cell(1, 2).Value.ToString();
                string cellValue03 = worksheet.Cell(1, 3).Value.ToString();
                string cellValue04 = worksheet.Cell(1, 4).Value.ToString();
                string cellValue05 = worksheet.Cell(1, 5).Value.ToString(); // enero
                string cellValue06 = worksheet.Cell(1, 6).Value.ToString(); // febrero
                string cellValue07 = worksheet.Cell(1, 7).Value.ToString(); // marzo
                string cellValue08 = worksheet.Cell(1, 8).Value.ToString(); // abril
                string cellValue09 = worksheet.Cell(1, 9).Value.ToString(); // mayo
                string cellValue10 = worksheet.Cell(1, 10).Value.ToString();// junio
                string cellValue11 = worksheet.Cell(1, 11).Value.ToString();// julio
                string cellValue12 = worksheet.Cell(1, 12).Value.ToString();// agosto
                string cellValue13 = worksheet.Cell(1, 13).Value.ToString();// septiembre
                string cellValue14 = worksheet.Cell(1, 14).Value.ToString();// octubre
                string cellValue15 = worksheet.Cell(1, 15).Value.ToString();// noviembre
                string cellValue16 = worksheet.Cell(1, 16).Value.ToString();// diciembre

                if (
                    cellValue01 == "CLASIFICACIÓN" &&
                    cellValue02 == "Cl.COSTE" &&
                    cellValue03 == "DENOM.CLASE DE COSTE" &&
                    cellValue04 == "RESPONSABLE" &&
                    cellValue05 == "ENERO" &&
                    cellValue06 == "FEBRERO" &&
                    cellValue07 == "MARZO" &&
                    cellValue08 == "ABRIL" &&
                    cellValue09 == "MAYO" &&
                    cellValue10 == "JUNIO" &&
                    cellValue11 == "JULIO" &&
                    cellValue12 == "AGOSTO" &&
                    cellValue13 == "SEPTIEMBRE" &&
                    cellValue14 == "OCTUBRE" &&
                    cellValue15 == "NOVIEMBRE" &&
                    cellValue16 == "DICIEMBRE"
                    )
                {


                    bool firstRow = true;
                    var visibleRows = worksheet.RowsUsed(x => x.IsHidden == false);
                    foreach (IXLRow row in visibleRows)
                    {
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dataTable.Columns.Add(cell.Value.ToString());
                                Console.WriteLine(cell.Value.ToString());
                            }

                            dataTable.Columns.Add("CECO");
                            dataTable.Columns.Add("YEAR");
                            dataTable.Columns.Add("USUARIO");

                            firstRow = false;
                        }
                        else
                        {
                            var dataRow = dataTable.NewRow();
                            int i = 0;

                            foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber, row.LastCellUsed().Address.ColumnNumber))
                            {
                                if (i == 0 || i == 2 || i == 3)
                                {
                                    dataRow[i] = cell.Value.ToString();
                                }
                                else
                                {
                                    if (i == 1 || i >= 4 || i < 16)
                                    {
                                        var columnaValor = cell.Value.ToString();
                                        if (double.TryParse(columnaValor.ToString(), out double numericValue))
                                        {
                                            dataRow[i] = numericValue;
                                        }
                                        else
                                        {
                                            dataRow[i] = 0;
                                        }
                                    }
                                }
                                //Console.WriteLine($" dataRow[i] : {dataRow[i]}");
                                i++;
                            }

                            dataRow["CECO"] = Ceco;
                            dataRow["YEAR"] = Year;
                            dataRow["USUARIO"] = UserAD.UserName;

                            if (dataRow["RESPONSABLE"].ToString() == "ÁREA")
                            {
                                dataTable.Rows.Add(dataRow);
                            }

                        }
                    }

                    SystemMtpModel.VQSystemMtpUserMonitorAccountsUpload(dataTable);

                }
                else
                {

                    return BadRequest("La estructura del archivo no es correcta");
                }
            }


            TempData.Remove("UploadToken");

            return Ok("Archivo procesado correctamente");




        }

        //<summary>
        // HU17 - Descargar MTP en CECO seleccionado
        // como administrador necesito descargar el MTP en el ceco seleccionado
        //</summary>  
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpGet("34dedf07-d448-494f-8f9c-52ec093df0a1/{Ceco?}/{Year?}")]
        public IActionResult SystemMtpUserMonitorAccountsByCecoAndYearDownload(int Year, string Ceco = null)
        {
            if (string.IsNullOrEmpty(Ceco) || false == SystemMtpModel.YearsForMTP.ContainsValue(Year.ToString()))
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            ViewBag.User = UserAD;

            // obtener las declaraciones

            SystemMtpModel obj = new();
            List<VQSystemMtpAccountDeclared> _smuabcay = new List<VQSystemMtpAccountDeclared>();
            _smuabcay = obj.VQspSystemMtpUserMonitorAccountsByCecoAndYear(UserAD.Email, Ceco, Year);

            using (var woorkbook = new XLWorkbook())
            {
                var worksheet = woorkbook.Worksheets.Add("Hoja1");

                var worksheet2 = woorkbook.Worksheets.Add("Hoja2");


                // Definir la cabecera
                string[] headers = {
                "CLASIFICACIÓN",
                "Cl.COSTE", "DENOM.CLASE DE COSTE", "RESPONSABLE",
                "ENERO",  "FEBRERO","MARZO","ABRIL","MAYO","JUNIO","JULIO","AGOSTO","SEPTIEMBRE","OCTUBRE",
                "NOVIEMBRE","DICIEMBRE", "TOTAL" };



                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(1, i + 1);
                    cell.Value = headers[i];

                }

                // Escribir datos de la lista en Excel
                int fila = 2;
                foreach (var cuenta in _smuabcay.OrderByDescending(x => x.Responsable == "ÁREA"))
                {
                    worksheet.Cell(fila, 1).Value = cuenta.Clasificacion; // A
                    worksheet.Cell(fila, 2).Value = cuenta.ClCoste; // B
                    worksheet.Cell(fila, 3).Value = cuenta.DenomClaseDeCoste; // C
                    worksheet.Cell(fila, 4).Value = cuenta.Responsable; // D
                    worksheet.Cell(fila, 5).Value = cuenta.Enero; // E
                    worksheet.Cell(fila, 6).Value = cuenta.Febrero; //F
                    worksheet.Cell(fila, 7).Value = cuenta.Marzo; //G
                    worksheet.Cell(fila, 8).Value = cuenta.Abril; //H
                    worksheet.Cell(fila, 9).Value = cuenta.Mayo; //I
                    worksheet.Cell(fila, 10).Value = cuenta.Junio; //J
                    worksheet.Cell(fila, 11).Value = cuenta.Julio; //K
                    worksheet.Cell(fila, 12).Value = cuenta.Agosto; //L
                    worksheet.Cell(fila, 13).Value = cuenta.Septiembre; //M
                    worksheet.Cell(fila, 14).Value = cuenta.Octubre; //N
                    worksheet.Cell(fila, 15).Value = cuenta.Noviembre; //O
                    worksheet.Cell(fila, 16).Value = cuenta.Diciembre; //P

                    // sumar total

                    worksheet.Cell(fila, 17).FormulaA1 = $"=SUM(E{fila}:P{fila})"; // Q

                    if (cuenta.Responsable.ToString() != "ÁREA" || Year < 2024)
                    {
                        worksheet.Cells($"A{fila}:Q{fila}").Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    fila++;
                }

                if (Year == 2024)
                {
                    worksheet.Cells($"E2:L{fila - 1}").Style.Fill.BackgroundColor = XLColor.LightGray;
                }


                // Ajustar el ancho de las columnas automáticamente
                worksheet.Columns().AdjustToContents();
                worksheet.Columns(5, 17).Width = 10;

                worksheet2.Column(1).Width = 30;
                worksheet2.Column(2).Width = 70;
                worksheet2.Column(3).Width = 20;
                worksheet2.Column(4).Width = 10;

                // tabla dinámica
                // crear tabla

                var tableRange = worksheet.Range($"A1:Q{fila - 1}").CreateTable().Resize($"A1:Q{fila - 1}");

                worksheet.Range($"E2:Q{fila - 1}").Style.NumberFormat.NumberFormatId = 40;


                var pivotTable = worksheet2.PivotTables.Add("pvt", worksheet2.Cell(1, 1), tableRange);
                pivotTable.ClassicPivotTableLayout = true;
                pivotTable.RepeatRowLabels = true;
                pivotTable.AutofitColumns = true;
                pivotTable.SetShowGrandTotalsColumns(true);

                pivotTable.RowLabels.Add("CLASIFICACIÓN").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("DENOM.CLASE DE COSTE").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("Cl.COSTE").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;

                pivotTable.Values.Add("TOTAL").SetSummaryFormula(XLPivotSummary.Sum);


                // Guardar el archivo en un MemoryStream();
                var excelFile = new MemoryStream();
                woorkbook.SaveAs(excelFile);

                // Reiniciar la posición del stream
                excelFile.Position = 0;

                // Devolver el archivo para descarga
                return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MTP 2025 {Ceco} {Year}.xlsx");

            }
        }

        //<summary>
        // HU18 - Visualizar Resumen de CECO seleccionado
        // como administrador necesito ver el resumen del ceco seleccionado
        //</summary>  
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpGet("9515b1eb-d84e-4d3d-9943-7160a0094de8/{Ceco?}")]
        public IActionResult SystemMtpUserMonitorAccountsByCecoAndYearSummary(string Ceco = null)
        {

            if (string.IsNullOrEmpty(Ceco))
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;
            ViewBag.Ceco = Ceco;
            ViewBag.Year = DateTime.Now.Year;

            // obtener las declaraciones
            SystemMtpModel obj = new();
            List<VQSystemMtpSummaryByYear> _smsby = new List<VQSystemMtpSummaryByYear>();
            _smsby = obj.VQspSystemMtpUserMonitorAccountsByCecoAndYearSummary(UserAD.Email, Ceco);

            ViewBag.AccountDeclared = _smsby;

            return View();

        }

        //<summary>
        // HU19 - Descargar Resumen de CECO seleccionado
        // como administrador necesito descargar el resumen del ceco seleccionado
        //</summary>  
        [Authorize(Policy = "Policy_SystemMtpUserMonitor")]
        [HttpGet("11681126-d3fb-4a2a-b235-37debfe472f6/{Ceco?}")]
        public IActionResult SystemMtpUserMonitorAccountsByCecoAndYearSummaryDownload(string Ceco = null)
        {

            if (string.IsNullOrEmpty(Ceco))
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;
            ViewBag.Ceco = Ceco;

            // obtener las declaraciones
            SystemMtpModel obj = new();
            List<VQSystemMtpSummaryByYear> _smsby = new List<VQSystemMtpSummaryByYear>();
            _smsby = obj.VQspSystemMtpUserMonitorAccountsByCecoAndYearSummary(UserAD.Email, Ceco);

            using var woorkbook = new XLWorkbook();
            var worksheet = woorkbook.Worksheets.Add("Hoja1");
            var worksheet2 = woorkbook.Worksheets.Add("Hoja2");


            // Escribir el Encabezado
            // Definir la cabecera
            string[] headers = {
                "CLASIFICACIÓN",
                "Cl.COSTE",
                "DENOM.CLASE DE COSTE",
                "RESPONSABLE",
                "2020",
                "2021",
                "2022",
                "2023",
                "2024",
                "2025",
                "2026",
                "2027",
                "2028",
                "2029",
                "TOTAL" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
            }

            // Escribir datos de la lista en Excel
            int fila = 2;
            foreach (var cuenta in _smsby.OrderByDescending(x => x.Responsable == "ÁREA"))
            {
                worksheet.Cell(fila, 1).Value = cuenta.Clasificacion; // A
                worksheet.Cell(fila, 2).Value = cuenta.ClCoste; // B
                worksheet.Cell(fila, 3).Value = cuenta.DenomClaseDeCoste; // C
                worksheet.Cell(fila, 4).Value = cuenta.Responsable; // D
                worksheet.Cell(fila, 5).Value = cuenta._2020; // E
                worksheet.Cell(fila, 6).Value = cuenta._2021; // F
                worksheet.Cell(fila, 7).Value = cuenta._2022; // G
                worksheet.Cell(fila, 8).Value = cuenta._2023; // H
                worksheet.Cell(fila, 9).Value = cuenta._2024; // I
                worksheet.Cell(fila, 10).Value = cuenta._2025; // J
                worksheet.Cell(fila, 11).Value = cuenta._2026; // K
                worksheet.Cell(fila, 12).Value = cuenta._2027; // L
                worksheet.Cell(fila, 13).Value = cuenta._2028; // M
                worksheet.Cell(fila, 14).Value = cuenta._2029; // N
                // sumar total
                worksheet.Cell(fila, 15).FormulaA1 = $"=SUM(E{fila}:N{fila})"; // O

                fila++;
            }

            // Ajustar el ancho de las columnas automáticamente
            worksheet.Columns().AdjustToContents();
            worksheet.Columns(5, 14).Width = 10;

            worksheet2.Column(1).Width = 30;
            worksheet2.Column(2).Width = 70;
            worksheet2.Column(3).Width = 20;
            worksheet2.Column(4).Width = 10;


            // tabla dinámica
            // crear tabla
            // 1 -

            var tableRange = worksheet.Range($"A1:O{fila - 1}").CreateTable().Resize($"A1:O{fila - 1}");

            worksheet.Range($"E2:O{fila - 1}").Style.NumberFormat.NumberFormatId = 40;

            /*
            
            */
            var pivotTable = worksheet2.PivotTables.Add("pvt", worksheet2.Cell(1, 1), tableRange);
            pivotTable.ClassicPivotTableLayout = true;
            pivotTable.RepeatRowLabels = true;
            pivotTable.AutofitColumns = true;
            pivotTable.SetShowGrandTotalsColumns(true);

            pivotTable.RowLabels.Add("CLASIFICACIÓN").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
            pivotTable.RowLabels.Add("DENOM.CLASE DE COSTE").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
            pivotTable.RowLabels.Add("Cl.COSTE").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;

            pivotTable.Values.Add("TOTAL").SetSummaryFormula(XLPivotSummary.Sum);



            // Guardar el archivo en un MemoryStream();
            var excelFile = new MemoryStream();
            woorkbook.SaveAs(excelFile);

            // Reiniciar la posición del stream
            excelFile.Position = 0;

            // Devolver el archivo para descarga
            return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MTP 2025 RESUMEN {Ceco}.xlsx");

        }

        #endregion

        #region PERFIL RESPONSABLE DE CUENTAS

        //<summary>
        // HU20 - Seleccionar Centros de Costos, Cuentas y Año
        // como responsable de cuentas necesito seleccionar los cecos, cuentas y año
        //</summary>  
        [Authorize(Policy = "Policy_SystemMtpUserResponsibleAccounts")]
        [HttpGet("91d1a774-cb17-4ceb-85c3-f389507c3ac")]
        public IActionResult SystemMtpUserResponsibleAccounts()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;

            SystemMtpModel obj = new();

            List<VQSystemMtpUser> CecosUser = obj.VQspSystemMtpUserCecoListByEmail(UserAD.Email);

            ViewBag.Registros = CecosUser;
            ViewBag.Years = SystemMtpModel.YearsForMTP;
            ViewBag.YearNow = DateTime.Now.Year;

            var Secciones = SystemMtpModel.GroupAccount;
            ViewBag.Secciones = Secciones;
            List<VQSystemMtpCeco> _smc = new List<VQSystemMtpCeco>();
            _smc = obj.VQspSystemMtpCecoList();

            // Solo para perfil de responsable de cuentas
            List<VQSystemMtpAccount> _smadcdc = new List<VQSystemMtpAccount>();
            _smadcdc = obj.VQspSystemMtpUserDenomClaseDeCosteListByEmail(UserAD.Email);

            bool EsResponsableDeCuentas = (_smadcdc.Count > 0);

            ViewBag.EsResponsableDeCuentas = EsResponsableDeCuentas;
            ViewBag.DenomClasesDeCoste = _smadcdc;
            ViewBag.MtpCecos = _smc;

            return View();

        }

        //<summary>
        // HU21 - Visualizar CECO seleccionado
        // como responsable de cuentas necesito visualizar el ceco seleccionado
        //</summary>  
        [Authorize(Policy = "Policy_SystemMtpUserResponsibleAccounts")]
        [HttpPost("a4b629c7-260b-4292-ba02-7632d0ed89a3")]
        public IActionResult SystemMtpUserResponsibleAccountsByCecoYearAndAccounts(int Year, List<string> Accounts, List<string> CECOS)
        {
            if (CECOS.Count == 0 || Accounts.Count == 0 || Year == 0)
            {
                return RedirectToAction("SystemMtpUserResponsibleAccounts", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            // Console.WriteLine($"ss {SistemasDelUsuario}");


            ViewBag.User = UserAD;



            string cecos = string.Join(",", CECOS);
            string accounts = string.Join(",", Accounts);

            ViewBag.Year = Year;

            ViewBag.Accounts = accounts;
            ViewBag.Cecos = cecos;
            //Console.WriteLine($"Accounts : {Accounts}");
            SystemMtpModel obj = new();
            List<VQSystemMtpAccountDeclared> _smuabcay = new List<VQSystemMtpAccountDeclared>();
            _smuabcay = obj.VQspSystemMtpUserResponsibleAccountsByCecoYearAndAccounts(UserAD.Email, cecos, accounts, Year);

            Console.WriteLine($"{_smuabcay.Count}");
            ViewBag.AccountDeclared = _smuabcay;

            return View();
        }

        //<summary>
        // HU22 - Descargar MTP de con Cuentas y CECOS seleccionados
        // como responsable de cuentas necesito descargar el MTP de con Cuentas y CECOS seleccionados
        //</summary> 
        [Authorize(Policy = "Policy_SystemMtpUserResponsibleAccounts")]
        [HttpPost("a6d010ef-3f17-4e7c-876a-a0e4b80d0ae4")]
        public IActionResult SystemMtpUserResponsibleAccountsByCecoYearAndAccountsDownload(int Year, string Accounts, string Cecos)
        {


            //
            //
            if (string.IsNullOrEmpty(Cecos))
            {
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }
            if (false == SystemMtpModel.YearsForMTP.ContainsValue(Year.ToString()))
            {
                Console.WriteLine("el año no esta entre los posibles");
                return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            // Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;

            string cecos = Cecos;
            string accounts = Accounts;

            ViewBag.Year = Year;

            SystemMtpModel obj = new();
            List<VQSystemMtpAccountDeclared> _smuabcay = new List<VQSystemMtpAccountDeclared>();

            _smuabcay = obj.VQspSystemMtpUserResponsibleAccountsByCecoYearAndAccounts(UserAD.Email, cecos, accounts, Year);


            using (var woorkbook = new XLWorkbook())
            {
                var worksheet = woorkbook.Worksheets.Add("Hoja1");
                var worksheet2 = woorkbook.Worksheets.Add("Hoja2");
                // Escribir el encabezado
                // Definir la cabecera
                string[] headers = {
                "GERENCIA",
                "CECO",
                "NOMBRE DEL CECO",
                "CLASIFICACIÓN",
                "Cl.COSTE", "DENOM.CLASE DE COSTE", "RESPONSABLE",
                "ENERO",  "FEBRERO","MARZO","ABRIL","MAYO","JUNIO","JULIO","AGOSTO","SEPTIEMBRE","OCTUBRE",
                "NOVIEMBRE","DICIEMBRE","TOTAL" };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(1, i + 1);
                    cell.Value = headers[i];

                }

                // Escribir datos de la lista en Excel
                int fila = 2;
                foreach (var cuenta in _smuabcay)
                {
                    worksheet.Cell(fila, 1).Value = cuenta.Gerencia;
                    worksheet.Cell(fila, 2).Value = cuenta.Ceco;
                    worksheet.Cell(fila, 3).Value = cuenta.NombreCeco.ToUpper();
                    worksheet.Cell(fila, 4).Value = cuenta.Clasificacion;
                    worksheet.Cell(fila, 5).Value = cuenta.ClCoste;
                    worksheet.Cell(fila, 6).Value = cuenta.DenomClaseDeCoste.ToUpper();
                    worksheet.Cell(fila, 7).Value = cuenta.Responsable;
                    worksheet.Cell(fila, 8).Value = cuenta.Enero;
                    worksheet.Cell(fila, 9).Value = cuenta.Febrero;
                    worksheet.Cell(fila, 10).Value = cuenta.Marzo;
                    worksheet.Cell(fila, 11).Value = cuenta.Abril;
                    worksheet.Cell(fila, 12).Value = cuenta.Mayo;
                    worksheet.Cell(fila, 13).Value = cuenta.Junio;
                    worksheet.Cell(fila, 14).Value = cuenta.Julio;
                    worksheet.Cell(fila, 15).Value = cuenta.Agosto;
                    worksheet.Cell(fila, 16).Value = cuenta.Septiembre;
                    worksheet.Cell(fila, 17).Value = cuenta.Octubre;
                    worksheet.Cell(fila, 18).Value = cuenta.Noviembre;
                    worksheet.Cell(fila, 19).Value = cuenta.Diciembre;

                    // sumar total

                    worksheet.Cell(fila, 20).FormulaA1 = $"=SUM(H{fila}:S{fila})";


                    if (Year < 2024)
                    {
                        worksheet.Cells($"A{fila}:T{fila}").Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    fila++;
                }
                if (Year == 2024)
                {
                    worksheet.Cells($"H2:O{fila - 1}").Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                // Ajustar el ancho de las columnas automáticamente
                worksheet.Columns().AdjustToContents();
                worksheet.Columns(8, 20).Width = 10;

                worksheet2.Column(1).Width = 30;
                worksheet2.Column(2).Width = 10;
                worksheet2.Column(3).Width = 40;
                worksheet2.Column(4).Width = 20;
                worksheet2.Column(5).Width = 70;
                worksheet2.Column(6).Width = 15;
                worksheet2.Column(7).Width = 10;



                // tabla dinámica
                // crear tabla
                // 1 -

                var tableRange = worksheet.Range($"A1:T{fila - 1}").CreateTable().Resize($"A1:T{fila - 1}");

                worksheet.Range($"H2:T{fila - 1}").Style.NumberFormat.NumberFormatId = 40;

                var pivotTable = worksheet2.PivotTables.Add("pvt", worksheet2.Cell(1, 1), tableRange);



                pivotTable.ClassicPivotTableLayout = true;
                pivotTable.RepeatRowLabels = true;
                pivotTable.AutofitColumns = true;
                pivotTable.SetShowGrandTotalsColumns(true);


                pivotTable.RowLabels.Add("GERENCIA").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("CECO").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("NOMBRE DEL CECO").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("CLASIFICACIÓN").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("DENOM.CLASE DE COSTE").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;
                pivotTable.RowLabels.Add("Cl.COSTE").StyleFormats.Header.Style.Fill.BackgroundColor = XLColor.LightBlue;

                pivotTable.Values.Add("TOTAL").SetSummaryFormula(XLPivotSummary.Sum);

                // Guardar el archivo en un MemoryStream();
                var excelFile = new MemoryStream();
                // excel.SaveAs(excelFile);
                woorkbook.SaveAs(excelFile);

                // Reiniciar la posición del stream
                excelFile.Position = 0;

                // Devolver el archivo para descarga

                return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MTP 2025 RESPONSABLE DE CUENTAS {Year}.xlsx");

            }

        }

        //<summary>
        // HU23 - Importar MTP de con Cuentas y CECOS
        // como responsable de cuentas necesito importar el MTP de con Cuentas y CECOS
        //</summary>  
        [Authorize(Policy = "Policy_SystemMtpUserResponsibleAccounts")]
        [HttpGet("31c3561a-7012-4577-868d-70ffbc600bc5")]
        public IActionResult SystemMtpUserResponsibleAccountsImport()
        {

            /**
                if (string.IsNullOrEmpty(Ceco))
                {
                    return RedirectToAction("SystemMtpUserMonitor", "SystemMtp");
                }
            */

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            //Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;

            // Console.WriteLine($"ceco {Ceco}, año {Year}");
            //ViewBag.Ceco = Ceco;
            ViewBag.Years = SystemMtpModel.YearsForMTP;
            ViewBag.Year = DateNow.Year.ToString();

            string token = Guid.NewGuid().ToString();

            TempData["UploadToken"] = token;

            ViewBag.UploadToken = token;

            return View();

        }

        //<summary>
        // HU23.1 - Importar MTP de con Cuentas y CECOS Upload
        // como sistema necesito almacenar el MTP de con Cuentas y CECOS
        //</summary> 
        [Authorize(Policy = "Policy_SystemMtpUserResponsibleAccounts")]
        [HttpPost("6d56caa6-3407-4050-a09a-adfa258a7de8")]
        public IActionResult SystemMtpUserResponsibleAccountsImportUpload(IFormFile file, int Year, string UploadToken = null)
        {

            if (UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return BadRequest("Formulario ya procesado o token no válido.");
            }
            if (Year < 2024 || UploadToken == null || UploadToken != TempData["UploadToken"]?.ToString())
            {
                return RedirectToAction("SystemMtpUserResponsibleAccounts", "SystemMtp");
            }


            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            // subida
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha subido ningún archivo");
            }

            // Leer el archivo Excel

            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);

                var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                var dataTable = new DataTable();

                // Recorrer las filas y columnas para leer los datos

                string cellValue01 = worksheet.Cell(1, 1).Value.ToString(); // gerencia
                string cellValue02 = worksheet.Cell(1, 2).Value.ToString(); // ceco
                string cellValue03 = worksheet.Cell(1, 3).Value.ToString(); // nombre del ceco
                string cellValue04 = worksheet.Cell(1, 4).Value.ToString(); // clasificación
                string cellValue05 = worksheet.Cell(1, 5).Value.ToString(); // cl.coste
                string cellValue06 = worksheet.Cell(1, 6).Value.ToString(); // denom.clase de coste
                string cellValue07 = worksheet.Cell(1, 7).Value.ToString(); // responsable

                string cellValue08 = worksheet.Cell(1, 8).Value.ToString(); // enero
                string cellValue09 = worksheet.Cell(1, 9).Value.ToString(); // febrero
                string cellValue10 = worksheet.Cell(1, 10).Value.ToString(); // marzo
                string cellValue11 = worksheet.Cell(1, 11).Value.ToString(); // abril
                string cellValue12 = worksheet.Cell(1, 12).Value.ToString(); // mayo
                string cellValue13 = worksheet.Cell(1, 13).Value.ToString();// junio
                string cellValue14 = worksheet.Cell(1, 14).Value.ToString();// julio
                string cellValue15 = worksheet.Cell(1, 15).Value.ToString();// agosto
                string cellValue16 = worksheet.Cell(1, 16).Value.ToString();// septiembre
                string cellValue17 = worksheet.Cell(1, 17).Value.ToString();// octubre
                string cellValue18 = worksheet.Cell(1, 18).Value.ToString();// noviembre
                string cellValue19 = worksheet.Cell(1, 19).Value.ToString();// diciembre

                if (
                    cellValue01 == "GERENCIA" &&
                    cellValue02 == "CECO" &&
                    cellValue03 == "NOMBRE DEL CECO" &&
                    cellValue04 == "CLASIFICACIÓN" &&
                    cellValue05 == "Cl.COSTE" &&
                    cellValue06 == "DENOM.CLASE DE COSTE" &&
                    cellValue07 == "RESPONSABLE" &&
                    cellValue08 == "ENERO" &&
                    cellValue09 == "FEBRERO" &&
                    cellValue10 == "MARZO" &&
                    cellValue11 == "ABRIL" &&
                    cellValue12 == "MAYO" &&
                    cellValue13 == "JUNIO" &&
                    cellValue14 == "JULIO" &&
                    cellValue15 == "AGOSTO" &&
                    cellValue16 == "SEPTIEMBRE" &&
                    cellValue17 == "OCTUBRE" &&
                    cellValue18 == "NOVIEMBRE" &&
                    cellValue19 == "DICIEMBRE"
                    )
                {

                    bool firstRow = true;
                    //foreach (IXLRow row in worksheet.Rows())
                    var visibleRows = worksheet.RowsUsed(x => x.IsHidden == false);
                    foreach (IXLRow row in visibleRows)
                    {
                        if (firstRow)
                        {
                            foreach (IXLCell cell in row.Cells())
                            {
                                dataTable.Columns.Add(cell.Value.ToString());
                                Console.WriteLine(cell.Value.ToString());
                            }
                            dataTable.Columns.Add("YEAR");
                            dataTable.Columns.Add("USUARIO");
                            firstRow = false;
                        }
                        else
                        {
                            var dataRow = dataTable.NewRow();
                            int i = 0;
                            foreach (IXLCell cell in row.Cells(row.FirstCellUsed().Address.ColumnNumber, row.LastCellUsed().Address.ColumnNumber))
                            {
                                if (i == 0 || i == 1 || i == 2 || i == 3 || i == 5 || i == 6)
                                {
                                    dataRow[i] = cell.Value.ToString();
                                }
                                else
                                {
                                    if (i == 4 || i >= 7 || i < 19)
                                    {
                                        var columnaValor = cell.Value.ToString();
                                        if (double.TryParse(columnaValor.ToString(), out double numericValue))
                                        {
                                            dataRow[i] = numericValue;
                                        }
                                        else
                                        {
                                            dataRow[i] = 0;
                                        }
                                    }
                                }
                                i++;
                            }
                            dataRow["YEAR"] = Year;
                            dataRow["USUARIO"] = UserAD.UserName;
                            if (dataRow["RESPONSABLE"].ToString() != "ÁREA")
                            {
                                dataTable.Rows.Add(dataRow);
                            }
                        }
                    }

                    SystemMtpModel.VQSystemMtpUserMonitorAccountsUpload(dataTable);

                }
                else
                {
                    return BadRequest("La estructura del archivo no es correcta");
                }
            }


            TempData.Remove("UploadToken");

            return Ok("Archivo procesado correctamente");


        }

        //<summary>
        // HU24 - Actualizar MTP de con Cuentas y CECOS
        // como  responsable de cuentas necesito actualizar el MTP de con Cuentas y CECOS
        //</summary> 
        [Authorize(Policy = "Policy_SystemMtpUserResponsibleAccounts")]
        [HttpPost("128fa1ba-08c6-4ccf-a94e-35593c447727")]
        public string SystemMtpUserResponsibleAccountsByCecoAndYearUpdate(string jsonEstandar)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            // Console.WriteLine($"json: {jsonEstandar}");

            SystemMtpAccountDeclaredUpdate _smadu = JsonSerializer.Deserialize<SystemMtpAccountDeclaredUpdate>(jsonEstandar);
            _smadu.Usuario = UserAD.UserName;
            //Console.WriteLine($"jsonEstandar : {jsonEstandar}");

            SystemMtpModel obM = new();
            if (1 == obM.VQspSystemMtpAccountDeclaredUpdate(_smadu))
            {
                respuesta.estado = "ok";
                respuesta.msg = "Datos Almacenados";
            }


            return (string)JsonSerializer.Serialize(respuesta);
        }



        #endregion

        //<summary>
        // HU25 - Visualizar Responsables de Cuentas y CECOS
        // como usuario necesito visualizar los responsables de cuentas y cecos
        //</summary> 
        [Authorize(Policy = "Policy_SystemMtp")]
        [HttpGet("bb08e4be-4967-4c90-a0cb-34593089e5b4")]
        public IActionResult SystemMtpResponsiblesAccountList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            // Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;

            var objM = new SystemMtpModel();
            List<VQSystemMtpResponsiblesAccount> _smra = new();
            _smra = objM.VQspSystemMtpResponsiblesAccountList();

            ViewBag.Op = _smra;


            return View();

        }

        //<summary>
        // HU26 - Visualizar Centros de Costos
        // como usuario necesito visualizar los centros de costos
        //</summary> 
        [Authorize(Policy = "Policy_SystemMtp")]
        [HttpGet("c32388fb-4a08-422b-b167-97c268083b54")]
        public IActionResult SystemMtpResponsiblesCecosList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.User = UserAD;



            var objM = new SystemMtpModel();

            List<VQSystemMtpUser> _smu = new List<VQSystemMtpUser>();
            _smu = objM.VQspSystemMtpUserList();
            ViewBag.Op = _smu;
            return View();

        }

        //<summary>
        // HU27 - Visualizar Cuentas
        // como usuario necesito visualizar las cuentas
        //</summary> 
        [Authorize(Policy = "Policy_SystemMtp")]
        [HttpGet("81ad336f-b68c-415f-8572-dedfeaac58d2")]
        public IActionResult SystemMtpAccountList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            //Console.WriteLine($"ss {SistemasDelUsuario}");

            ViewBag.User = UserAD;

            ViewBag.Op = null;

            var objM = new SystemMtpModel();

            List<VQSystemMtpAccount> _smc = new();

            _smc = objM.VQspSystemMtpAccountList();

            if (_smc.Count > 0)
            {
                ViewBag.Op = _smc;
            }

            return View();

        }




    }



}
