
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WebApplicationPlanta.SystemConfig;
using static WebApplicationPlanta.Models.SystemComexModel;


namespace WebApplicationPlanta.Repository
{
    public class SystemComexRepository : IDisposable
    {

        private static readonly string Server = SystemComexConfig.Configuration["DbServer"];
        private static readonly string Bd = SystemComexConfig.Configuration["DbName"];
        private static readonly string User = SystemComexConfig.Configuration["DbUser"];
        private static readonly string Password = SystemComexConfig.Configuration["DbPassword"];

        private readonly SqlConnection _connection;

        public SystemComexRepository()
        {
            _connection = new SqlConnection($"Data Source={Server};initial catalog={Bd};persist security info=True;user id={User};password={Password};");
            _connection.Open(); // abrimos la conexión una vez
        }

        /// <summary>
        /// Método para obtener los despachos de SNP
        /// </summary>
        public List<SystemComexDispatchSnpDto> SystemComexDispatchSnp(string Cajas)
        {

            List<SystemComexDispatchSnpDto> Despachos = [];

            SqlCommand cmd = new("VQspSystemComexDespachosSnp", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandTimeout = 900;
            cmd.Parameters.AddWithValue("@cajas", Cajas);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                SystemComexDispatchSnpDto Depacho = new();
                Depacho.Caja = dr[0].ToString();
                Depacho.FechaDespacho = dr[1].ToString();
                Depacho.Guia = dr[2].ToString();
                Depacho.NDeclProd = dr[3].ToString();
                Depacho.NDeclDesp = dr[4].ToString();
                Depacho.FechaEmpaque = dr[5].ToString();
                Depacho.Lote = dr[6].ToString();
                Depacho.ProductionDate = dr[7].ToString();
                Depacho.ProductoSnp = dr[8].ToString();
                Depacho.Producto = dr[9].ToString();
                Depacho.Material = dr[10].ToString();
                Depacho.Piezas = dr[11].ToString();
                Depacho.PesoEtiqueta = dr[12].ToString();
                Depacho.PesoNetoKG = dr[13].ToString();
                Depacho.FechaElaboracion = dr[14].ToString();
                Depacho.LotePrinc = dr[15].ToString();
                Depacho.CentroAct = dr[16].ToString();
                Despachos.Add(Depacho);
            }
            dr.Close(); // cerramos el lector

            return Despachos;
        }

        /// <summary>
        /// Método para obtener los despachos de COMEX
        /// </summary>
        public List<SystemComexDispatchComexDto> SystemComexDispatchComex(string Entregas)
        {
            List<SystemComexDispatchComexDto> Despachos = [];
            SqlCommand cmd = new("VQspSystemComexMonitor", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entregas", Entregas);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                SystemComexDispatchComexDto Despacho = new();
                Despacho.ENTREGA = dr[0].ToString();
                Despacho.PEDIDO = dr[1].ToString();
                Despacho.POCLIENTE = dr[2].ToString();
                Despacho.PEDIDOCLASE = dr[3].ToString();
                Despacho.PEDIDOESTADODES = dr[4].ToString();
                Despacho.ENTREGACLASE = dr[5].ToString();
                Despacho.ENTREGASESTADODES = dr[6].ToString();
                Despacho.CONSERVACION = dr[7].ToString();
                Despacho.CENTRO = dr[8].ToString();
                Despacho.CLIENTE = dr[9].ToString();
                Despacho.CLIENTENOMBRE = dr[10].ToString();
                Despacho.FECHACREACIONPEDIDO = dr[11].ToString();
                Despacho.FECHACREACIONENTREGA = dr[12].ToString();
                Despacho.FECHACONTABENTREGA = dr[13].ToString();
                Despacho.FECHAFACTURA = dr[14].ToString();
                Despacho.TRANSPORTE = dr[15].ToString();
                Despacho.ETA = dr[16].ToString();
                Despacho.ETD = dr[17].ToString();
                Despacho.FECHARECEPCIONCERTIFICADO = dr[18].ToString();
                Despacho.FECHAENVIODRAFT = dr[19].ToString();
                Despacho.FECHAENVIOFULLSET = dr[20].ToString();
                Despacho.FECHAENVIOORIGINALESDHL = dr[21].ToString();
                Despacho.FECHAVBCLIENTE = dr[22].ToString();
                Despacho.FECHASUBIDADOCU = dr[23].ToString();
                Despacho.NEPPEX = dr[24].ToString();
                Despacho.BL = dr[25].ToString();
                Despacho.AWB = dr[26].ToString();
                Despacho.CRT = dr[27].ToString();
                Despacho.CODEAUT = dr[28].ToString();
                Despacho.AOCS = dr[29].ToString();
                Despacho.DECLARACIONJURADA = dr[30].ToString();
                Despacho.TOTALDIASDRAFT = dr[31].ToString();
                Despacho.TOTALDIASFULLSET = dr[32].ToString();
                Despacho.TOTAL_DIAS_BL = dr[33].ToString();
                Despacho.KPI_FULL_SET = dr[34].ToString();
                Despacho.INDICADOR_ENTREGA = dr[35].ToString();
                Despacho.FACTURA = dr[36].ToString();
                Despacho.FACTURATRUBUTARIA = dr[37].ToString();
                Despacho.TRANSPORTENACTERRESTRE = dr[38].ToString();
                Despacho.AGENTEDECARGADES = dr[39].ToString();
                Despacho.NAVIERA = dr[40].ToString();
                Despacho.MATERIAL = dr[41].ToString();
                Despacho.MATERIALDES = dr[42].ToString();
                Despacho.LOTE = dr[43].ToString();
                Despacho.ESPECIE = dr[44].ToString();
                Despacho.PRODUCTO = dr[45].ToString();
                Despacho.ENVASE = dr[46].ToString();
                Despacho.CALIDAD = dr[47].ToString();
                Despacho.CALIBRE = dr[48].ToString();
                Despacho.CENTROCULTIVO = dr[49].ToString();
                Despacho.JAULA = dr[50].ToString();
                Despacho.KILOS = dr[51].ToString();
                Despacho.MODALIDADVENTA = dr[52].ToString();
                Despacho.PRECIO = dr[53].ToString();
                Despacho.CORRELATIVOINTERNO = dr[54].ToString();
                Despacho.EMPRESADESEGURODES = dr[55].ToString();
                Despacho.BOOKING = dr[56].ToString();
                Despacho.GUIADESPACHO = dr[57].ToString();
                Despacho.GUIADESPACHOFECHA = dr[58].ToString();
                Despacho.AOCSSOLICITANTE = dr[59].ToString();
                Despacho.AOCSEMPRESAORIGEN = dr[60].ToString();
                Despacho.AOCSELABORADOR = dr[61].ToString();
                Despacho.AOCSPAIS = dr[62].ToString();
                Despacho.MOTONAVE = dr[63].ToString();
                Despacho.CONTENEDOR = dr[64].ToString();
                Despacho.SELLO = dr[65].ToString();
                Despacho.DESTINOCARGA = dr[66].ToString();
                Despacho.MERCADO = dr[67].ToString();
                Despacho.DUS = dr[68].ToString();
                Despacho.ADUANASALIDADES = dr[69].ToString();
                Despacho.REQUIERECERTIFICADO = dr[70].ToString();
                Despacho.CERTIFICADONUMERO = dr[71].ToString();
                Despacho.PAIS = dr[72].ToString();
                Despacho.FECHAREALEXP = dr[73].ToString();

                Despachos.Add(Despacho);

            }

            dr.Close();

            return Despachos;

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