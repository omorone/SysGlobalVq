
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using WebApplicationPlanta.SystemConfig;
using static WebApplicationPlanta.Models.SystemComexComercialInvoiceModel;

namespace WebApplicationPlanta.Repository
{
    public class SystemComexComercialInvoiceRepository : IDisposable
    {

        private static readonly string Server = SystemComexConfig.Configuration["DbServer"];
        private static readonly string Bd = SystemComexConfig.Configuration["DbName"];
        private static readonly string User = SystemComexConfig.Configuration["DbUser"];
        private static readonly string Password = SystemComexConfig.Configuration["DbPassword"];

        private readonly SqlConnection _connection;

        public SystemComexComercialInvoiceRepository()
        {
            _connection = new SqlConnection($"Data Source={Server};initial catalog={Bd};persist security info=True;user id={User};password={Password};");
            _connection.Open(); // abrimos la conexión una vez
        }

        public List<SystemComexComercialInvoiceDto> SystemComexComercialInvoice(string InvoiceIn)
        {
            var InvoiceList = new List<SystemComexComercialInvoiceDto>();

            var cmd = new SqlCommand("VQspSystemComexCommercialInvoiceV2", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Invoice", InvoiceIn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var Invoice = MapInvoice(dr);
                InvoiceList.Add(Invoice);
            }

            dr.Close();

            return InvoiceList;
        }

        private static SystemComexComercialInvoiceDto MapInvoice(SqlDataReader dr)
        {
            var Invoice = new SystemComexComercialInvoiceDto();
            Invoice.Invoice = GetString(dr, 0);
            Invoice.InvoiceDateFrom = (DateTime)GetDateTime(dr, 1);
            Invoice.OurRefNumber = GetString(dr, 2);
            Invoice.ApplicantImporterName = GetString(dr, 3);
            Invoice.ApplicantImporterAddress = GetString(dr, 4);
            Invoice.ApplicantImporterPhone = GetString(dr, 5);
            Invoice.ApplicantImporterFax = GetString(dr, 6);
            Invoice.ApplicantImporterEmail = GetString(dr, 7);
            Invoice.NotifyName = GetString(dr, 8);
            Invoice.NotifyAddress = GetString(dr, 9);
            Invoice.NotifyPhone = GetString(dr, 10);
            Invoice.NotifyFax = GetString(dr, 11);
            Invoice.NotifyEmail = GetString(dr, 12);
            Invoice.BillOfLadingAirWayBill = GetString(dr, 13);
            Invoice.BoardingInstructions = GetString(dr, 14);
            Invoice.Observations = GetString(dr, 15);
            Invoice.PortOfLoading = GetString(dr, 16);
            Invoice.ContractNumber = GetString(dr, 17);
            Invoice.ContainerNumber = GetString(dr, 18);
            Invoice.KindOfPrice = GetString(dr, 19);
            Invoice.Seal = GetString(dr, 20);
            Invoice.PriceTerms = GetString(dr, 21);
            Invoice.Incoterms = GetString(dr, 22);
            Invoice.MnVueloShipFlight = GetString(dr, 23);
            Invoice.ForTransportation = GetString(dr, 24);
            Invoice.WayToPay = GetString(dr, 25);
            Invoice.Guia = GetString(dr, 26);
            Invoice.LoadingPlacePlace = GetString(dr, 27);
            Invoice.PortOfShipmentSailingDate = (DateTime)GetDateTime(dr, 28);
            Invoice.CargoDestinationPlace = GetString(dr, 29);
            Invoice.CargoDestinationDate = (DateTime)GetDateTime(dr, 30);
            Invoice.MotoNave = GetString(dr, 31);
            Invoice.Naviera = GetString(dr, 32);
            Invoice.Booking = GetString(dr, 33);
            Invoice.Temperature = GetString(dr, 34);
            Invoice.Instruction = GetString(dr, 35);
            Invoice.Sellos = GetString(dr, 36);
            Invoice.AgenciaDeAduana = GetString(dr, 37);
            Invoice.CommodityDescription = GetString(dr, 38);
            Invoice.Cases = (decimal)GetDecimal(dr, 39);
            Invoice.QuantityKg = (decimal)GetDecimal(dr, 40);
            Invoice.UnitPriceKg = (decimal)GetDecimal(dr, 41);
            Invoice.TotalUSDKg = (decimal)GetDecimal(dr, 42);
            Invoice.QuantityLb = (decimal)GetDecimal(dr, 43);
            Invoice.UnitPriceLb = (decimal)GetDecimal(dr, 44);
            Invoice.TotalUSDLb = (decimal)GetDecimal(dr, 45);
            Invoice.NetWeightKg = (decimal)GetDecimal(dr, 46);
            Invoice.GrossWeightKg = (decimal)GetDecimal(dr, 47);
            Invoice.GrossWeightLb = (decimal)GetDecimal(dr, 48);

            return Invoice;
        }

        private static string GetString(SqlDataReader dr, int index)
        {
            return dr.IsDBNull(index) ? null : dr.GetString(index);
        }

        private static DateTime? GetDateTime(SqlDataReader dr, int index)
        {
            return dr.IsDBNull(index) ? (DateTime?)null : dr.GetDateTime(index);
        }

        private static decimal? GetDecimal(SqlDataReader dr, int index)
        {
            return dr.IsDBNull(index) ? (decimal?)null : dr.GetDecimal(index);
        }


        public void Dispose()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();

            }
            _connection.Dispose();
        }
        

        public SystemComexComercialCompatibilityDto SystemComexComercialMergeInvoice(string Invoices)
        {
            var cmd = new SqlCommand("VQspSystemComexCommercialInvoiceMergeCompatibility", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Invoices", Invoices);

            var EsCompatible = new SqlParameter("@EsCompatible", System.Data.SqlDbType.Bit);
            EsCompatible.Direction = System.Data.ParameterDirection.Output;
            cmd.Parameters.Add(EsCompatible);

            var CodigoError = new SqlParameter("@CodigoError", System.Data.SqlDbType.Int);
            CodigoError.Direction = System.Data.ParameterDirection.Output;
            cmd.Parameters.Add(CodigoError);

            var result = new SystemComexComercialCompatibilityDto(); //para usar las propiedades del DTO

            Console.WriteLine($"Invoices enviados al SP: '{Invoices}'");
            cmd.ExecuteNonQuery();

            bool esCompatible = (bool)EsCompatible.Value;
            int codigoError = (int)CodigoError.Value;
            result.CodigoError = codigoError;

            result.InvoicesOriginales = Invoices;
            result.ListaInvoices = Invoices.Split(',').Where(x => !string.IsNullOrEmpty(x)).ToList(); //separarlos por coma
            result.CantidadInvoices = result.ListaInvoices.Count;
            result.EsCompatible = esCompatible;
            result.CombinacionesUnicas = string.Join(", ", result.ListaInvoices.Distinct());

            if (!esCompatible)
            {
                /*result.Mensaje = "Las facturas seleccionadas no son compatibles para ser fusionadas.";
                Console.WriteLine(result.Mensaje);*/

                result.Mensaje = codigoError == 3 ? "Los Invoices no son compatibles: Puerto Destino diferente." :
                                 codigoError == 4 ? "Los Invoices no son compatibles: Cliente diferente." :
                                 codigoError == 5 ? "Los Invoices no son compatibles: Motonave diferente." :
                                 codigoError == 6 ? "Los Invoices no son compatibles: Fecha zarpe diferente." :
                                 codigoError == 7 ? "Los Invoices no son compatibles: Correlativo diferente." :
                                 "Los Invoices no son compatibles: Comuniquese con el área de sistemas.";

            }
            else
            {
                result.Mensaje = "Las facturas seleccionadas son compatibles para ser fusionadas.";
                Console.WriteLine(result.Mensaje);

                result.NuevoInvoiceId = "9" + result.ListaInvoices.Min(); //para que tome el invoice menor 
            }



            return result;
        }

        internal object MapInvoice(string invoice)
        {
            throw new NotImplementedException();
        }


        public List<SystemComexComercialListInvoiceDto> SystemComexCommercialInvoiceListInvoice(string Invoices)
        {
            List<SystemComexComercialListInvoiceDto> InvoiceList = new();
            SqlCommand cmd = new("VQspSystemComexCommercialInvoiceListInvoice", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Invoices", Invoices);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                SystemComexComercialListInvoiceDto dynData = new();
                {
                    dynData.VBELN = dr.GetString(0);
                    dynData.WBSTK = dr.GetString(1);
                    dynData.PEDIDO = dr.GetString(2);
                }
                ;
                InvoiceList.Add(dynData);
            }
            dr.Close();
            return InvoiceList;

        }
                    //SystemComexCommercialUpdateMergeInvoice

        public MergeInvoiceResultDto SystemComexCommercialUpdateMergeInvoice(string invoices)
        {
            var result = new MergeInvoiceResultDto();
            
            Console.WriteLine($"=== DEBUG INVOICES ===");
            Console.WriteLine($"Invoices exactos desde C#: '{invoices}'");
            Console.WriteLine($"Longitud: {invoices.Length}");
            Console.WriteLine($"Cada carácter: {string.Join(",", invoices.ToCharArray())}");
            Console.WriteLine($"===================");

        try
            {
                if (_connection.State != System.Data.ConnectionState.Open)
                    _connection.Open();

                var cmd = new SqlCommand("VQspSystemComexCommercialInvoiceGetListGroupByDelivery", _connection);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Invoices", invoices);

                var outputNuevoInvoice = new SqlParameter("@NuevoInvoice", System.Data.SqlDbType.NVarChar, 50)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                cmd.Parameters.Add(outputNuevoInvoice);

                var outputResultado = new SqlParameter("@Resultado", System.Data.SqlDbType.Bit)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                cmd.Parameters.Add(outputResultado);

                var outputMensaje = new SqlParameter("@Mensaje", System.Data.SqlDbType.NVarChar, 300)
                {
                    Direction = System.Data.ParameterDirection.Output
                };

                cmd.Parameters.Add(outputMensaje);

                cmd.ExecuteNonQuery();

                // DEBUG: Ver qué tipo de valor llega
                Console.WriteLine($"outputResultado.Value: {outputResultado.Value}");
                Console.WriteLine($"Tipo: {outputResultado.Value?.GetType()}");

                result.NuevoInvoice = outputNuevoInvoice.Value?.ToString() ?? string.Empty;

                // SOLUCIÓN: Manejo más robusto del boolean
                if (outputResultado.Value == null || outputResultado.Value == DBNull.Value)
                {
                    result.Resultado = false;
                }
                else
                {
                    // Maneja tanto boolean como integer
                    var value = outputResultado.Value;
                    if (value is bool boolValue)
                        result.Resultado = boolValue;
                    else if (value is int intValue)
                        result.Resultado = intValue != 0;
                    else
                        result.Resultado = Convert.ToBoolean(value);
                }

                Console.WriteLine($"Result.Resultado final: {result.Resultado}");
                 string mensaje = outputMensaje.Value?.ToString() ?? "";
                Console.WriteLine($"Mensaje del SP: '{mensaje}'");
                Console.WriteLine($"Result.Resultado final: {result.Resultado}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new MergeInvoiceResultDto { Resultado = false, NuevoInvoice = string.Empty };
            }
    }



    }

}