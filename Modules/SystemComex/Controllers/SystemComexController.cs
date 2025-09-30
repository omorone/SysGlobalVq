using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Dynamic;
using WebApplicationPlanta.Models;
using WebApplicationPlanta.Repository;
using ClosedXML.Excel;
using System.IO;
using System.Globalization;
using System.Linq;
using static WebApplicationPlanta.Models.SystemComexModel;
using static WebApplicationPlanta.Models.SystemComexComercialInvoiceModel;



namespace WebApplicationPlanta.Controllers
{
    public class SystemComexController : Controller
    {

        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();

        private readonly SystemComexRepository _repositorio = new();

        private readonly SystemComexComercialInvoiceRepository _repository = new();
        private readonly SystemComexComercialInvoiceRepository _rci = new();


        CultureInfo chile = new CultureInfo("es-CL");

        [Authorize(Policy = "Policy_SystemComex")]
        [HttpGet("29f91eae-5d2f-44fa-9d0c-bc9e8c48f8e4")]
        public IActionResult Index()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            return View();
        }

        #region "Despachos Innova SNP"

        [Authorize(Policy = "Policy_SystemComexDespachosInnovaSnp")]
        [HttpGet("510a7f5d-95db-43ec-afa4-17abfe28640a")]
        public IActionResult SystemComexDespachosInnovaSnp()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            return View();
        }

        [Authorize(Policy = "Policy_SystemComexDespachosInnovaSnp")]
        [HttpPost("cdf486b1-5d28-4a32-a7f1-cd04bcabed4b")]
        public IActionResult SystemComexDespachosInnovaSnpDownload(string cajas)
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            if (string.IsNullOrEmpty(cajas))
            {
                return BadRequest("No se proporcionaron cajas para la búsqueda.");
            }
            string[] lines = cajas.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            string result = string.Join(",", lines);


            var DespachosEncontrados = _repositorio.SystemComexDispatchSnp(result);

            Console.WriteLine("DespachosEncontrados");
            Console.WriteLine(DespachosEncontrados.Count);
            Console.WriteLine(DespachosEncontrados);

            if (DespachosEncontrados.Count > 0)
            {

                using (var woorkbook = new XLWorkbook())
                {
                    var WorksheetKg = woorkbook.Worksheets.Add("Hoja1");
                    WorksheetKg.Cell(1, 1).Value = "Caja"; // A
                    WorksheetKg.Cell(1, 2).Value = "Fecha Despacho"; // B
                    WorksheetKg.Cell(1, 3).Value = "Guía"; // C
                    WorksheetKg.Cell(1, 4).Value = "NDeclProd"; // D
                    WorksheetKg.Cell(1, 5).Value = "NDeclDesp"; // E
                    WorksheetKg.Cell(1, 6).Value = "Fecha Empaque"; // F
                    WorksheetKg.Cell(1, 7).Value = "Lote"; // G
                    WorksheetKg.Cell(1, 8).Value = "Production Date"; // H
                    WorksheetKg.Cell(1, 9).Value = "Producto Snp"; // I
                    WorksheetKg.Cell(1, 10).Value = "Producto"; // J
                    WorksheetKg.Cell(1, 11).Value = "Material"; // K
                    WorksheetKg.Cell(1, 12).Value = "Piezas"; // L
                    WorksheetKg.Cell(1, 13).Value = "Peso Etiqueta"; // M
                    WorksheetKg.Cell(1, 14).Value = "Peso Etiqueta Tonelada"; // N
                    WorksheetKg.Cell(1, 15).Value = "Peso Neto KG"; // O
                    WorksheetKg.Cell(1, 16).Value = "Fecha Elaboración"; // P
                    WorksheetKg.Cell(1, 17).Value = "LotePrinc"; // Q
                    WorksheetKg.Cell(1, 18).Value = "Centro Act"; // R

                    int row = 2;
                    foreach (var despacho in DespachosEncontrados)
                    {
                        WorksheetKg.Cell(row, 1).Value = despacho.Caja;
                        WorksheetKg.Cell(row, 2).Value = despacho.FechaDespacho;
                        WorksheetKg.Cell(row, 3).Value = string.IsNullOrEmpty(despacho.Guia) ? 0 : Convert.ToInt64(despacho.Guia);
                        WorksheetKg.Cell(row, 4).Value = despacho.NDeclProd;
                        WorksheetKg.Cell(row, 5).Value = despacho.NDeclDesp;
                        WorksheetKg.Cell(row, 6).Value = despacho.FechaEmpaque;
                        WorksheetKg.Cell(row, 7).Value = despacho.Lote;
                        WorksheetKg.Cell(row, 8).Value = despacho.ProductionDate;
                        WorksheetKg.Cell(row, 9).Value = string.IsNullOrEmpty(despacho.ProductoSnp) ? 0 : Convert.ToInt64(despacho.ProductoSnp);
                        WorksheetKg.Cell(row, 10).Value = despacho.Producto;
                        WorksheetKg.Cell(row, 11).Value = despacho.Material;
                        WorksheetKg.Cell(row, 12).Value = string.IsNullOrEmpty(despacho.Piezas) ? 0 : Convert.ToInt32(despacho.Piezas);
                        WorksheetKg.Cell(row, 13).Value = Math.Round(Convert.ToDecimal(despacho.PesoEtiqueta), 2);
                        WorksheetKg.Cell(row, 14).Value = Math.Round(Convert.ToDecimal(despacho.PesoEtiqueta) / 1000, 5);
                        WorksheetKg.Cell(row, 15).Value = Math.Round(Convert.ToDecimal(despacho.PesoNetoKG), 2);
                        WorksheetKg.Cell(row, 16).Value = despacho.FechaElaboracion;
                        WorksheetKg.Cell(row, 17).Value = despacho.LotePrinc;
                        WorksheetKg.Cell(row, 18).Value = despacho.CentroAct;

                        row++;

                    }

                    //WorksheetKg.Columns().AdjustToContents();

                    var tableRange = WorksheetKg.Range($"A1:R{row - 1}").CreateTable().Resize($"A1:R{row - 1}");

                    var excelFile = new MemoryStream();
                    woorkbook.SaveAs(excelFile);
                    excelFile.Position = 0;
                    return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Despachos-{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx");
                }
            }

            return Ok("No encontramos resultados para la búsqueda");

        }

        #endregion


        [Authorize(Policy = "Policy_ComexMonitor")]
        [HttpGet("cf876bf5-e3ce-4eaf-b349-a2a4eab70c7c")]
        public IActionResult ComexMonitor()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            return View();
        }

        [Authorize(Policy = "Policy_ComexMonitor")]
        [HttpPost("f74eb61a-1911-4317-a0ad-5a57e6bccbbc")]
        public IActionResult ComexMonitorFind(string jsonEntregas)
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var entregas = _repositorio.SystemComexDispatchComex(jsonEntregas);

            string ca = JsonConvert.SerializeObject(entregas);


            if (entregas.Count == 0)
                return NotFound();
            return Json(new { estado = ((entregas.Count > 0) ? "ok" : "error"), data = ca });

        }

        [Authorize(Policy = "Policy_SystemComexCommercialInvoice")]
        [HttpGet("46b8b285-417b-486a-9f95-1461194dee44/{Invoice?}")]
        public IActionResult SystemComexCommercialInvoice(string Invoice)
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            SystemComexComercialInvoiceUpdateDto InvoiceDataUpdate = new SystemComexComercialInvoiceUpdateDto();

            ViewBag.InvoiceCount = 0;

            if (!string.IsNullOrEmpty(Invoice))
            {

                var entregas = _rci.SystemComexComercialInvoice(Invoice);

                // Console.WriteLine("entregas");
                // Console.WriteLine(entregas.Count);

                if (entregas.Count > 0)
                {
                    ViewBag.InvoiceCount = entregas.Count;

                    decimal TotalCases = 0.00m;

                    // KG
                    decimal TotalNetWeightKgs = 0.00m;
                    decimal TotalGrossWeightKgs = 0.00m;
                    decimal TotalTotalUSDKg = 0.00m;

                    // LB
                    decimal TotalNetWeightLbs = 0.00m;
                    decimal TotalGrossWeightLbs = 0.00m;
                    decimal TotalTotalUSDLbs = 0.00m;

                    // TOTALES
                    foreach (var entrega in entregas.OrderByDescending(e => e.TotalUSDKg).ToList())
                    {
                        TotalCases += entrega.Cases;

                        TotalNetWeightKgs += entrega.QuantityKg;
                        TotalTotalUSDKg += entrega.TotalUSDKg;
                        TotalGrossWeightKgs += entrega.GrossWeightKg;

                        TotalNetWeightLbs += entrega.QuantityLb;
                        TotalTotalUSDLbs += entrega.TotalUSDLb;
                        TotalGrossWeightLbs += entrega.GrossWeightLb;
                    }


                    // DTO PARA ACTAULIZAR DATOS DEL INVOICE

                    InvoiceDataUpdate.Invoice = Invoice;
                    InvoiceDataUpdate.ApplicantImporterName = entregas[0].ApplicantImporterName;
                    InvoiceDataUpdate.ApplicantImporterAddress = entregas[0].ApplicantImporterAddress;
                    InvoiceDataUpdate.ApplicantImporterPhone = entregas[0].ApplicantImporterPhone;
                    InvoiceDataUpdate.ApplicantImporterFax = entregas[0].ApplicantImporterFax;
                    InvoiceDataUpdate.ApplicantImporterEmail = entregas[0].ApplicantImporterEmail;
                    InvoiceDataUpdate.NotifyName = entregas[0].NotifyName;
                    InvoiceDataUpdate.NotifyAddress = entregas[0].NotifyAddress;
                    InvoiceDataUpdate.NotifyPhone = entregas[0].NotifyPhone;
                    InvoiceDataUpdate.NotifyFax = entregas[0].NotifyFax;
                    InvoiceDataUpdate.NotifyEmail = entregas[0].NotifyEmail;
                    InvoiceDataUpdate.PortOfLoading = entregas[0].PortOfLoading;
                    InvoiceDataUpdate.ContractNumber = entregas[0].ContractNumber;
                    InvoiceDataUpdate.BillOfLadingAirWayBill = entregas[0].BillOfLadingAirWayBill;
                    InvoiceDataUpdate.ContainerNumber = entregas[0].ContainerNumber;
                    InvoiceDataUpdate.ForTransportation = entregas[0].ForTransportation;
                    InvoiceDataUpdate.KindOfPrice = entregas[0].KindOfPrice;
                    InvoiceDataUpdate.MnVueloShipFlight = entregas[0].MnVueloShipFlight;
                    InvoiceDataUpdate.Seal = entregas[0].Seal;
                    InvoiceDataUpdate.InvoiceDateFrom = entregas[0].InvoiceDateFrom;
                    InvoiceDataUpdate.Observations = entregas[0].Observations;
                    InvoiceDataUpdate.BoardingInstructions = entregas[0].BoardingInstructions;

                    ViewBag.InvoiceDataUpdate = InvoiceDataUpdate;

                }
            }

            ViewBag.Invoice = Invoice;
            ViewBag.InvoiceDataUpdate = InvoiceDataUpdate;

            return View();

        }

        [Authorize(Policy = "Policy_SystemComexCommercialInvoice")]
        [HttpGet("912b0038-ce42-4a11-aedd-82e483d486fa/{Invoice?}")]
        public IActionResult SystemComexCommercialInvoiceDownload(string Invoice)
        {


            var user = HttpContext.User;

            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;


            if (!string.IsNullOrEmpty(Invoice))
            {

                var entregas = _rci.SystemComexComercialInvoice(Invoice);

                decimal TotalCases = 0.00m;

                // KG
                decimal TotalNetWeightKgs = 0.00m;
                decimal TotalGrossWeightKgs = 0.00m;
                decimal TotalTotalUSDKg = 0.00m;

                // LB
                decimal TotalNetWeightLbs = 0.00m;
                decimal TotalGrossWeightLbs = 0.00m;
                decimal TotalTotalUSDLbs = 0.00m;

                // TOTALES
                foreach (var entrega in entregas)
                {
                    TotalCases += entrega.Cases;
                    TotalNetWeightKgs += entrega.QuantityKg;
                    TotalTotalUSDKg += entrega.TotalUSDKg;
                    TotalGrossWeightKgs += entrega.GrossWeightKg;
                    TotalNetWeightLbs += entrega.QuantityLb;
                    TotalTotalUSDLbs += entrega.TotalUSDLb;
                    TotalGrossWeightLbs += entrega.GrossWeightLb;
                }

                //
                // mapear los atributos del documento invoice
                //
                var DocumentoInvoiceData = new SystemComexComercialInvoiceDto();
                var firstEntrega = entregas[0];

                DocumentoInvoiceData.InvoiceDateFrom = firstEntrega.InvoiceDateFrom;
                DocumentoInvoiceData.OurRefNumber = firstEntrega.OurRefNumber;
                DocumentoInvoiceData.ApplicantImporterName = firstEntrega.ApplicantImporterName;
                DocumentoInvoiceData.ApplicantImporterAddress = firstEntrega.ApplicantImporterAddress;
                DocumentoInvoiceData.ApplicantImporterPhone = firstEntrega.ApplicantImporterPhone;
                DocumentoInvoiceData.ApplicantImporterFax = firstEntrega.ApplicantImporterFax;
                DocumentoInvoiceData.ApplicantImporterEmail = firstEntrega.ApplicantImporterEmail;
                DocumentoInvoiceData.NotifyName = firstEntrega.NotifyName;
                DocumentoInvoiceData.NotifyAddress = firstEntrega.NotifyAddress;
                DocumentoInvoiceData.NotifyPhone = firstEntrega.NotifyPhone;
                DocumentoInvoiceData.NotifyFax = firstEntrega.NotifyFax;
                DocumentoInvoiceData.NotifyEmail = firstEntrega.NotifyEmail;
                DocumentoInvoiceData.PortOfLoading = firstEntrega.PortOfLoading;
                DocumentoInvoiceData.ContractNumber = firstEntrega.ContractNumber;
                DocumentoInvoiceData.BillOfLadingAirWayBill = firstEntrega.BillOfLadingAirWayBill;
                DocumentoInvoiceData.ContainerNumber = firstEntrega.ContainerNumber;
                DocumentoInvoiceData.ForTransportation = firstEntrega.ForTransportation;
                DocumentoInvoiceData.KindOfPrice = firstEntrega.KindOfPrice;
                DocumentoInvoiceData.MnVueloShipFlight = firstEntrega.MnVueloShipFlight;
                DocumentoInvoiceData.Seal = firstEntrega.Seal;
                DocumentoInvoiceData.InvoiceDateFrom = firstEntrega.InvoiceDateFrom;
                DocumentoInvoiceData.Observations = firstEntrega.Observations;
                DocumentoInvoiceData.BoardingInstructions = firstEntrega.BoardingInstructions;
                DocumentoInvoiceData.LoadingPlacePlace = firstEntrega.LoadingPlacePlace;
                DocumentoInvoiceData.PortOfShipmentSailingDate = firstEntrega.PortOfShipmentSailingDate;
                DocumentoInvoiceData.CargoDestinationDate = firstEntrega.CargoDestinationDate;
                DocumentoInvoiceData.PriceTerms = firstEntrega.PriceTerms;
                DocumentoInvoiceData.Incoterms = firstEntrega.Incoterms;
                DocumentoInvoiceData.WayToPay = firstEntrega.WayToPay;
                DocumentoInvoiceData.Sellos = firstEntrega.Sellos;
                DocumentoInvoiceData.Guia = firstEntrega.Guia;
                DocumentoInvoiceData.Naviera = firstEntrega.Naviera;
                DocumentoInvoiceData.MotoNave = firstEntrega.MotoNave;
                DocumentoInvoiceData.Temperature = firstEntrega.Temperature;
                DocumentoInvoiceData.Booking = firstEntrega.Booking;
                DocumentoInvoiceData.Instruction = firstEntrega.Instruction;
                DocumentoInvoiceData.CargoDestinationPlace = firstEntrega.CargoDestinationPlace;



                //
                // header de documentos mercantiles
                //

                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/comex/Imagen2.jpg");
                var imagePath2 = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/comex/Imagen1.png");

                var CompanyName = "PRODUCTOS DEL MAR VENTISQUEROS S.A.";
                var CompanyAdress1 = "CHINQUIHUE KM 14 S N SECTOR BAHIA CHINCUI,";
                var CompanyAdress2 = "PUERTO MONTT, REGION DE LOS LAGOS, CHILE.";
                const string CellRange = "C1:C3";


                //
                // xlsx
                //
                using (var woorkbook = new XLWorkbook())
                {

                    #region "Commercial Invoice KG"

                    var WorksheetKg = woorkbook.Worksheets.Add("Commercial Invoice KG");

                    WorksheetKg.AddPicture(imagePath).MoveTo(WorksheetKg.Cell(1, 1)).Scale(0.8);

                    WorksheetKg.Cell(1, 3).Value = CompanyName;
                    WorksheetKg.Cell(2, 3).Value = CompanyAdress1;
                    WorksheetKg.Cell(3, 3).Value = CompanyAdress2;
                    WorksheetKg.Cells(CellRange).Style.Font.SetFontSize(9);

                    WorksheetKg.Cell(1, 8).Value = "Commercial Invoice";
                    WorksheetKg.Cell(1, 8).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(2, 8).Value = Invoice;
                    WorksheetKg.Cell(2, 8).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(2, 8).Style.Font.Bold = true;

                    WorksheetKg.Cell(5, 1).Value = "COMMERCIAL INVOICE";
                    WorksheetKg.Cell(5, 1).Style.Font.SetFontSize(12);
                    WorksheetKg.Cell(5, 1).Style.Font.FontColor = XLColor.Blue;
                    WorksheetKg.Cell(5, 1).Style.Font.Bold = true;

                    //
                    // DETALLE - COMERCIAL INVOICE KG
                    //
                    // 1- DATE FROM
                    WorksheetKg.Cell(7, 1).Value = "Date From";
                    WorksheetKg.Cell(7, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(7, 1).Style.Font.Bold = true;

                    WorksheetKg.Cell(7, 2).Value = DocumentoInvoiceData.InvoiceDateFrom;
                    WorksheetKg.Cell(7, 2).Style.Font.SetFontSize(9);

                    // 2 - OUR REF N°
                    WorksheetKg.Cell(7, 5).Value = "Our Ref N°";
                    WorksheetKg.Cell(7, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(7, 5).Style.Font.Bold = true;

                    WorksheetKg.Cell(7, 6).Value = DocumentoInvoiceData.OurRefNumber;
                    WorksheetKg.Cell(7, 6).Style.Font.SetFontSize(9);

                    // 3 - APPLICANT / IMPORTER
                    WorksheetKg.Cell(8, 1).Value = "Applicant / Importer";
                    WorksheetKg.Cell(8, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(8, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(8, 1, 8, 4).Merge();

                    WorksheetKg.Cell(9, 1).Value = DocumentoInvoiceData.ApplicantImporterName;
                    WorksheetKg.Cell(9, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(9, 1, 9, 4).Merge();

                    WorksheetKg.Cell(10, 1).Value = DocumentoInvoiceData.ApplicantImporterAddress;
                    WorksheetKg.Cell(10, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(10, 1, 10, 4).Merge();
                    WorksheetKg.Cell(10, 1).Style.Alignment.WrapText = true;
                    WorksheetKg.Row(10).Height = WorksheetKg.Cell(10, 1).GetValue<string>().Length > 50 ? 30 : 15;

                    WorksheetKg.Cell(11, 1).Value = DocumentoInvoiceData.ApplicantImporterPhone;
                    WorksheetKg.Cell(11, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(11, 1, 11, 4).Merge();

                    WorksheetKg.Cell(12, 1).Value = DocumentoInvoiceData.ApplicantImporterFax;
                    WorksheetKg.Cell(12, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(12, 1, 12, 4).Merge();

                    WorksheetKg.Cell(13, 1).Value = DocumentoInvoiceData.ApplicantImporterEmail;
                    WorksheetKg.Cell(13, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(13, 1, 13, 4).Merge();


                    // 4 - Notify
                    WorksheetKg.Cell(8, 5).Value = "Notify";
                    WorksheetKg.Cell(8, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(8, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(8, 5, 8, 9).Merge();

                    WorksheetKg.Cell(9, 5).Value = DocumentoInvoiceData.NotifyName;
                    WorksheetKg.Cell(9, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(9, 5, 9, 9).Merge();

                    WorksheetKg.Cell(10, 5).Value = DocumentoInvoiceData.NotifyAddress;
                    WorksheetKg.Cell(10, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(10, 5, 10, 9).Merge();

                    WorksheetKg.Cell(11, 5).Value = DocumentoInvoiceData.NotifyPhone;
                    WorksheetKg.Cell(11, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(11, 5, 11, 9).Merge();

                    WorksheetKg.Cell(12, 5).Value = DocumentoInvoiceData.NotifyFax;
                    WorksheetKg.Cell(12, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(12, 5, 12, 9).Merge();

                    WorksheetKg.Cell(13, 5).Value = DocumentoInvoiceData.NotifyEmail;
                    WorksheetKg.Cell(13, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(13, 5, 13, 9).Merge();


                    #region "Fila 14"
                    // 5 - PORT OF LOADING
                    WorksheetKg.Cell(14, 1).Value = "Port of Loading";
                    WorksheetKg.Cell(14, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(14, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(14, 1, 14, 2).Merge();

                    WorksheetKg.Cell(14, 3).Value = DocumentoInvoiceData.PortOfLoading;
                    WorksheetKg.Cell(14, 3).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(14, 3, 14, 4).Merge();

                    // 6 - FOR TRANSPORTATION TO
                    WorksheetKg.Cell(14, 5).Value = "For Transportation To";
                    WorksheetKg.Cell(14, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(14, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(14, 5, 14, 6).Merge();

                    WorksheetKg.Cell(14, 7).Value = DocumentoInvoiceData.ForTransportation;
                    WorksheetKg.Cell(14, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(14, 7, 14, 9).Merge();
                    #endregion

                    #region "Fila 15"
                    // 7 - CONTRACT NUMBER
                    WorksheetKg.Cell(15, 1).Value = "Contract Number";
                    WorksheetKg.Cell(15, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(15, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(15, 1, 15, 2).Merge();

                    WorksheetKg.Cell(15, 3).Value = DocumentoInvoiceData.ContractNumber;
                    WorksheetKg.Cell(15, 3).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(15, 3, 15, 4).Merge();

                    // 8 - kind Of Price
                    WorksheetKg.Cell(15, 5).Value = "Kind Of Price";
                    WorksheetKg.Cell(15, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(15, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(15, 5, 15, 6).Merge();

                    WorksheetKg.Cell(15, 7).Value = DocumentoInvoiceData.KindOfPrice;
                    WorksheetKg.Cell(15, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(15, 7, 15, 9).Merge();
                    #endregion

                    #region "Fila 16"
                    // 9 - Bill of Lading / Air WayBill
                    WorksheetKg.Cell(16, 1).Value = "Bill of Lading / Air WayBill";
                    WorksheetKg.Cell(16, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(16, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(16, 1, 16, 2).Merge();

                    WorksheetKg.Cell(16, 3).Value = DocumentoInvoiceData.BillOfLadingAirWayBill;
                    WorksheetKg.Cell(16, 3).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(16, 3, 16, 4).Merge();

                    // 10 - MN Vuelo / Ship-Flight
                    WorksheetKg.Cell(16, 5).Value = "MN Vuelo / Ship-Flight";
                    WorksheetKg.Cell(16, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(16, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(16, 5, 16, 6).Merge();

                    WorksheetKg.Cell(16, 7).Value = DocumentoInvoiceData.MnVueloShipFlight;
                    WorksheetKg.Cell(16, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(16, 7, 16, 9).Merge();
                    #endregion

                    #region "Fila 17"
                    // 11 - CONTAINER NUMBER
                    WorksheetKg.Cell(17, 1).Value = "Container Number";
                    WorksheetKg.Cell(17, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(17, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(17, 1, 17, 2).Merge();

                    WorksheetKg.Cell(17, 3).Value = DocumentoInvoiceData.ContainerNumber;
                    WorksheetKg.Cell(17, 3).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(17, 3, 17, 4).Merge();

                    // 12 - SEAL
                    WorksheetKg.Cell(17, 5).Value = "Seal";
                    WorksheetKg.Cell(17, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(17, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(17, 5, 17, 6).Merge();

                    WorksheetKg.Cell(17, 7).Value = DocumentoInvoiceData.Seal;
                    WorksheetKg.Cell(17, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(17, 7, 17, 9).Merge();
                    #endregion

                    #region "Fila 18"
                    // 13 - Net Weight (Kgs)
                    WorksheetKg.Cell(18, 1).Value = "Net Weight (Kgs)";
                    WorksheetKg.Cell(18, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(18, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(18, 1, 18, 2).Merge();

                    WorksheetKg.Cell(18, 3).Value = TotalNetWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetKg.Cell(18, 3).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(18, 3, 18, 4).Merge();

                    // 14 - Gross Weight (Kgs)
                    WorksheetKg.Cell(18, 5).Value = "Gross Weight (Kgs)";
                    WorksheetKg.Cell(18, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(18, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(18, 5, 18, 6).Merge();

                    WorksheetKg.Cell(18, 7).Value = TotalGrossWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetKg.Cell(18, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(18, 7, 18, 9).Merge();
                    #endregion

                    #region "Fila 19"
                    // 15 - Total Cases
                    WorksheetKg.Cell(19, 1).Value = "Total Cases";
                    WorksheetKg.Cell(19, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(19, 1).Style.Font.Bold = true;
                    WorksheetKg.Range(19, 1, 19, 2).Merge();

                    WorksheetKg.Cell(19, 3).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetKg.Cell(19, 3).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(19, 3, 19, 4).Merge();

                    // 16 - Price Terms
                    WorksheetKg.Cell(19, 5).Value = "Price Terms";
                    WorksheetKg.Cell(19, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(19, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(19, 5, 19, 6).Merge();

                    WorksheetKg.Cell(19, 7).Value = DocumentoInvoiceData.PriceTerms;
                    WorksheetKg.Cell(19, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(19, 7, 19, 9).Merge();
                    #endregion

                    #region "Fila 20"
                    // 17 - INCOTERMS
                    WorksheetKg.Cell(20, 5).Value = "Incoterms";
                    WorksheetKg.Cell(20, 5).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(20, 5).Style.Font.Bold = true;
                    WorksheetKg.Range(20, 5, 20, 6).Merge();

                    WorksheetKg.Cell(20, 7).Value = DocumentoInvoiceData.Incoterms;
                    WorksheetKg.Cell(20, 7).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(20, 7, 20, 9).Merge();
                    #endregion

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO
                    //
                    var MatrizInicioKgs = 22;
                    WorksheetKg.Cell(MatrizInicioKgs, 1).Value = "Quantity \n (Net KGS)";
                    WorksheetKg.Cell(MatrizInicioKgs, 1).Style.Font.Bold = true;
                    WorksheetKg.Cell(MatrizInicioKgs, 2).Value = "Commodity Description)";
                    WorksheetKg.Cell(MatrizInicioKgs, 2).Style.Font.Bold = true;
                    WorksheetKg.Range(MatrizInicioKgs, 2, MatrizInicioKgs, 6).Merge();
                    WorksheetKg.Cell(MatrizInicioKgs, 7).Value = "Cases";
                    WorksheetKg.Cell(MatrizInicioKgs, 7).Style.Font.Bold = true;
                    WorksheetKg.Cell(MatrizInicioKgs, 8).Value = "Unit Price \n (USD / KG)";
                    WorksheetKg.Cell(MatrizInicioKgs, 8).Style.Font.Bold = true;
                    WorksheetKg.Cell(MatrizInicioKgs, 9).Value = "Total \n USD";
                    WorksheetKg.Cell(MatrizInicioKgs, 9).Style.Font.Bold = true;

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO - ESTILOS
                    //
                    var RangoDetalleEncabezado = WorksheetKg.Range($"A{MatrizInicioKgs}:I9");
                    RangoDetalleEncabezado.Style.Alignment.WrapText = true;
                    RangoDetalleEncabezado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleEncabezado.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    int RowKgs = MatrizInicioKgs + 1;

                    var entregasKgs = entregas.OrderByDescending(e => e.TotalUSDKg).ToList();
                    foreach (var entrega in entregasKgs)
                    {
                        WorksheetKg.Cell(RowKgs, 1).Value = entrega.QuantityKg.ToString("C2", chile).Replace("$", "");
                        WorksheetKg.Cell(RowKgs, 2).Value = entrega.CommodityDescription;
                        WorksheetKg.Range(RowKgs, 2, RowKgs, 6).Merge();
                        WorksheetKg.Cell(RowKgs, 7).Value = entrega.Cases;
                        WorksheetKg.Cell(RowKgs, 8).Value = entrega.UnitPriceKg.ToString("C2", chile);
                        WorksheetKg.Cell(RowKgs, 9).Value = entrega.TotalUSDKg.ToString("C2", chile);
                        RowKgs++;
                    }

                    var RangoDetalleDetalle = WorksheetKg.Cells($"A{MatrizInicioKgs}:I{RowKgs}");
                    RangoDetalleDetalle.Style.Font.SetFontSize(8).Border.OutsideBorder = XLBorderStyleValues.Thin;
                    RangoDetalleDetalle.Style.Alignment.WrapText = true;
                    RangoDetalleDetalle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleDetalle.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

                    // TOTALES
                    WorksheetKg.Cell(RowKgs, 1).Value = TotalNetWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetKg.Cell(RowKgs, 7).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetKg.Cell(RowKgs, 9).Value = TotalTotalUSDKg.ToString("C2", chile);
                    WorksheetKg.Range(RowKgs, 2, RowKgs, 6).Merge();

                    // Observaciones
                    RowKgs++;
                    RowKgs++;

                    WorksheetKg.Cell(RowKgs, 1).Value = "Observations";
                    WorksheetKg.Cell(RowKgs, 1).Style.Font.Bold = true;
                    WorksheetKg.Cell(RowKgs, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Range(RowKgs, 1, RowKgs, 9).Merge();

                    RowKgs++;
                    WorksheetKg.Cell(RowKgs, 1).Value = DocumentoInvoiceData.Observations;
                    WorksheetKg.Cell(RowKgs, 1).Style.Font.SetFontSize(9);
                    WorksheetKg.Cell(RowKgs, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    WorksheetKg.Range(RowKgs, 1, RowKgs, 9).Merge();
                    WorksheetKg.Row(RowKgs).Height = WorksheetKg.Cell(RowKgs, 1).GetValue<string>().Split('\n').Length * 15;


                    // Segunda Imagen 
                    RowKgs++;
                    RowKgs++;
                    RowKgs++;
                    WorksheetKg.AddPicture(imagePath2).MoveTo(WorksheetKg.Cell(RowKgs, 1)).Scale(0.2);

                    // ajustar el alto de las filas
                    //WorksheetKg.Rows().AdjustToContents();

                    #endregion

                    #region "Commercial Invoice LB"

                    var WorksheetLb = woorkbook.Worksheets.Add("Commercial Invoice LB");

                    WorksheetLb.AddPicture(imagePath).MoveTo(WorksheetLb.Cell(1, 1)).Scale(0.8);
                    WorksheetLb.Cell(1, 3).Value = CompanyName;
                    //WorksheetLb.Cell(2, 3).Value = CompanyId;
                    WorksheetLb.Cell(2, 3).Value = CompanyAdress1;
                    WorksheetLb.Cell(3, 3).Value = CompanyAdress2;
                    WorksheetLb.Cells(CellRange).Style.Font.SetFontSize(9);
                    WorksheetLb.Cells(CellRange).Style.Font.SetFontSize(9);


                    WorksheetLb.Cell(1, 8).Value = "Commercial Invoice";
                    WorksheetLb.Cell(1, 8).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(2, 8).Value = Invoice;
                    WorksheetLb.Cell(2, 8).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(2, 8).Style.Font.Bold = true;

                    WorksheetLb.Cell(5, 1).Value = "COMMERCIAL INVOICE";
                    WorksheetLb.Cell(5, 1).Style.Font.SetFontSize(12);
                    WorksheetLb.Cell(5, 1).Style.Font.FontColor = XLColor.Blue;
                    WorksheetLb.Cell(5, 1).Style.Font.Bold = true;

                    // DETALLE - COMERCIAL INVOICE LB
                    // 1- DATE FROM
                    WorksheetLb.Cell(7, 1).Value = "Date From";
                    WorksheetLb.Cell(7, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(7, 1).Style.Font.Bold = true;

                    WorksheetLb.Cell(7, 2).Value = DocumentoInvoiceData.InvoiceDateFrom;
                    WorksheetLb.Cell(7, 2).Style.Font.SetFontSize(9);

                    // 2 - OUR REF N°
                    WorksheetLb.Cell(7, 5).Value = "Our Ref N°";
                    WorksheetLb.Cell(7, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(7, 5).Style.Font.Bold = true;

                    WorksheetLb.Cell(7, 6).Value = DocumentoInvoiceData.OurRefNumber;
                    WorksheetLb.Cell(7, 6).Style.Font.SetFontSize(9);

                    // 3 - APPLICANT / IMPORTER
                    WorksheetLb.Cell(8, 1).Value = "Applicant / Importer";
                    WorksheetLb.Cell(8, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(8, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(8, 1, 8, 4).Merge();

                    WorksheetLb.Cell(9, 1).Value = DocumentoInvoiceData.ApplicantImporterName;
                    WorksheetLb.Cell(9, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(9, 1, 9, 4).Merge();

                    WorksheetLb.Cell(10, 1).Value = DocumentoInvoiceData.ApplicantImporterAddress;
                    WorksheetLb.Cell(10, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(10, 1, 10, 4).Merge();
                    WorksheetLb.Cell(10, 1).Style.Alignment.WrapText = true;
                    WorksheetLb.Row(10).Height = WorksheetLb.Cell(10, 1).GetValue<string>().Length > 50 ? 30 : 15;

                    WorksheetLb.Cell(11, 1).Value = DocumentoInvoiceData.ApplicantImporterPhone;
                    WorksheetLb.Cell(11, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(11, 1, 11, 4).Merge();

                    WorksheetLb.Cell(12, 1).Value = DocumentoInvoiceData.ApplicantImporterFax;
                    WorksheetLb.Cell(12, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(12, 1, 12, 4).Merge();

                    WorksheetLb.Cell(13, 1).Value = DocumentoInvoiceData.ApplicantImporterEmail;
                    WorksheetLb.Cell(13, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(13, 1, 13, 4).Merge();


                    // 4 - Notify
                    WorksheetLb.Cell(8, 5).Value = "Notify";
                    WorksheetLb.Cell(8, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(8, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(8, 5, 8, 9).Merge();

                    WorksheetLb.Cell(9, 5).Value = DocumentoInvoiceData.NotifyName;
                    WorksheetLb.Cell(9, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(9, 5, 9, 9).Merge();

                    WorksheetLb.Cell(10, 5).Value = DocumentoInvoiceData.NotifyAddress;
                    WorksheetLb.Cell(10, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(10, 5, 10, 9).Merge();

                    WorksheetLb.Cell(11, 5).Value = DocumentoInvoiceData.NotifyPhone;
                    WorksheetLb.Cell(11, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(11, 5, 11, 9).Merge();

                    WorksheetLb.Cell(12, 5).Value = DocumentoInvoiceData.NotifyFax;
                    WorksheetLb.Cell(12, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(12, 5, 12, 9).Merge();

                    WorksheetLb.Cell(13, 5).Value = DocumentoInvoiceData.NotifyEmail;
                    WorksheetLb.Cell(13, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(13, 5, 13, 9).Merge();


                    #region "Fila 14"
                    // 5 - PORT OF LOADING
                    WorksheetLb.Cell(14, 1).Value = "Port of Loading";
                    WorksheetLb.Cell(14, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(14, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(14, 1, 14, 2).Merge();

                    WorksheetLb.Cell(14, 3).Value = DocumentoInvoiceData.PortOfLoading;
                    WorksheetLb.Cell(14, 3).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(14, 3, 14, 4).Merge();

                    // 6 - FOR TRANSPORTATION TO
                    WorksheetLb.Cell(14, 5).Value = "For Transportation To";
                    WorksheetLb.Cell(14, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(14, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(14, 5, 14, 6).Merge();

                    WorksheetLb.Cell(14, 7).Value = DocumentoInvoiceData.ForTransportation;
                    WorksheetLb.Cell(14, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(14, 7, 14, 9).Merge();
                    #endregion

                    #region "Fila 15"
                    // 7 - CONTRACT NUMBER
                    WorksheetLb.Cell(15, 1).Value = "Contract Number";
                    WorksheetLb.Cell(15, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(15, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(15, 1, 15, 2).Merge();

                    WorksheetLb.Cell(15, 3).Value = DocumentoInvoiceData.ContractNumber;
                    WorksheetLb.Cell(15, 3).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(15, 3, 15, 4).Merge();

                    // 8 - kind Of Price
                    WorksheetLb.Cell(15, 5).Value = "Kind Of Price";
                    WorksheetLb.Cell(15, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(15, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(15, 5, 15, 6).Merge();

                    WorksheetLb.Cell(15, 7).Value = DocumentoInvoiceData.KindOfPrice;
                    WorksheetLb.Cell(15, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(15, 7, 15, 9).Merge();
                    #endregion

                    #region "Fila 16"
                    // 9 - Bill of Lading / Air WayBill
                    WorksheetLb.Cell(16, 1).Value = "Bill of Lading / Air WayBill";
                    WorksheetLb.Cell(16, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(16, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(16, 1, 16, 2).Merge();

                    WorksheetLb.Cell(16, 3).Value = DocumentoInvoiceData.BillOfLadingAirWayBill;
                    WorksheetLb.Cell(16, 3).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(16, 3, 16, 4).Merge();

                    // 10 - MN Vuelo / Ship-Flight
                    WorksheetLb.Cell(16, 5).Value = "MN Vuelo / Ship-Flight";
                    WorksheetLb.Cell(16, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(16, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(16, 5, 16, 6).Merge();

                    WorksheetLb.Cell(16, 7).Value = DocumentoInvoiceData.MnVueloShipFlight;
                    WorksheetLb.Cell(16, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(16, 7, 16, 9).Merge();
                    #endregion

                    #region "Fila 17"
                    // 11 - CONTAINER NUMBER
                    WorksheetLb.Cell(17, 1).Value = "Container Number";
                    WorksheetLb.Cell(17, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(17, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(17, 1, 17, 2).Merge();

                    WorksheetLb.Cell(17, 3).Value = DocumentoInvoiceData.ContainerNumber;
                    WorksheetLb.Cell(17, 3).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(17, 3, 17, 4).Merge();

                    // 12 - SEAL
                    WorksheetLb.Cell(17, 5).Value = "Seal";
                    WorksheetLb.Cell(17, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(17, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(17, 5, 17, 6).Merge();

                    WorksheetLb.Cell(17, 7).Value = DocumentoInvoiceData.Seal;
                    WorksheetLb.Cell(17, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(17, 7, 17, 9).Merge();
                    #endregion

                    #region "Fila 18"
                    // 13 - Net Weight (Lbs)
                    WorksheetLb.Cell(18, 1).Value = "Net Weight (Lbs)";
                    WorksheetLb.Cell(18, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(18, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(18, 1, 18, 2).Merge();

                    WorksheetLb.Cell(18, 3).Value = TotalNetWeightLbs.ToString("C2", chile).Replace("$", "");
                    WorksheetLb.Cell(18, 3).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(18, 3, 18, 4).Merge();

                    // 14 - Gross Weight (Lbs)
                    WorksheetLb.Cell(18, 5).Value = "Gross Weight (Lbs)";
                    WorksheetLb.Cell(18, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(18, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(18, 5, 18, 6).Merge();

                    WorksheetLb.Cell(18, 7).Value = TotalGrossWeightLbs.ToString("C2", chile).Replace("$", "");
                    WorksheetLb.Cell(18, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(18, 7, 18, 9).Merge();
                    #endregion

                    #region "Fila 19"
                    // 15 - Total Cases
                    WorksheetLb.Cell(19, 1).Value = "Total Cases";
                    WorksheetLb.Cell(19, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(19, 1).Style.Font.Bold = true;
                    WorksheetLb.Range(19, 1, 19, 2).Merge();

                    WorksheetLb.Cell(19, 3).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetLb.Cell(19, 3).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(19, 3, 19, 4).Merge();

                    // 16 - Price Terms
                    WorksheetLb.Cell(19, 5).Value = "Price Terms";
                    WorksheetLb.Cell(19, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(19, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(19, 5, 19, 6).Merge();

                    WorksheetLb.Cell(19, 7).Value = DocumentoInvoiceData.PriceTerms;
                    WorksheetLb.Cell(19, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(19, 7, 19, 9).Merge();
                    #endregion

                    #region "Fila 20"
                    // 17 - INCOTERMS
                    WorksheetLb.Cell(20, 5).Value = "Incoterms";
                    WorksheetLb.Cell(20, 5).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(20, 5).Style.Font.Bold = true;
                    WorksheetLb.Range(20, 5, 20, 6).Merge();

                    WorksheetLb.Cell(20, 7).Value = DocumentoInvoiceData.Incoterms;
                    WorksheetLb.Cell(20, 7).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(20, 7, 20, 9).Merge();
                    #endregion

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO
                    //
                    var matrizInicioLb = 22;
                    WorksheetLb.Cell(matrizInicioLb, 1).Value = "Quantity \n (Net LBS)";
                    WorksheetLb.Cell(matrizInicioLb, 1).Style.Font.Bold = true;
                    WorksheetLb.Cell(matrizInicioLb, 2).Value = "Commodity Description)";
                    WorksheetLb.Cell(matrizInicioLb, 2).Style.Font.Bold = true;
                    WorksheetLb.Range(matrizInicioLb, 2, matrizInicioLb, 6).Merge();
                    WorksheetLb.Cell(matrizInicioLb, 7).Value = "Cases";
                    WorksheetLb.Cell(matrizInicioLb, 7).Style.Font.Bold = true;
                    WorksheetLb.Cell(matrizInicioLb, 8).Value = "Unit Price \n (USD / LB)";
                    WorksheetLb.Cell(matrizInicioLb, 8).Style.Font.Bold = true;
                    WorksheetLb.Cell(matrizInicioLb, 9).Value = "Total \n USD";
                    WorksheetLb.Cell(matrizInicioLb, 9).Style.Font.Bold = true;

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO - ESTILOS
                    //
                    var RangoDetalleEncabezadoLb = WorksheetLb.Range($"A{matrizInicioLb}:I9");
                    RangoDetalleEncabezadoLb.Style.Alignment.WrapText = true;
                    RangoDetalleEncabezadoLb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleEncabezadoLb.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    int RowLb = matrizInicioLb + 1;
                    var entregasLbs = entregas.OrderByDescending(e => e.TotalUSDLb).ToList();
                    foreach (var entrega in entregasLbs)
                    {
                        WorksheetLb.Cell(RowLb, 1).Value = entrega.QuantityLb.ToString("C2", chile).Replace("$", "");
                        WorksheetLb.Cell(RowLb, 2).Value = entrega.CommodityDescription;
                        WorksheetLb.Range(RowLb, 2, RowLb, 6).Merge();
                        WorksheetLb.Cell(RowLb, 7).Value = entrega.Cases;
                        WorksheetLb.Cell(RowLb, 8).Value = entrega.UnitPriceLb.ToString("C2", chile);
                        WorksheetLb.Cell(RowLb, 9).Value = entrega.TotalUSDLb.ToString("C2", chile);
                        RowLb++;
                    }

                    var RangoDetalleDetalleLb = WorksheetLb.Cells($"A{matrizInicioLb}:I{RowLb}");
                    RangoDetalleDetalleLb.Style.Font.SetFontSize(8).Border.OutsideBorder = XLBorderStyleValues.Thin;
                    RangoDetalleDetalleLb.Style.Alignment.WrapText = true;
                    RangoDetalleDetalleLb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleDetalleLb.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

                    // TOTALES
                    WorksheetLb.Cell(RowLb, 1).Value = TotalNetWeightLbs.ToString("C2", chile).Replace("$", "");
                    WorksheetLb.Cell(RowLb, 7).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetLb.Cell(RowLb, 9).Value = TotalTotalUSDLbs.ToString("C2", chile);
                    WorksheetLb.Range(RowLb, 2, RowLb, 6).Merge();

                    // Observaciones
                    RowLb++;
                    RowLb++;
                    WorksheetLb.Cell(RowLb, 1).Value = "Observations";
                    WorksheetLb.Cell(RowLb, 1).Style.Font.Bold = true;
                    WorksheetLb.Cell(RowLb, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Range(RowLb, 1, RowLb, 9).Merge();

                    RowLb++;
                    WorksheetLb.Cell(RowLb, 1).Value = DocumentoInvoiceData.Observations;
                    WorksheetLb.Cell(RowLb, 1).Style.Font.SetFontSize(9);
                    WorksheetLb.Cell(RowLb, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    WorksheetLb.Range(RowLb, 1, RowLb, 9).Merge();
                    WorksheetLb.Row(RowLb).Height = WorksheetLb.Cell(RowLb, 1).GetValue<string>().Split('\n').Length * 15;

                    // Segunda Imagen 
                    RowLb++;
                    RowLb++;
                    RowLb++;
                    WorksheetLb.AddPicture(imagePath2).MoveTo(WorksheetLb.Cell(RowLb, 1)).Scale(0.2);

                    // ajustar el alto de las filas
                    //WorksheetLb.Rows().AdjustToContents();

                    #endregion

                    #region "PKL"

                    var WorksheetPkl = woorkbook.Worksheets.Add("Resumen PKL");

                    #region "PKL - HEADER"

                    WorksheetPkl.AddPicture(imagePath).MoveTo(WorksheetPkl.Cell(1, 1)).Scale(0.8);

                    WorksheetPkl.Cell(1, 3).Value = CompanyName;
                    WorksheetPkl.Cell(2, 3).Value = CompanyAdress1;
                    WorksheetPkl.Cell(3, 3).Value = CompanyAdress2;
                    WorksheetPkl.Cells(CellRange).Style.Font.SetFontSize(9);

                    WorksheetPkl.Cell(1, 8).Value = "Delivery";
                    WorksheetPkl.Cell(1, 8).Style.Font.SetFontSize(9);

                    WorksheetPkl.Cell(2, 8).Value = Invoice;
                    WorksheetPkl.Cell(2, 8).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(2, 8).Style.Font.Bold = true;

                    WorksheetPkl.Cell(5, 1).Value = "PACKING LIST";
                    WorksheetPkl.Cell(5, 1).Style.Font.SetFontSize(12);
                    WorksheetPkl.Cell(5, 1).Style.Font.FontColor = XLColor.Blue;
                    WorksheetPkl.Cell(5, 1).Style.Font.Bold = true;

                    #endregion



                    // DETALLE - PKL
                    // 
                    // 1- DATE FROM
                    WorksheetPkl.Cell(7, 1).Value = "Date From";
                    WorksheetPkl.Cell(7, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(7, 1).Style.Font.Bold = true;

                    WorksheetPkl.Cell(7, 2).Value = DocumentoInvoiceData.InvoiceDateFrom;
                    WorksheetPkl.Cell(7, 2).Style.Font.SetFontSize(9);



                    // 2 - APPLICANT / IMPORTER
                    WorksheetPkl.Cell(8, 1).Value = "Applicant / Importer";
                    WorksheetPkl.Cell(8, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(8, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(8, 1, 8, 4).Merge();

                    WorksheetPkl.Cell(9, 1).Value = DocumentoInvoiceData.ApplicantImporterName;
                    WorksheetPkl.Cell(9, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(9, 1, 9, 4).Merge();

                    WorksheetPkl.Cell(10, 1).Value = DocumentoInvoiceData.ApplicantImporterAddress;
                    WorksheetPkl.Cell(10, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(10, 1, 10, 9).Merge();
                    WorksheetPkl.Cell(10, 1).Style.Alignment.WrapText = true;
                    WorksheetPkl.Row(10).Height = WorksheetPkl.Cell(10, 1).GetValue<string>().Length > 50 ? 30 : 15;

                    WorksheetPkl.Cell(11, 1).Value = DocumentoInvoiceData.ApplicantImporterPhone;
                    WorksheetPkl.Cell(11, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(11, 1, 11, 9).Merge();

                    WorksheetPkl.Cell(12, 1).Value = DocumentoInvoiceData.ApplicantImporterFax;
                    WorksheetPkl.Cell(12, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(12, 1, 12, 9).Merge();

                    WorksheetPkl.Cell(13, 1).Value = DocumentoInvoiceData.ApplicantImporterEmail;
                    WorksheetPkl.Cell(13, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(13, 1, 13, 9).Merge();



                    #region "Fila 14"
                    // 5 - PORT OF LOADING
                    WorksheetPkl.Cell(14, 1).Value = "Port of Loading";
                    WorksheetPkl.Cell(14, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(14, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(14, 1, 14, 2).Merge();

                    WorksheetPkl.Cell(14, 3).Value = DocumentoInvoiceData.PortOfLoading;
                    WorksheetPkl.Cell(14, 3).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(14, 3, 14, 4).Merge();

                    // 6 - FOR TRANSPORTATION TO
                    WorksheetPkl.Cell(14, 5).Value = "For Transportation To";
                    WorksheetPkl.Cell(14, 5).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(14, 5).Style.Font.Bold = true;
                    WorksheetPkl.Range(14, 5, 14, 6).Merge();

                    WorksheetPkl.Cell(14, 7).Value = DocumentoInvoiceData.ForTransportation;
                    WorksheetPkl.Cell(14, 7).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(14, 7, 14, 9).Merge();
                    #endregion

                    #region "Fila 15"
                    // 7 - CONTRACT NUMBER
                    WorksheetPkl.Cell(15, 1).Value = "Contract Number";
                    WorksheetPkl.Cell(15, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(15, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(15, 1, 15, 2).Merge();

                    WorksheetPkl.Cell(15, 3).Value = DocumentoInvoiceData.ContractNumber;
                    WorksheetPkl.Cell(15, 3).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(15, 3, 15, 4).Merge();

                    // 8 - MN Vuelo / Ship-Flight
                    WorksheetPkl.Cell(15, 5).Value = "MN Vuelo / Ship-Flight";
                    WorksheetPkl.Cell(15, 5).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(15, 5).Style.Font.Bold = true;
                    WorksheetPkl.Range(15, 5, 15, 6).Merge();

                    WorksheetPkl.Cell(15, 7).Value = DocumentoInvoiceData.MnVueloShipFlight;
                    WorksheetPkl.Cell(15, 7).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(15, 7, 15, 9).Merge();
                    #endregion

                    #region "Fila 16"
                    // 9 - Bill of Lading 
                    WorksheetPkl.Cell(16, 1).Value = "Bill of Lading ";
                    WorksheetPkl.Cell(16, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(16, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(16, 1, 16, 2).Merge();

                    WorksheetPkl.Cell(16, 3).Value = DocumentoInvoiceData.BillOfLadingAirWayBill;
                    WorksheetPkl.Cell(16, 3).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(16, 3, 16, 4).Merge();

                    // 10 - Seal
                    WorksheetPkl.Cell(16, 5).Value = "Seal";
                    WorksheetPkl.Cell(16, 5).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(16, 5).Style.Font.Bold = true;
                    WorksheetPkl.Range(16, 5, 16, 6).Merge();

                    WorksheetPkl.Cell(16, 7).Value = DocumentoInvoiceData.Seal;
                    WorksheetPkl.Cell(16, 7).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(16, 7, 16, 9).Merge();
                    #endregion

                    #region "Fila 17"
                    // 11 - CONTAINER NUMBER
                    WorksheetPkl.Cell(17, 1).Value = "Container Number";
                    WorksheetPkl.Cell(17, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(17, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(17, 1, 17, 2).Merge();

                    WorksheetPkl.Cell(17, 3).Value = DocumentoInvoiceData.ContainerNumber;
                    WorksheetPkl.Cell(17, 3).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(17, 3, 17, 4).Merge();

                    // 12 - Gross Weight (Kgs)
                    WorksheetPkl.Cell(17, 5).Value = "Gross Weight (Kgs)";
                    WorksheetPkl.Cell(17, 5).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(17, 5).Style.Font.Bold = true;
                    WorksheetPkl.Range(17, 5, 17, 6).Merge();

                    WorksheetPkl.Cell(17, 7).Value = TotalGrossWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetPkl.Cell(17, 7).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(17, 7, 17, 9).Merge();
                    #endregion

                    #region "Fila 18"
                    // 13 - Net Weight (Kgs)
                    WorksheetPkl.Cell(18, 1).Value = "Net Weight (Kgs)";
                    WorksheetPkl.Cell(18, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(18, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(18, 1, 18, 2).Merge();

                    WorksheetPkl.Cell(18, 3).Value = TotalNetWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetPkl.Cell(18, 3).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(18, 3, 18, 4).Merge();

                    // 14 - Price Terms
                    WorksheetPkl.Cell(18, 5).Value = "Price Terms";
                    WorksheetPkl.Cell(18, 5).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(18, 5).Style.Font.Bold = true;
                    WorksheetPkl.Range(18, 5, 18, 6).Merge();

                    WorksheetPkl.Cell(18, 7).Value = DocumentoInvoiceData.PriceTerms;
                    WorksheetPkl.Cell(18, 7).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(18, 7, 18, 9).Merge();
                    #endregion

                    #region "Fila 19"
                    // 15 - Total Cases
                    WorksheetPkl.Cell(19, 1).Value = "Total Cases";
                    WorksheetPkl.Cell(19, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(19, 1).Style.Font.Bold = true;
                    WorksheetPkl.Range(19, 1, 19, 2).Merge();

                    WorksheetPkl.Cell(19, 3).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetPkl.Cell(19, 3).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(19, 3, 19, 4).Merge();

                    // 16 - INCOTERMS
                    WorksheetPkl.Cell(19, 5).Value = "Incoterms";
                    WorksheetPkl.Cell(19, 5).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(19, 5).Style.Font.Bold = true;
                    WorksheetPkl.Range(19, 5, 19, 6).Merge();

                    WorksheetPkl.Cell(19, 7).Value = DocumentoInvoiceData.Incoterms;
                    WorksheetPkl.Cell(19, 7).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(19, 7, 19, 9).Merge();
                    #endregion

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO
                    //
                    var MatrizInicioPkl = 21;
                    WorksheetPkl.Cell(MatrizInicioPkl, 1).Value = "Net Weight \n (Kgs)";
                    WorksheetPkl.Cell(MatrizInicioPkl, 1).Style.Font.Bold = true;
                    WorksheetPkl.Cell(MatrizInicioPkl, 2).Value = "Commodity Description";
                    WorksheetPkl.Cell(MatrizInicioPkl, 2).Style.Font.Bold = true;
                    WorksheetPkl.Range(MatrizInicioPkl, 2, MatrizInicioPkl, 7).Merge();
                    WorksheetPkl.Cell(MatrizInicioPkl, 8).Value = "Cases";
                    WorksheetPkl.Cell(MatrizInicioPkl, 8).Style.Font.Bold = true;
                    WorksheetPkl.Cell(MatrizInicioPkl, 9).Value = "Gross Weight (Kgs)";
                    WorksheetPkl.Cell(MatrizInicioPkl, 9).Style.Font.Bold = true;

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO - ESTILOS
                    //
                    var RangoDetalleEncabezadoPkl = WorksheetPkl.Range($"A{MatrizInicioPkl}:I9");
                    RangoDetalleEncabezadoPkl.Style.Alignment.WrapText = true;
                    RangoDetalleEncabezadoPkl.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleEncabezadoPkl.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    int RowPkl = MatrizInicioPkl + 1;
                    var EntregasPkl = entregas.OrderByDescending(e => e.GrossWeightKg).ToList();
                    foreach (var entrega in EntregasPkl)
                    {
                        WorksheetPkl.Cell(RowPkl, 1).Value = entrega.NetWeightKg.ToString("C2", chile).Replace("$", "");
                        WorksheetPkl.Cell(RowPkl, 2).Value = entrega.CommodityDescription;
                        WorksheetPkl.Range(RowPkl, 2, RowPkl, 7).Merge();
                        WorksheetPkl.Cell(RowPkl, 8).Value = entrega.Cases;
                        WorksheetPkl.Cell(RowPkl, 9).Value = entrega.GrossWeightKg.ToString("C2", chile);
                        RowPkl++;
                    }

                    var RangoDetalleDetallePkl = WorksheetPkl.Cells($"A{MatrizInicioPkl}:I{RowPkl}");
                    RangoDetalleDetallePkl.Style.Font.SetFontSize(8).Border.OutsideBorder = XLBorderStyleValues.Thin;
                    RangoDetalleDetallePkl.Style.Alignment.WrapText = true;
                    RangoDetalleDetallePkl.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleDetallePkl.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

                    // TOTALES
                    WorksheetPkl.Cell(RowPkl, 1).Value = TotalNetWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetPkl.Cell(RowPkl, 8).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetPkl.Cell(RowPkl, 9).Value = TotalGrossWeightKgs.ToString("C2", chile);
                    WorksheetPkl.Range(RowPkl, 2, RowPkl, 7).Merge();

                    // Observaciones
                    RowPkl++;
                    RowPkl++;
                    WorksheetPkl.Cell(RowPkl, 1).Value = "Observations";
                    WorksheetPkl.Cell(RowPkl, 1).Style.Font.Bold = true;
                    WorksheetPkl.Cell(RowPkl, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Range(RowPkl, 1, RowPkl, 9).Merge();

                    RowPkl++;
                    WorksheetPkl.Cell(RowPkl, 1).Value = DocumentoInvoiceData.Observations;
                    WorksheetPkl.Cell(RowPkl, 1).Style.Font.SetFontSize(9);
                    WorksheetPkl.Cell(RowPkl, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    WorksheetPkl.Range(RowPkl, 1, RowPkl, 9).Merge();
                    WorksheetPkl.Row(RowPkl).Height = WorksheetPkl.Cell(RowPkl, 1).GetValue<string>().Split('\n').Length * 15;

                    // Segunda Imagen 
                    RowPkl++;
                    RowPkl++;
                    RowPkl++;
                    WorksheetPkl.AddPicture(imagePath2).MoveTo(WorksheetPkl.Cell(RowPkl, 1)).Scale(0.2);

                    // ajustar el alto de las filas
                    //WorksheetPkl.Rows().AdjustToContents();



                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE"

                    var WorksheetInstructivoEmbarque = woorkbook.Worksheets.Add("Instructivo de Embarque");

                    #region "INSTRUCTIVO DE EMBARQUE - HEADER"

                    WorksheetInstructivoEmbarque.AddPicture(imagePath).MoveTo(WorksheetInstructivoEmbarque.Cell(1, 1)).Scale(0.8);

                    WorksheetInstructivoEmbarque.Cell(1, 3).Value = CompanyName;
                    WorksheetInstructivoEmbarque.Cell(2, 3).Value = CompanyAdress1;
                    WorksheetInstructivoEmbarque.Cell(3, 3).Value = CompanyAdress2;
                    WorksheetInstructivoEmbarque.Cells(CellRange).Style.Font.SetFontSize(9);

                    WorksheetInstructivoEmbarque.Cell(1, 8).Value = "Instrucción";
                    WorksheetInstructivoEmbarque.Cell(1, 8).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(1, 8).Style.Font.FontColor = XLColor.Red;
                    WorksheetInstructivoEmbarque.Range(1, 8, 1, 9).Merge();

                    WorksheetInstructivoEmbarque.Cell(2, 8).Value = DocumentoInvoiceData.Instruction;
                    WorksheetInstructivoEmbarque.Cell(2, 8).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(2, 8).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(2, 8, 2, 9).Merge();

                    WorksheetInstructivoEmbarque.Cell(3, 8).Value = Invoice;
                    WorksheetInstructivoEmbarque.Cell(3, 8).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(3, 8).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(3, 8, 3, 9).Merge();

                    WorksheetInstructivoEmbarque.Cell(4, 8).Value = DocumentoInvoiceData.Guia;
                    WorksheetInstructivoEmbarque.Cell(4, 8).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(4, 8).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(4, 8, 4, 9).Merge();


                    WorksheetInstructivoEmbarque.Cell(5, 1).Value = "INSTRUCTIVO DE EMBARQUE";
                    WorksheetInstructivoEmbarque.Cell(5, 1).Style.Font.SetFontSize(12);
                    WorksheetInstructivoEmbarque.Cell(5, 1).Style.Font.FontColor = XLColor.Blue;
                    WorksheetInstructivoEmbarque.Cell(5, 1).Style.Font.Bold = true;

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - BODY"

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 7"

                    // 1 AGENCIA ADUANA
                    WorksheetInstructivoEmbarque.Cell(7, 1).Value = "AGENCIA ADUANA";
                    WorksheetInstructivoEmbarque.Cell(7, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(7, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(7, 1, 7, 6).Merge();

                    // 2 FECHA 
                    WorksheetInstructivoEmbarque.Cell(7, 7).Value = "FECHA";
                    WorksheetInstructivoEmbarque.Cell(7, 7).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(7, 7).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(7, 7, 7, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 8"

                    // 1.1 AGENCIA ADUANA
                    WorksheetInstructivoEmbarque.Cell(8, 1).Value = "-";
                    WorksheetInstructivoEmbarque.Cell(8, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(8, 1, 8, 6).Merge();

                    // 2.1 FECHA
                    WorksheetInstructivoEmbarque.Cell(8, 7).Value = DocumentoInvoiceData.InvoiceDateFrom;
                    WorksheetInstructivoEmbarque.Cell(8, 7).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(8, 7, 8, 9).Merge();
                    WorksheetInstructivoEmbarque.Cell(8, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 10

                    // 3  LUGAR DE CARGA 
                    WorksheetInstructivoEmbarque.Cell(10, 1).Value = "LUGAR DE CARGA";
                    WorksheetInstructivoEmbarque.Cell(10, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(10, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(10, 1, 10, 3).Merge();

                    // 4  PUERTO DE EMBARQUE
                    WorksheetInstructivoEmbarque.Cell(10, 4).Value = "PUERTO DE EMBARQUE";
                    WorksheetInstructivoEmbarque.Cell(10, 4).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(10, 4).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(10, 4, 10, 6).Merge();

                    // 5  DESTINO DE LA CARGA
                    WorksheetInstructivoEmbarque.Cell(10, 7).Value = "DESTINO DE LA CARGA";
                    WorksheetInstructivoEmbarque.Cell(10, 7).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(10, 7).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(10, 7, 10, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 11"

                    // 3.1 LUGAR 
                    WorksheetInstructivoEmbarque.Cell(11, 1).Value = "Lugar";
                    WorksheetInstructivoEmbarque.Cell(11, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(11, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(11, 1, 11, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(11, 3).Value = DocumentoInvoiceData.LoadingPlacePlace;
                    WorksheetInstructivoEmbarque.Cell(11, 3).Style.Font.SetFontSize(9);

                    // 4.1 LUGAR
                    WorksheetInstructivoEmbarque.Cell(11, 4).Value = "Lugar";
                    WorksheetInstructivoEmbarque.Cell(11, 4).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(11, 4).Style.Font.Bold = true;

                    WorksheetInstructivoEmbarque.Cell(11, 5).Value = DocumentoInvoiceData.PortOfLoading;
                    WorksheetInstructivoEmbarque.Cell(11, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(11, 5, 11, 6).Merge();

                    // 5.1 LUGAR
                    WorksheetInstructivoEmbarque.Cell(11, 7).Value = "Lugar";
                    WorksheetInstructivoEmbarque.Cell(11, 7).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(11, 7).Style.Font.Bold = true;

                    WorksheetInstructivoEmbarque.Cell(11, 8).Value = DocumentoInvoiceData.CargoDestinationPlace;
                    WorksheetInstructivoEmbarque.Cell(11, 8).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(11, 8, 11, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 12"

                    // 3.2 FECHA CONSOLIDACIÓN
                    WorksheetInstructivoEmbarque.Cell(12, 1).Value = "Fecha Consolidación";
                    WorksheetInstructivoEmbarque.Cell(12, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(12, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(12, 1, 12, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(12, 3).Value = ""; // todo: fecha de consolidación
                    WorksheetInstructivoEmbarque.Cell(12, 3).Style.Font.SetFontSize(9);

                    // 4.2 FECHA ZARPE
                    WorksheetInstructivoEmbarque.Cell(12, 4).Value = "Fecha Zarpe";
                    WorksheetInstructivoEmbarque.Cell(12, 4).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(12, 4).Style.Font.Bold = true;

                    WorksheetInstructivoEmbarque.Cell(12, 5).Value = DocumentoInvoiceData.PortOfShipmentSailingDate;
                    WorksheetInstructivoEmbarque.Cell(12, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(12, 5, 12, 6).Merge();

                    // 5.2 FECHA
                    WorksheetInstructivoEmbarque.Cell(12, 7).Value = "Fecha";
                    WorksheetInstructivoEmbarque.Cell(12, 7).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(12, 7).Style.Font.Bold = true;

                    WorksheetInstructivoEmbarque.Cell(12, 8).Value = DocumentoInvoiceData.CargoDestinationDate;
                    WorksheetInstructivoEmbarque.Cell(12, 8).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(12, 8, 12, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 13"

                    // 3.3  HORA CONSOLIDACIÓN
                    WorksheetInstructivoEmbarque.Cell(13, 1).Value = "Hora Consolidación";
                    WorksheetInstructivoEmbarque.Cell(13, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(13, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(13, 1, 13, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(13, 3).Value = ""; // todo: hora de consolidación
                    WorksheetInstructivoEmbarque.Cell(13, 3).Style.Font.SetFontSize(9);

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 14"

                    // 3.4 REGIÓN CONSOLIDACIÓN
                    WorksheetInstructivoEmbarque.Cell(14, 1).Value = "Región Consolidación";
                    WorksheetInstructivoEmbarque.Cell(14, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(14, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(14, 1, 14, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(14, 3).Value = ""; // todo: región de consolidación
                    WorksheetInstructivoEmbarque.Cell(14, 3).Style.Font.SetFontSize(9);

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 15"

                    // 3.5 REGISTRO FOTOGRÁFICO
                    WorksheetInstructivoEmbarque.Cell(15, 1).Value = "Registro Fotográfico";
                    WorksheetInstructivoEmbarque.Cell(15, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(15, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(15, 1, 15, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(15, 3).Value = ""; // todo: registro fotográfico
                    WorksheetInstructivoEmbarque.Cell(15, 3).Style.Font.SetFontSize(9);

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 17"

                    // 6  NAVIERA
                    WorksheetInstructivoEmbarque.Cell(17, 1).Value = "Naviera";
                    WorksheetInstructivoEmbarque.Cell(17, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(17, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(17, 1, 17, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(17, 3).Value = DocumentoInvoiceData.Naviera;
                    WorksheetInstructivoEmbarque.Cell(17, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(17, 3, 17, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 18"

                    // 7 MOTO NAVE
                    WorksheetInstructivoEmbarque.Cell(18, 1).Value = "Moto Nave";
                    WorksheetInstructivoEmbarque.Cell(18, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(18, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(18, 1, 18, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(18, 3).Value = DocumentoInvoiceData.MotoNave;
                    WorksheetInstructivoEmbarque.Cell(18, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(18, 3, 18, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 19"

                    // 8 TEMPERATURA
                    WorksheetInstructivoEmbarque.Cell(19, 1).Value = "Temperatura";
                    WorksheetInstructivoEmbarque.Cell(19, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(19, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(19, 1, 19, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(19, 3).Value = DocumentoInvoiceData.Temperature;
                    WorksheetInstructivoEmbarque.Cell(19, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(19, 3, 19, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 20"

                    // 9 BOOKING
                    WorksheetInstructivoEmbarque.Cell(20, 1).Value = "Booking";
                    WorksheetInstructivoEmbarque.Cell(20, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(20, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(20, 1, 20, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(20, 3).Value = DocumentoInvoiceData.Booking;
                    WorksheetInstructivoEmbarque.Cell(20, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(20, 3, 20, 9).Merge();
                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 22"

                    // 10 CONSIGNADO
                    WorksheetInstructivoEmbarque.Cell(22, 1).Value = "CONSIGNADO";
                    WorksheetInstructivoEmbarque.Cell(22, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(22, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(22, 1, 22, 4).Merge();

                    // 11 NOTIFICAR A
                    WorksheetInstructivoEmbarque.Cell(22, 5).Value = "NOTIFICAR A:";
                    WorksheetInstructivoEmbarque.Cell(22, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(22, 5).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(22, 5, 22, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 23"

                    // 10.1 CONSIGNADO - NOMBRE
                    WorksheetInstructivoEmbarque.Cell(23, 1).Value = DocumentoInvoiceData.ApplicantImporterName;
                    WorksheetInstructivoEmbarque.Cell(23, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(23, 1, 23, 4).Merge();

                    // 11.1 NOTIFICAR A - NOMBRE
                    WorksheetInstructivoEmbarque.Cell(23, 5).Value = DocumentoInvoiceData.NotifyName;
                    WorksheetInstructivoEmbarque.Cell(23, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(23, 5, 23, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 24"

                    // 10.2 CONSIGNADO - DIRECCIÓN
                    WorksheetInstructivoEmbarque.Cell(24, 1).Value = DocumentoInvoiceData.ApplicantImporterAddress;
                    WorksheetInstructivoEmbarque.Cell(24, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(24, 1, 24, 4).Merge();
                    WorksheetInstructivoEmbarque.Row(24).Height = WorksheetInstructivoEmbarque.Cell(24, 1).GetValue<string>().Length > 50 ? 30 : 15;

                    // 11.2 - NOTIFICAR A - DIRECCIÓN
                    WorksheetInstructivoEmbarque.Cell(24, 5).Value = DocumentoInvoiceData.NotifyAddress;
                    WorksheetInstructivoEmbarque.Cell(24, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(24, 5, 24, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 25"

                    // 10.3 CONSIGNADO - TELÉFONO
                    WorksheetInstructivoEmbarque.Cell(25, 1).Value = DocumentoInvoiceData.ApplicantImporterPhone;
                    WorksheetInstructivoEmbarque.Cell(25, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(25, 1, 25, 4).Merge();

                    // 11.3 - NOTIFICAR A  - TELÉFONO
                    WorksheetInstructivoEmbarque.Cell(25, 5).Value = DocumentoInvoiceData.NotifyPhone;
                    WorksheetInstructivoEmbarque.Cell(25, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(25, 5, 25, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 26"

                    // 10.4 CONSIGNADO - FAX
                    WorksheetInstructivoEmbarque.Cell(26, 1).Value = DocumentoInvoiceData.ApplicantImporterFax;
                    WorksheetInstructivoEmbarque.Cell(26, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(26, 1, 26, 4).Merge();

                    // 11.4 NOTIFICAR A  - FAX
                    WorksheetInstructivoEmbarque.Cell(26, 5).Value = DocumentoInvoiceData.NotifyFax;
                    WorksheetInstructivoEmbarque.Cell(26, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(26, 5, 26, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 27"

                    // 10.5 CONSIGNADO - EMAIL
                    WorksheetInstructivoEmbarque.Cell(27, 1).Value = DocumentoInvoiceData.ApplicantImporterEmail;
                    WorksheetInstructivoEmbarque.Cell(27, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(27, 1, 27, 4).Merge();

                    // 11.5 NOTIFICAR A - EMAIL
                    WorksheetInstructivoEmbarque.Cell(27, 5).Value = DocumentoInvoiceData.NotifyEmail;
                    WorksheetInstructivoEmbarque.Cell(27, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(27, 5, 27, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 28"

                    // DESCRIPCIÓN DE LA MERCADERÍA
                    WorksheetInstructivoEmbarque.Cell(28, 1).Value = "DESCRIPCIÓN DE LA MERCADERÍA";
                    WorksheetInstructivoEmbarque.Cell(28, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(28, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(28, 1, 28, 9).Merge();

                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FILA 29^"

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO
                    //
                    var MatrizInicioInstructivoEmbarque = 29;
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 1).Value = "PRODUCTO";
                    WorksheetInstructivoEmbarque.Range(MatrizInicioInstructivoEmbarque, 1, MatrizInicioInstructivoEmbarque, 5).Merge();
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 6).Value = "CAJAS";
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 6).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 7).Value = "KILOS \n NETOS";
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 7).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 8).Value = "KILOS \n BRUTOS";
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 8).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 9).Value = "PRECIO US$\nCFR";
                    WorksheetInstructivoEmbarque.Cell(MatrizInicioInstructivoEmbarque, 9).Style.Font.Bold = true;

                    //
                    // MATRIZ CON DETALLE - ENCABEZADO - ESTILOS
                    //
                    var RangoDetalleEncabezadoInstructivoEmbarque = WorksheetInstructivoEmbarque.Range($"A{MatrizInicioInstructivoEmbarque}:I9");
                    RangoDetalleEncabezadoInstructivoEmbarque.Style.Alignment.WrapText = true;
                    RangoDetalleEncabezadoInstructivoEmbarque.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleEncabezadoInstructivoEmbarque.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                    int RowInstructivoEmbarque = MatrizInicioInstructivoEmbarque + 1;
                    var EntregasInstructivoEmbarque = entregas.OrderByDescending(e => e.QuantityKg).ToList();
                    foreach (var entrega in EntregasInstructivoEmbarque)
                    {

                        WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 1).Value = entrega.CommodityDescription;
                        WorksheetInstructivoEmbarque.Range(RowInstructivoEmbarque, 1, RowInstructivoEmbarque, 5).Merge();
                        WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 6).Value = entrega.Cases;
                        WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 7).Value = entrega.QuantityKg.ToString("C2", chile).Replace("$", "");
                        WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 8).Value = entrega.GrossWeightKg.ToString("C2", chile);
                        WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 9).Value = entrega.UnitPriceKg.ToString("C2", chile);

                        RowInstructivoEmbarque++;

                    }

                    var RangoDetalleDetalleInstructivoEmbarque = WorksheetInstructivoEmbarque.Cells($"A{MatrizInicioInstructivoEmbarque}:I{RowInstructivoEmbarque}");
                    RangoDetalleDetalleInstructivoEmbarque.Style.Font.SetFontSize(8).Border.OutsideBorder = XLBorderStyleValues.Thin;
                    RangoDetalleDetalleInstructivoEmbarque.Style.Alignment.WrapText = true;
                    RangoDetalleDetalleInstructivoEmbarque.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    RangoDetalleDetalleInstructivoEmbarque.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

                    // TOTALES
                    WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 1).Value = "TOTAL";
                    WorksheetInstructivoEmbarque.Range(RowInstructivoEmbarque, 1, RowInstructivoEmbarque, 5).Merge();
                    WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 6).Value = TotalCases.ToString("C0", chile).Replace("$", "");
                    WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 7).Value = TotalNetWeightKgs.ToString("C2", chile).Replace("$", "");
                    WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 8).Value = TotalGrossWeightKgs.ToString("C2", chile);
                    WorksheetInstructivoEmbarque.Cell(RowInstructivoEmbarque, 9).Value = "";

                    // DESCRIPCIÓN COMERCIAL
                    var Row2InstructivoEmbarque = RowInstructivoEmbarque + 2;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "DESCRIPCIÓN COMERCIAL";
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 9).Merge();
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.Bold = true;
                    Row2InstructivoEmbarque++;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 9).Value = "-"; // TODO: DESCRIPCIÓN COMERCIAL
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 9).Merge();
                    Row2InstructivoEmbarque++;
                    Row2InstructivoEmbarque++;

                    // CONDICIONES DE LA VENTA
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "CONDICIONES DE LA VENTA";
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 9).Merge();
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.Bold = true;
                    Row2InstructivoEmbarque++;

                    // MODALIDAD DE VENTA
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "MODALIDAD DE VENTA";
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 2).Merge();
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);

                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Value = DocumentoInvoiceData.PriceTerms;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 3, Row2InstructivoEmbarque, 9).Merge();

                    Row2InstructivoEmbarque++;

                    // CLAUSULA DE VENTA
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "CLAUSULA DE VENTA";
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 2).Merge();
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);

                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Value = DocumentoInvoiceData.Incoterms;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 3, Row2InstructivoEmbarque, 9).Merge();

                    Row2InstructivoEmbarque++;

                    // FORMA DE PAGO
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "FORMA DE PAGO";
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 2).Merge();
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);

                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Value = DocumentoInvoiceData.WayToPay;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 3, Row2InstructivoEmbarque, 9).Merge();

                    Row2InstructivoEmbarque++;
                    Row2InstructivoEmbarque++;

                    //
                    // CONTENEDOR
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "CONTENEDOR";
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 2).Merge();

                    // CONTENEDOR 1.1
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Value = DocumentoInvoiceData.ContainerNumber;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 3, Row2InstructivoEmbarque, 4).Merge();

                    //
                    // REQUERIMIENTOS
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 5).Value = "REQUERIMIENTOS";
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 5).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 5, Row2InstructivoEmbarque, 9).Merge();

                    Row2InstructivoEmbarque++;

                    // SELLOS
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "SELLOS";
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Value = DocumentoInvoiceData.Sellos;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 3, Row2InstructivoEmbarque, 4).Merge();

                    // REQUERIMIENTOS 1.1
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 5).Value = ""; // TODO: REQUERIMIENTOS
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 5).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 5, Row2InstructivoEmbarque + 4, 9).Merge();

                    Row2InstructivoEmbarque++;

                    // GUÍAS
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Value = "GUÍAS";
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1).Style.Font.Bold = true;
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 1, Row2InstructivoEmbarque, 2).Merge();

                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Value = DocumentoInvoiceData.Guia;
                    WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 3).Style.Font.SetFontSize(9);
                    WorksheetInstructivoEmbarque.Range(Row2InstructivoEmbarque, 3, Row2InstructivoEmbarque, 4).Merge();


                    #endregion

                    #region "INSTRUCTIVO DE EMBARQUE - FOOTER "
                    // Segunda Imagen 
                    Row2InstructivoEmbarque++;
                    Row2InstructivoEmbarque++;
                    Row2InstructivoEmbarque++;
                    Row2InstructivoEmbarque++;
                    Row2InstructivoEmbarque++;

                    WorksheetInstructivoEmbarque.AddPicture(imagePath2).MoveTo(WorksheetInstructivoEmbarque.Cell(Row2InstructivoEmbarque, 1)).Scale(0.2);
                    #endregion

                    #endregion


                    #endregion


                    var excelFile = new MemoryStream();
                    woorkbook.SaveAs(excelFile);
                    excelFile.Position = 0;
                    return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CommercialInvoice_{Invoice}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx");

                }

            }

            ViewBag.Invoice = Invoice;

            return View();
        }

        [Authorize(Policy = "Policy_SystemComexCommercialInvoice")]
        [HttpPost("696b7f57-35cd-41c1-9a7a-9ba8b16efe39")]
        public string SystemComexCommercialInvoiceAdd(string jsonEstandar)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            dynamic dynData = JsonConvert.DeserializeObject<ExpandoObject>(jsonEstandar, new ExpandoObjectConverter());

            dynamic dataX = new ExpandoObject();

            dataX = dynData;
            dataX.user = UserAD;
            dataX.uuid = Guid.NewGuid().ToString();
            dataX.timeStamp = DateTime.Now.ToString();

            return (string)JsonConvert.SerializeObject(respuesta);
        }

        //---------------------------------- MERGE INVOICES -----------------------------------------------------

        [Authorize(Policy = "Policy_SystemComexCommercialInvoice")]
        [HttpGet("ac813464-7102-4e1e-bc3e-0c5be8c78676")]
        public IActionResult SystemComexCommercialMultiInvoice(string Invoices)
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
           
            List<SystemComexComercialListInvoiceDto> InvoiceList = new();


            if (string.IsNullOrEmpty(Invoices))
            {
                ViewBag.MensajeInvoice = "Debe ingresar un número de invoice";
                //return View();
            }
            else
            {
               InvoiceList = _repository.SystemComexCommercialInvoiceListInvoice(Invoices);
            }

            ViewBag.InvoiceList = InvoiceList;

           

            return View();
        }

        [Authorize(Policy = "Policy_SystemComexCommercialInvoice")]
        [HttpPost("4f54984d-fee7-46d1-841d-d3a062fc06ae")]
        public IActionResult SystemComexComercialMergeInvoice(string Invoices) //SystemComexComercialMergeInvoice
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            SystemComexComercialCompatibilityDto MultiInvoiceData = new();
            MultiInvoiceData.Invoices = Invoices;

            var resultadoValidación = _repository.SystemComexComercialMergeInvoice(Invoices);
            respuesta.estado = "ok";
            respuesta.msg = "Datos guardados correctamente";
            var sonCompatibles = resultadoValidación.EsCompatible;
            var codigoError = resultadoValidación.CodigoError;

            if (!sonCompatibles)
            {
                ViewBag.MensajeInvoice = $"Los invoices {resultadoValidación.Invoices} no son compatibles";

                respuesta.estado = "Los Invoices no son compatibles";
                respuesta.msg = resultadoValidación.Mensaje;
                respuesta.codigoError = codigoError;
            }
            else
            {
                ViewBag.NewInvoice = resultadoValidación.NuevoInvoiceId;
                ViewBag.EsCompatible = resultadoValidación.EsCompatible;

                //guardar resultado
                respuesta.estado = "Los Invoices son compatibles";
                respuesta.msg = resultadoValidación.Mensaje;
                respuesta.NuevoInvoiceId  = resultadoValidación.NuevoInvoiceId;
            }

            return Ok(respuesta);
        }

        [Authorize(Policy = "Policy_SystemComexCommercialInvoice")]
        [HttpPost("2c3e8f0e-2b1f-4d3e-8a7e-2d6f3c9f4b1a")]
        public IActionResult SystemComexCommercialInvoiceGetListGroupByDelivery(string invoices) //groupBy
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            ViewBag.Invoices = invoices;

            if (string.IsNullOrEmpty(invoices))
            {
                return Json(new { success = false, message = "No se recibieron invoices para fusionar" });

            }

            var cleanedInvoices = invoices.Split(',')
            .Select(inv => inv.Trim())
            .Where(inv => !string.IsNullOrEmpty(inv))
            .ToArray();

            string cleanedInvoicesString = string.Join(",", cleanedInvoices);

            var result = _repository.SystemComexCommercialUpdateMergeInvoice(cleanedInvoicesString);
            
            if (result.Resultado)
            {
                return Json(new
                {
                    success = true,
                    message = "Fusión completada exitosamente",
                    nuevoInvoice = result.NuevoInvoice
                });
            }
            else
            {
                return Json(new { success = false, message = "No se pudieron fusionar los invoices" });
            }          
        } 
    }

}