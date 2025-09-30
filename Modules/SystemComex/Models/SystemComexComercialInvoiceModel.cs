using System;
using System.Collections.Generic;

namespace WebApplicationPlanta.Models
{
    public class SystemComexComercialInvoiceModel
    {

        public class SystemComexComercialInvoiceDto
        {
            public string Invoice { get; set; } // VBELN
            public DateTime InvoiceDateFrom { get; set; } // ERDAT dd-MM-yyyy
            public string InvoiceDateFromFormatted => InvoiceDateFrom.ToString("dd-MM-yyyy");
            public string OurRefNumber { get; set; } // ZZCINR
            public string ApplicantImporterName { get; set; } // NAME1
            public string ApplicantImporterAddress { get; set; } // IMPORTER_ADDRESS_1
            public string ApplicantImporterPhone { get; set; } // IMPORTER_ADDRESS_2
            public string ApplicantImporterFax { get; set; } // IMPORTER_ADDRESS_3
            public string ApplicantImporterEmail { get; set; } // IMPORTER_ADDRESS_4
            public string NotifyName { get; set; } // NOTIFY

            public string NotifyAddress { get; set; } // NOTIFY_ADRESS_1
            public string NotifyPhone { get; set; } // NOTIFY_ADRESS_2
            public string NotifyFax { get; set; } // NOTIFY_ADRESS_3
            public string NotifyEmail { get; set; } // NOTIFY_ADRESS_4
            //
            // INVOICE KG
            //public double TotalAmountKg { get; set; } // POS_TOTAL_USD
            //public string NetWeightKgSum { get; set; } // SUM(KCMENG)
            //
            //
            // INVOICE LB
            //public string TotalAmountLb { get; set; } // SUM(ISNULL(LIBRASPRECIO,0))
            //public string NetWeightLb { get; set; } // KCMENG_LB // SUM(ISNULL(KCMENG_LB,0))
            // ----------------
            public string BillOfLadingAirWayBill { get; set; } // ZZSD_BL
            public string BoardingInstructions { get; set; } // REQUERIMIENTOS_INS
            public string Observations { get; set; } // OBSERVATIONS_INVOICE
            public string PortOfLoading { get; set; } // PORTOFLOADING
            public string ContractNumber { get; set; } // PO1
                                                       //public double GrossWeightKgSum { get; set; } // ((SUM(KCMENG) * ZZPCBR)/100)

            //public string TotalCases { get; set; } // SUM(POS_ZBTO)
            public string ContainerNumber { get; set; } // ZSDE_CONT
            public string KindOfPrice { get; set; } // PRICE_TERMS
            public string Seal { get; set; } // ZZSNRO
            public string PriceTerms { get; set; } // PRICE_TERMS
            public string Incoterms { get; set; } // INCO1
            public string MnVueloShipFlight { get; set; } // ZSDE_MNVS
            public string ForTransportation { get; set; } // TRANSPORTATION
            public string WayToPay { get; set; } // COND_PAGO
            public string Guia { get; set; } // GUIA
            public string LoadingPlacePlace { get; set; } // ZZORIG
            public DateTime PortOfShipmentSailingDate { get; set; } // ZZFZAP 
            public string PortOfShipmentSailingDateFormatted => PortOfShipmentSailingDate.ToString("dd-MM-yyyy");
            public string CargoDestinationPlace { get; set; } // ZSDE_DEST
            public DateTime CargoDestinationDate { get; set; } // ZZTDLL
            public string CargoDestinationDateFormatted => CargoDestinationDate.ToString("dd-MM-yyyy");
            public string MotoNave { get; set; } // ZSDE_MNVS
            public string Naviera { get; set; } // ZZNAVE
            public string Booking { get; set; } // ZZBOOK
            public string Temperature { get; set; } // ZZTEMP
            public string Instruction { get; set; } // ZZCINR
            public string Sellos { get; set; } // ZZSNRO

            public string AgenciaDeAduana { get; set; } // ZZDES_GUI
            // --
            // -- matriz con datos
            public string CommodityDescription { get; set; } // POS_MAKTX_COM
            public decimal Cases { get; set; } // POS_ZBTO
            public decimal QuantityKg { get; set; } // KCMENG
            public decimal UnitPriceKg { get; set; } // POS_UNIT_PRICE
            public decimal TotalUSDKg { get; set; } // POS_TOTAL_USD
            public decimal QuantityLb { get; set; } // KCMENG_LB
            public decimal UnitPriceLb { get; set; } // POS_UNIT_PRICE_LB
            public decimal TotalUSDLb { get; set; } // LIBRASPRECIO
            public decimal NetWeightKg { get; set; } // KCMENG
            public decimal GrossWeightKg { get; set; } // ((KCMENG * ZZPCBR)/100)
            public decimal GrossWeightLb { get; set; } // ((SUM(ISNULL(KCMENG_LB,0)) * ZZPCBR)/100)


        }

        public class SystemComexComercialInvoiceUpdateDto
        {
            public string Invoice { get; set; }
            // NAME1
            public string ApplicantImporterName { get; set; }
            // IMPORTER_ADDRESS_1
            public string ApplicantImporterAddress { get; set; }
            // IMPORTER_ADDRESS_2
            public string ApplicantImporterPhone { get; set; }
            // IMPORTER_ADDRESS_3
            public string ApplicantImporterFax { get; set; }
            // IMPORTER_ADDRESS_4
            public string ApplicantImporterEmail { get; set; }
            // NOTIFY
            public string NotifyName { get; set; }
            // NOTIFY_ADRESS1
            public string NotifyAddress { get; set; }
            // NOTIFY_ADRESS2
            public string NotifyPhone { get; set; }
            // NOTIFY_ADRESS3
            public string NotifyFax { get; set; }
            // NOTIFY_ADRESS4
            public string NotifyEmail { get; set; }
            // PORTOFLOADING
            public string PortOfLoading { get; set; }
            // PO1
            public string ContractNumber { get; set; }
            // ZZSD_BL
            public string BillOfLadingAirWayBill { get; set; }
            // ZSDE_CONT
            public string ContainerNumber { get; set; }
            // TRANSPORTATION
            public string ForTransportation { get; set; }
            // PRICE_TERMS
            public string KindOfPrice { get; set; }
            // ZSDE_MNVS
            public string MnVueloShipFlight { get; set; }
            // ZZSNRO
            public string Seal { get; set; }
            // ERDAT
            public DateTime InvoiceDateFrom { get; set; }
            // OBSERVATIONS_INVOICE
            public string Observations { get; set; }
            // REQUERIMIENTOS_INS
            public string BoardingInstructions { get; set; }

        }

        //fusión de entrega
        public class SystemComexComercialCompatibilityDto
        {
            public bool EsCompatible { get; set; }
            public string Mensaje { get; set; }

            public string InvoicesOriginales { get; set; }
            public List<string> ListaInvoices { get; set; }

            public string Invoices { get; set; } // VBELN
            public string LoadDestination { get; set; } //  ZSD_DEST
            public string Importer { get; set; } // NAME1
            public string MotoNave { get; set; } // ZSD_MNVS
            public DateTime? FechaZarpe { get; set; } // ZZFZAP
            public string OurRefNum { get; set; } // ZZCINR

            public int CantidadInvoices { get; set; }
            public string NuevoInvoiceId { get; set; }
            public int CodigoError { get; set; }
            public string CombinacionesUnicas { get; set; }

        }

        public class SystemComexComercialInvoiceGetListByDeliveryDto
        {
            public string VBELN { get; set; }
            public string POSNR { get; set; }
            public string PO1 { get; set; }
            public DateTime ERDAT { get; set; }
            public string NAME1 { get; set; }
            public string IMPORTER_ADDRESS_1 { get; set; }
            public string IMPORTER_ADDRESS_2 { get; set; }
            public string IMPORTER_ADDRESS_3 { get; set; }
            public string IMPORTER_ADDRESS_4 { get; set; }
            public string NOTIFY { get; set; }
            public string NOTIFY_ADRESS1 { get; set; }
            public string NOTIFY_ADRESS2 { get; set; }
            public string NOTIFY_ADRESS3 { get; set; }
            public string NOTIFY_ADRESS4 { get; set; }
            public string ZSDE_PURDES { get; set; }
            public string ZZDES_GUI { get; set; }
            public string ZSD_DEST { get; set; }
            public string ZSD_CONT { get; set; }
            public decimal BTGEW { get; set; }
            public decimal NTGEW { get; set; }
            public int ANZPK { get; set; }
            public string INCO1 { get; set; }
            public string ZSDE_MNVS { get; set; }
            public string PRICE_TERMS { get; set; }
            public string ZZSNRO { get; set; }
            public string ZZCINR { get; set; }
            public string ZZSD_BL { get; set; }
            public DateTime ZZTDLL { get; set; }
            public string PORTOFLOADING { get; set; }
            public string TRANSPORTATION { get; set; }
            public string COND_PAGO { get; set; }
            public string OBSERVATIONS { get; set; }
            public string OBSERVATIONS_INVOICE { get; set; }
            public string REQUERIMIENTOS_INS { get; set; }
            public DateTime REGTIME { get; set; }
            public string SYUNAME { get; set; }
            public string SYMANDT { get; set; }
            public string ZZPCBR { get; set; }
            public string GUIA { get; set; }
            public string ZZBOOK { get; set; }
            public string ZSDE_TEMP { get; set; }
            public string ZZNAVE { get; set; }
            public string ZZFZAP { get; set; }
            public string ZZORIG { get; set; }
            public decimal KCMENG { get; set; }
            public decimal KCMENG_LB { get; set; }
            public decimal LIBRAS { get; set; }
            public decimal LIBRASPRECIO { get; set; }
            public string PEDIDO { get; set; }
            public decimal POS_NET_WEIGHT { get; set; }
            public decimal POS_GROSS_WEIGHT { get; set; }
            public string POS_MAKTX { get; set; }
            public string POS_MAKTX_COM { get; set; }
            public decimal POS_UNIT_PRICE { get; set; }
            public decimal POS_UNIT_PRICE_LB { get; set; }
            public int POS_ZBTO { get; set; }
            public decimal POS_TOTAL_USD { get; set; }
            public decimal LIBRAS_STR { get; set; }
            public string KILOS_STR { get; set; }
            public decimal LIBRAS_PRECIO_STR { get; set; }
            public decimal TOTAL_LIBRAS_STR { get; set; }
            public decimal TOTAL_KILOS_STR { get; set; }
            public decimal TOTAL_AMOUNT_LB { get; set; }
            public string WBSTK { get; set; }
            public string RUDATE { get; set; }
            public DateTime RDATE { get; set; }
            public short RTYPE { get; set; }

        }

        public class SystemComexComercialListInvoiceDto
        {
            public string VBELN { get; set; }
            public string WBSTK { get; set; }
            public string PEDIDO { get; set; }
        }

        public class MergeInvoiceResultDto 
        {
            public string NuevoInvoice { get; set; }
            public bool Resultado { get; set; }
        }

    }
}
