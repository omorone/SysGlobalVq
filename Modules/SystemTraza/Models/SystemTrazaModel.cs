using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApplicationPlanta.Controllers;

namespace WebApplicationPlanta.Models
{	
	public class SystemTrazaModel
	{

		#region "1   - Estatus de Instrucción"
		#region "1.1 - Estatus de instrucción, buscar por rango de fecha"
		public class SystemTrazaAocsDto
		{
			public int AocsID { get; set; }
			public string FolioSAP { get; set; }
			public string Archivo { get; set; }
			public int Version { get; set; }
			public string CodAut { get; set; }
			public string CodAuntPass { get; set; }
			public string Observacion1 { get; set; }
			public DateTime FechaCreacion { get; set; }
			public string RegistradoPor { get; set; }
			public DateTime FechaActualizacion { get; set; }
			public string ActualizadoPor { get; set; }
			public string FechaCreacionFormatted => FechaCreacion.ToString("dd-MM-yyyy HH:mm:ss");
			public string FechaActualizacionFormatted => FechaActualizacion.ToString("dd-MM-yyyy HH:mm:ss");

		}
	
		#endregion
		#region "1.2 - Estatus de instrucción, descargar documento XML"

		#endregion
		#region "1.3 - Estatus de instrucción, actualizar registro AOCS"
		public class SystemTrazaAocsUpdateDto
		{
			public int AocsId { get; set; }
			public string AocsCodaut { get; set; }
			public string AocsClaveCodaut { get; set; }
			public string AocsObservacion { get; set; }
			public string AocsRuUser { get; set; }
		}

		#endregion
		#region "1.4 - Estatus de instrucción, actualizar multiples registros AOCS"
		public class SystemTrazaAocsUpdateMultiDto
		{
			public List<int> AocsId { get; set; }
			public string AocsCodaut { get; set; }
			public string AocsClaveCodaut { get; set; }
			public string AocsRuUser { get; set; }
		}


		#endregion
		#endregion

		#region "1.5   - Preparar AOCS"
		#region "1.6 - Buscar por Folio SAP"

		public class SystemTrazaAocsProductSnpDto
		{
			public string Folio { get; set; }
			public string FolioSAP { get; set; }
			public string Especie { get; set; }
			public string Producto { get; set; }
			public DateTime FechaElab { get; set; }
			public string Codigo { get; set; }
			public decimal N_Envases { get; set; }
			public decimal Peso_Envase { get; set; }
			public decimal PesoNeto { get; set; }
			public DateTime FechaVcto { get; set; }
			public string Unidad { get; set; }
			public int Piezas { get; set; }
			public string TipoElab { get; set; }
			public string CodigoSnp { get; set; }
			public string FechaElabFormatted => FechaElab.ToString("dd-MM-yyyy");
			public string FechaVctoFormatted => FechaVcto.ToString("dd-MM-yyyy");
		}

		#endregion
		#region "1.7 - Guardar nuevo registro AOCS

		// Almacen
		public class SystemTrazaAocsAlmacenDto
		{
			public int SnpAlmacenID { get; set; }
			public string Codigo { get; set; }
			public string Nombre { get; set; }
			public string Direccion { get; set; }
			public byte Rtype { get; set; }
			public int Estado {get; set;}
			public string Usuario { get; set; }
		}
		#endregion

		#region "1.8 - Tipo de Caja"
		public class SystemTrazaAocsTipoDeCajaDto
		{
			public int CajaID { get; set; }
			public string Nombre { get; set; }
			public byte Rtype { get; set; }
		}
		#endregion

		#region "1.9 - Total productos"
		public class SystemTrazaAocsProductSnpTotalesDto
		{
			public decimal TotalCajas { get; set; } = 0;
			public decimal TotalPiezas { get; set; } = 0;
			public decimal TotalKilos { get; set; } = 0;
		}



		// Guardar 
		public class SystemTrazaAocsNewDto
		{
			public string FolioSap { get; set; }
			public string TipoDeCaja { get; set; }
			public string Almacenes { get; set; }
			public string Observacion { get; set; }
			public string Ruuser { get; set; }

		}


		#endregion
		#endregion

		public class SystemTrazaProductoDto
		{
			public int CodProd {get; set;}
			public string Especie {get; set;}
			public string ProductoNombre {get; set;}
			public string EspecieCientifico {get; set;}
			public string LineaElaboracion {get; set;}
			public string ProductoTipo {get; set;}
			public string Presentacion {get; set;}
			public string TipoPresentacion {get; set;}
			public string ProductoDescripcion {get; set;}
		}

		public class SystemTrazaAocsProductoInsertDto
		{
			public int CodProd { get; set; }
			public string Especie { get; set; }
			public string ProductoNombre { get; set; }
			public string EspecieCientifico { get; set; }
			public string LineaElaboracion { get; set; }
			public string ProductoTipo { get; set; }
			public string Presentacion { get; set; }
			public string TipoPresentacion { get; set; }
			public string ProductoDescripcion { get; set; }
		}

	}
}