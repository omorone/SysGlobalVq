using System;

namespace WebApplicationPlanta.Models
{
    public class SystemComexModel
    {
        public class SystemComexDispatchSnpDto
        {
            public string Caja { get; set; }
            public string FechaDespacho { get; set; }
            public string Guia { get; set; }
            public string NDeclProd { get; set; }
            public string NDeclDesp { get; set; }
            public string FechaEmpaque { get; set; }
            public string Lote { get; set; }
            public string ProductionDate { get; set; }
            public string ProductoSnp { get; set; }
            public string Producto { get; set; }
            public string Material { get; set; }
            public string Piezas { get; set; }
            public string PesoEtiqueta { get; set; }
            public string PesoNetoKG { get; set; }
            public string FechaElaboracion { get; set; }
            public string LotePrinc { get; set; }
            public string CentroAct { get; set; }
        }

        public class SystemComexDispatchComexDto
        {
            public string ENTREGA { get; set; }
            public string PEDIDO { get; set; }
            public string POCLIENTE { get; set; }
            public string PEDIDOCLASE { get; set; }
            public string PEDIDOESTADODES { get; set; }
            public string ENTREGACLASE { get; set; }
            public string ENTREGASESTADODES { get; set; }
            public string CONSERVACION { get; set; }
            public string CENTRO { get; set; }
            public string CLIENTE { get; set; }
            public string CLIENTENOMBRE { get; set; }
            public string FECHACREACIONPEDIDO { get; set; }
            public string FECHACREACIONENTREGA { get; set; }
            public string FECHACONTABENTREGA { get; set; }
            public string FECHAFACTURA { get; set; }
            public string TRANSPORTE { get; set; }
            public string ETA { get; set; }
            public string ETD { get; set; }
            public string FECHARECEPCIONCERTIFICADO { get; set; }
            public string FECHAENVIODRAFT { get; set; }
            public string FECHAENVIOFULLSET { get; set; }
            public string FECHAENVIOORIGINALESDHL { get; set; }
            public string FECHAVBCLIENTE { get; set; }
            public string FECHASUBIDADOCU { get; set; }
            public string NEPPEX { get; set; }
            public string BL { get; set; }
            public string AWB { get; set; }
            public string CRT { get; set; }
            public string CODEAUT { get; set; }
            public string AOCS { get; set; }
            public string DECLARACIONJURADA { get; set; }
            public string TOTALDIASDRAFT { get; set; }
            public string TOTALDIASFULLSET { get; set; }
            public string TOTAL_DIAS_BL { get; set; }
            public string KPI_FULL_SET { get; set; }
            public string INDICADOR_ENTREGA { get; set; }
            public string FACTURA { get; set; }
            public string FACTURATRUBUTARIA { get; set; }
            public string TRANSPORTENACTERRESTRE { get; set; }
            public string AGENTEDECARGADES { get; set; }
            public string NAVIERA { get; set; }
            public string MATERIAL { get; set; }
            public string MATERIALDES { get; set; }
            public string LOTE { get; set; }
            public string ESPECIE { get; set; }
            public string PRODUCTO { get; set; }
            public string ENVASE { get; set; }
            public string CALIDAD { get; set; }
            public string CALIBRE { get; set; }
            public string CENTROCULTIVO { get; set; }
            public string JAULA { get; set; }
            public string KILOS { get; set; }
            public string MODALIDADVENTA { get; set; }
            public string PRECIO { get; set; }
            public string CORRELATIVOINTERNO { get; set; }
            public string EMPRESADESEGURODES { get; set; }
            public string BOOKING { get; set; }
            public string GUIADESPACHO { get; set; }
            public string GUIADESPACHOFECHA { get; set; }
            public string AOCSSOLICITANTE { get; set; }
            public string AOCSEMPRESAORIGEN { get; set; }
            public string AOCSELABORADOR { get; set; }
            public string AOCSPAIS { get; set; }
            public string MOTONAVE { get; set; }
            public string CONTENEDOR { get; set; }
            public string SELLO { get; set; }
            public string DESTINOCARGA { get; set; }
            public string MERCADO { get; set; }
            public string DUS { get; set; }
            public string ADUANASALIDADES { get; set; }
            public string REQUIERECERTIFICADO { get; set; }
            public string CERTIFICADONUMERO { get; set; }
            public string PAIS { get; set; }
            public string FECHAREALEXP { get; set; }
        }


    }
}
