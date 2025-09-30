
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WebApplicationPlanta.SystemConfig;
using static WebApplicationPlanta.Models.SystemTrazaModel;

namespace WebApplicationPlanta.Repository
{
    public class SystemTrazaRepository : IDisposable
    {


        private static readonly string Server = SystemTrazaConfig.Configuration["DbServer"];
        private static readonly string Bd = SystemTrazaConfig.Configuration["DbName"];
        private static readonly string User = SystemTrazaConfig.Configuration["DbUser"];
        private static readonly string Password = SystemTrazaConfig.Configuration["DbPassword"];

        private readonly SqlConnection _connection;

        public SystemTrazaRepository()
        {
            _connection = new SqlConnection($"Data Source={Server};initial catalog={Bd};persist security info=True;user id={User};password={Password};");
            _connection.Open(); // abrimos la conexión una vez
        }


    /// <summary>
    /// Método para obtener las AOCS por rangos de fecha
    /// </summary>
	public List<SystemTrazaAocsDto> SystemTrazaAocsList(string Inicio, string Fin)
		{
			
			List<SystemTrazaAocsDto> AocsList = new();

			SqlCommand cmd = new("VQspSystemTrazaLlenarAvance", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Desde", Inicio);
			cmd.Parameters.AddWithValue("@Hasta", Fin);
			SqlDataReader dr = cmd.ExecuteReader();

			while (dr.Read())
			{
				SystemTrazaAocsDto dynData = new()
				{
					AocsID = dr.GetInt32(0),
					FolioSAP = dr.GetString(1),
					Archivo = dr.GetString(2),
					Version = dr.GetInt32(3),
					CodAut = dr.GetString(4),
					CodAuntPass = dr.GetString(5),
					Observacion1 = dr.GetString(6),
					FechaCreacion = dr.GetDateTime(7),
					RegistradoPor = dr.GetString(8),
					FechaActualizacion = dr.GetDateTime(9),
					ActualizadoPor = dr.GetString(10)
				};
				AocsList.Add(dynData);
			}
			dr.Close();
			
			return AocsList;
		}
    
    		public string SystemTrazaAocsGetXML(int id)
		{
			
			string resultados = "";
			SqlCommand cmd = new("VQspSystemTrazaLlenarAvanceGetXML", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@AocsID", id);

			SqlDataReader dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				resultados = dr.GetString(0);
			}
            dr.Close();

			

			return resultados;
		}

        /// <summary>
        /// Método para actualizar AOCS
        /// </summary>
        public void SystemTrazaAocsUpdate(SystemTrazaAocsUpdateDto AocsUpdateDto)
		{
			SqlCommand cmd = new("VQspSystemTrazaPrepararAocsActualizar", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@AocsID", AocsUpdateDto.AocsId);
			cmd.Parameters.AddWithValue("@codAut", AocsUpdateDto.AocsCodaut);
			cmd.Parameters.AddWithValue("@codAuntPass", AocsUpdateDto.AocsClaveCodaut);
			cmd.Parameters.AddWithValue("@observacion1", AocsUpdateDto.AocsObservacion);
			cmd.Parameters.AddWithValue("@Ruuser", AocsUpdateDto.AocsRuUser);
			cmd.ExecuteNonQuery();
		
		}

	public void SystemTrazaAocsUpdateMulti(int AocsId, string CodAut, string ClaveCodAut, string RuUser)
	{
    	SqlCommand cmd = new("VQspSystemTrazaPrepararAocsActualizarMulti", _connection);
    	cmd.CommandType = System.Data.CommandType.StoredProcedure;
    	cmd.Parameters.AddWithValue("@AocsID", AocsId);
    	cmd.Parameters.AddWithValue("@codAut", CodAut);
    	cmd.Parameters.AddWithValue("@codAuntPass", ClaveCodAut);
    	cmd.Parameters.AddWithValue("@Ruuser", RuUser);
    	cmd.ExecuteNonQuery();
	}




        /// <summary>
        /// Método para obtener los productos del Folio SAP
        /// </summary>
        public List<SystemTrazaAocsProductSnpDto> SystemTrazaAocsBuscarFolioSap(string FolioSap)
		{

			List<SystemTrazaAocsProductSnpDto> SystemTrazaAocsProductSnpList = new();

			SqlCommand cmd = new("VQspSystemTrazaPrepararAocs", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@FolioSap", FolioSap);
			SqlDataReader dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				SystemTrazaAocsProductSnpDto dyData = new()
				{
					Folio = dr.GetString(0),
					FolioSAP = dr.GetString(1),
					Especie = dr.GetString(2),
					Producto = dr.GetString(3),
					FechaElab = dr.GetDateTime(4),
					Codigo = dr.GetString(5), // lote
					N_Envases = dr.GetInt32(6),
					Peso_Envase = dr.GetDecimal(7),
					PesoNeto = dr.GetDecimal(8),
					FechaVcto = dr.GetDateTime(9),
					Unidad = dr.GetString(10),
					Piezas = dr.GetInt32(11),
					TipoElab = dr.GetString(12),
					CodigoSnp = dr.GetString(13)
				};
				SystemTrazaAocsProductSnpList.Add(dyData);
			}
			dr.Close();

			return SystemTrazaAocsProductSnpList;
		}

        /// <summary>
        /// Método para obtener los almacenes
        /// </summary>
        public List<SystemTrazaAocsAlmacenDto> SystemTrazaAocsAlmacenList(bool isAdmin = false)
		{
			
			List<SystemTrazaAocsAlmacenDto> AlmacenList = new();

			SqlCommand cmd = new(isAdmin ? "VQspSystemTrazaPrepararAocsListaAlmacenesAdmin":"VQspSystemTrazaPrepararAocsListaAlmacenes", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
			SqlDataReader dr = cmd.ExecuteReader();

			while (dr.Read())
			{
				SystemTrazaAocsAlmacenDto almacen = new()
				{
					SnpAlmacenID = dr.GetInt32(0),
					Codigo = dr.GetString(1),
					Nombre = dr.GetString(2),
					Direccion = dr.GetString(3),
					Rtype = dr.GetByte(4),
					Estado = dr.GetInt32(5)
				};
				AlmacenList.Add(almacen);
			}
			dr.Close();
			
			return AlmacenList;

		}

        public List<SystemTrazaAocsTipoDeCajaDto> SystemTrazaAocsTipoDeCajaList()
		{
			List<SystemTrazaAocsTipoDeCajaDto> TipoDeCajaList = new();

			SqlCommand cmd = new("VQspSystemTrazaPrepararAocsListaCajas", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
			SqlDataReader dr = cmd.ExecuteReader();

			while (dr.Read())
			{
				SystemTrazaAocsTipoDeCajaDto caja = new()
				{
					CajaID = dr.GetInt32(0),
					Nombre = dr.GetString(1),
					Rtype = dr.GetByte(2)
				};
				TipoDeCajaList.Add(caja);
			}
			dr.Close();
			return TipoDeCajaList;
		}

        public void SystemTrazaPrepararAocsGuardar(SystemTrazaAocsNewDto SystemTrazaAocsNew)
		{
			
			SqlCommand cmd = new SqlCommand("VQspSystemTrazaPrepararAocsGuardar", _connection);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandTimeout = 900; // 15 minutos
				cmd.Parameters.AddWithValue("@Almacen", SystemTrazaAocsNew.Almacenes);
				cmd.Parameters.AddWithValue("@Caja", SystemTrazaAocsNew.TipoDeCaja);
				cmd.Parameters.AddWithValue("@Observacion", SystemTrazaAocsNew.Observacion);
				cmd.Parameters.AddWithValue("@FolioSap", SystemTrazaAocsNew.FolioSap);
				cmd.Parameters.AddWithValue("@Ruuser", SystemTrazaAocsNew.Ruuser);
                cmd.ExecuteNonQuery();
			}
			
		//Método para Insertar Alamacenes
		public void SystemTrazaPrepararAocsInsertarAlmacen(SystemTrazaAocsAlmacenDto SystemTrazaAocsAlmacenInsert)
		{
			SqlCommand cmd = new("VQspSystemTrazaPrepararAocsInsertarAlmacen", _connection);
			cmd.CommandType = System.Data.CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@Codigo", SystemTrazaAocsAlmacenInsert.Codigo);
			cmd.Parameters.AddWithValue("@Nombre", SystemTrazaAocsAlmacenInsert.Nombre);
			cmd.Parameters.AddWithValue("@Direccion", SystemTrazaAocsAlmacenInsert.Direccion);
			cmd.Parameters.AddWithValue("@Estado", SystemTrazaAocsAlmacenInsert.Estado);
			cmd.Parameters.AddWithValue("@Usuario", SystemTrazaAocsAlmacenInsert.Usuario);
			cmd.ExecuteNonQuery();
		}



        public void Dispose()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();

            }
            _connection.Dispose();
        }

	
	public void SystemTrazaAocsAlmacenUpdate(SystemTrazaAocsAlmacenDto SystemTrazaAocsAlmacenUpdate)
	{
		SqlCommand cmd = new("VQspSystemTrazaPrepararAocsActualizarAlmacen", _connection);
		cmd.CommandType = System.Data.CommandType.StoredProcedure;
		cmd.Parameters.AddWithValue("@Codigo", SystemTrazaAocsAlmacenUpdate.Codigo);
		cmd.Parameters.AddWithValue("@Nombre", SystemTrazaAocsAlmacenUpdate.Nombre);	
		cmd.Parameters.AddWithValue("@Direccion", SystemTrazaAocsAlmacenUpdate.Direccion);
		cmd.Parameters.AddWithValue("@Estado", SystemTrazaAocsAlmacenUpdate.Estado);
		cmd.Parameters.AddWithValue("@Usuario", SystemTrazaAocsAlmacenUpdate.Usuario);
		cmd.ExecuteNonQuery();
	}

	public List<SystemTrazaProductoDto> SystemTrazaAocsProductoList()
	{
		List<SystemTrazaProductoDto> ProductoList = new();

		SqlCommand cmd = new("VQspSystemTrazaPrepararAocsListaProductos", _connection);
		cmd.CommandType = System.Data.CommandType.StoredProcedure;
		SqlDataReader dr = cmd.ExecuteReader();

		while(dr.Read())
		{
			SystemTrazaProductoDto producto = new()
			{
				CodProd = dr.GetInt32(0),
				Especie = dr.GetString(1),
				ProductoNombre = dr.GetString(2),
				EspecieCientifico = dr.GetString(3),
				LineaElaboracion = dr.GetString(4),
				ProductoTipo = dr.GetString(5),
				Presentacion = dr.GetString(6),
				TipoPresentacion = dr.GetString(7),
				ProductoDescripcion = dr.GetString(8)
			};
			ProductoList.Add(producto);
		}
		dr.Close();
		return ProductoList;
	}

	public void SystemTrazaAocsProductoInsert(SystemTrazaAocsProductoInsertDto SystemTrazaAocsProductoInsert)
	{
		SqlCommand cmd = new("VQspSystemTrazaPrepararAocsInsertarProducto", _connection);
		cmd.CommandType = System.Data.CommandType.StoredProcedure;
		cmd.Parameters.AddWithValue("@CodProd", SystemTrazaAocsProductoInsert.CodProd);
		cmd.Parameters.AddWithValue("@Especie", SystemTrazaAocsProductoInsert.Especie);
		cmd.Parameters.AddWithValue("@ProductoNombre", SystemTrazaAocsProductoInsert.ProductoNombre);
		cmd.Parameters.AddWithValue("@EspecieCientifico", SystemTrazaAocsProductoInsert.EspecieCientifico);
		cmd.Parameters.AddWithValue("@LineaElaboracion", SystemTrazaAocsProductoInsert.LineaElaboracion);
		cmd.Parameters.AddWithValue("@ProductoTipo", SystemTrazaAocsProductoInsert.ProductoTipo);
		cmd.Parameters.AddWithValue("@Presentacion", SystemTrazaAocsProductoInsert.Presentacion);
		cmd.Parameters.AddWithValue("@TipoPresentacion", SystemTrazaAocsProductoInsert.TipoPresentacion);
		cmd.Parameters.AddWithValue("@ProductoDescripcion", SystemTrazaAocsProductoInsert.ProductoDescripcion);
		cmd.ExecuteNonQuery();
	}


    }

}


