using Microsoft.AspNetCore.Mvc;
using System;
using System.Dynamic;
using WebApplicationPlanta.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Text;
using WebApplicationPlanta.Repository;
using static WebApplicationPlanta.Models.SystemTrazaModel;


namespace WebApplicationPlanta.Modules.SystemTraza.Controllers
{
    public class SystemTrazaController : Controller
    {
       
        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();
        
        private readonly SystemTrazaRepository  _repositorio = new();


        #region "Estatus de Instrucción"
        
        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpGet("daceaa79-316f-49e4-8f27-e2626746102a/{datefrom?}/{dateto?}")]
        public IActionResult Index(string datefrom = null, string dateto = null)
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            List<SystemTrazaAocsDto> AocsList = new();

            if (string.IsNullOrEmpty(datefrom) || string.IsNullOrEmpty(dateto))
            {
                datefrom = DateTime.Now.ToString("yyyy-MM-dd");
                dateto = DateTime.Now.ToString("yyyy-MM-dd");
            }
            else
            {
                
                AocsList = _repositorio.SystemTrazaAocsList($"{datefrom}", $"{dateto}");
            }

            ViewBag.AocsLista = AocsList;
            ViewBag.DateFrom = datefrom;
            ViewBag.DateTo = dateto;

            return View();

        }

        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpGet("638bb6ca-5e9c-4e15-a10b-19e46826ae80/{id?}/{nombre?}")]
        public IActionResult SystemTrazaAocsGetXML(int id, string nombre)
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            
            string docXML = _repositorio.SystemTrazaAocsGetXML(id);
            byte[] xmlBytes = Encoding.UTF8.GetBytes(docXML);

            return File(xmlBytes, "application/xml", $"{nombre}.xml");
        }
        
        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpPost("0777a5e3-c633-47e7-afe0-90b0d847ca03")]
        public IActionResult SystemTrazaAocsUpdate(int AocsId, string AocsCodaut, string AocsClaveCodaut, string AocsObservacion)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte al administrador del sistema por favor";

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            
            SystemTrazaAocsUpdateDto AocsUpdateDto = new();

            AocsUpdateDto.AocsId = AocsId;
            AocsUpdateDto.AocsCodaut = AocsCodaut;
            AocsUpdateDto.AocsClaveCodaut = AocsClaveCodaut;
            AocsUpdateDto.AocsObservacion = AocsObservacion;
            AocsUpdateDto.AocsRuUser = UserAD.UserName;
            _repositorio.SystemTrazaAocsUpdate(AocsUpdateDto);

            respuesta.estado = "ok";
            respuesta.msg = "Datos actualizados correctamente";

            return Ok(respuesta);
        }

        #endregion

        #region "Estatus de Instrucción, Actualizar multiples registros AOCS"
        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpPost("6dd8bb90-7dc2-4e34-a5b2-81b2a9462f94")]
        public IActionResult SystemTrazaAocsUpdateMulti(List<int> AocsId, string AocsCodaut, string AocsClaveCodaut)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte al administrador del sistema por favor";

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            foreach (int id in AocsId)
            {
                _repositorio.SystemTrazaAocsUpdateMulti(id, AocsCodaut, AocsClaveCodaut, UserAD.UserName);
            }

            respuesta.estado = "ok";
            respuesta.msg = "Datos actualizados correctamente";

            return Ok(respuesta);
        }
        
        #endregion

        # region "Prepara AOCS"

        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpGet("58b9767e-5187-4197-bc67-c9c62a46ce04/{FolioSap?}")]
        public IActionResult SystemTrazaAocsNew(string FolioSAP)
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            
            List<SystemTrazaAocsProductSnpDto> SystemTrazaAocsProductSnpList = new();
            List<SystemTrazaAocsAlmacenDto> SystemTrazaAocsAlmacenList = new();
            List<SystemTrazaAocsTipoDeCajaDto> SystemTrazaAocsTipoDeCajaList = new();
            SystemTrazaAocsProductSnpTotalesDto SystemTrazaAocsProductSnpTotals = new();

            if (!string.IsNullOrEmpty(FolioSAP))
            {
                
                
                SystemTrazaAocsProductSnpList = _repositorio.SystemTrazaAocsBuscarFolioSap(FolioSAP);
                
                if (SystemTrazaAocsProductSnpList.Count > 0)
                {
                    SystemTrazaAocsProductSnpTotals = new SystemTrazaAocsProductSnpTotalesDto
                    {
                        TotalCajas = SystemTrazaAocsProductSnpList?.Sum(x => x.N_Envases) ?? 0,
                        TotalPiezas = SystemTrazaAocsProductSnpList?.Sum(x => x.Piezas) ?? 0,
                        TotalKilos = SystemTrazaAocsProductSnpList?.Sum(x => x.PesoNeto) ?? 0
                    };
                    SystemTrazaAocsAlmacenList = _repositorio.SystemTrazaAocsAlmacenList();
                    SystemTrazaAocsTipoDeCajaList = _repositorio.SystemTrazaAocsTipoDeCajaList();
                    
                }
                
            }

            ViewBag.FolioSapIn = FolioSAP;
            ViewBag.SystemTrazaAocsProductSnpList = SystemTrazaAocsProductSnpList;
            ViewBag.SystemTrazaAocsAlmacenList = SystemTrazaAocsAlmacenList;
            ViewBag.SystemTrazaAocsTipoDeCajaList = SystemTrazaAocsTipoDeCajaList;
            ViewBag.SystemTrazaAocsProductSnpTotals = SystemTrazaAocsProductSnpTotals;

            return View();
        }

        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpPost("beda9df4-becf-4bd7-89a1-37483a5debfc")]
        public IActionResult SystemTrazaAocsNewSave(string FolioSap, string TipoDeCaja, string Almacenes, string Observacion)
        {
            
            var user = HttpContext.User; 
            UserAD = UserService.GetUserDataAsync(user); 
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user); 

            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";
            
            
            SystemTrazaAocsNewDto SystemTrazaAocsNew = new();
            SystemTrazaAocsNew.FolioSap = FolioSap;
            SystemTrazaAocsNew.Almacenes = Almacenes;
            SystemTrazaAocsNew.TipoDeCaja = TipoDeCaja;
            SystemTrazaAocsNew.Observacion = Observacion;
            SystemTrazaAocsNew.Ruuser = UserAD.UserName;

            _repositorio.SystemTrazaPrepararAocsGuardar(SystemTrazaAocsNew);

            respuesta.estado = "ok";
            respuesta.msg = "Datos guardados correctamente";

            return Ok(respuesta);
        }
        
        #endregion

        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpGet("7d9ba3e7-9ab3-4ee5-89b1-bbb8ea0960f2")]
        public IActionResult SystemTrazaAocsAlmacenList()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            List<SystemTrazaAocsAlmacenDto> SystemTrazaAocsAlmacenList = new();
            bool isAdmin = true;
            SystemTrazaAocsAlmacenList = _repositorio.SystemTrazaAocsAlmacenList(isAdmin);

            ViewBag.SystemTrazaAocsAlmacenList = SystemTrazaAocsAlmacenList;

            return View();
        }

        [Authorize(Policy = "Policy_SystemTraza")]
        [HttpPost("1a577218-0d49-4f95-affb-c5ba2e8162bb")]
        public IActionResult SystemTrazaAocsAlmacenInsert(string Codigo, string Nombre, string Direccion, int Estado, string Usuario)
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            SystemTrazaAocsAlmacenDto SystemTrazaAocsAlmacenNew = new();
            SystemTrazaAocsAlmacenNew.Codigo = Codigo;
            SystemTrazaAocsAlmacenNew.Nombre = Nombre;
            SystemTrazaAocsAlmacenNew.Direccion = Direccion;
            SystemTrazaAocsAlmacenNew.Estado = Estado;
            SystemTrazaAocsAlmacenNew.Usuario = UserAD.UserName;

            _repositorio.SystemTrazaPrepararAocsInsertarAlmacen(SystemTrazaAocsAlmacenNew);

            respuesta.estado = "ok";
            respuesta.msg = "Datos guardados correctamente";

            return Ok(respuesta);
        }

    [Authorize(Policy = "Policy_SystemTraza")]
    [HttpPost("e0cc7d2e-33eb-4d3c-80c8-2a9674241fee")]
    
    public IActionResult SystemTrazaAocsAlmacenUpdate(string Codigo, string Nombre, string Direccion, int Estado, string Usuario)
    {
        var user = HttpContext.User;
        UserAD = UserService.GetUserDataAsync(user);
        SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

        dynamic respuesta = new ExpandoObject();
        respuesta.estado = "error";
        respuesta.msg = "Contacte con el administrador del sistema";

        SystemTrazaAocsAlmacenDto SystemTrazaAocsAlmacenUpdate = new();
        SystemTrazaAocsAlmacenUpdate.Codigo = Codigo;
        SystemTrazaAocsAlmacenUpdate.Nombre = Nombre;
        SystemTrazaAocsAlmacenUpdate.Direccion = Direccion;
        SystemTrazaAocsAlmacenUpdate.Estado = Estado;
        SystemTrazaAocsAlmacenUpdate.Usuario = UserAD.UserName;

        _repositorio.SystemTrazaAocsAlmacenUpdate(SystemTrazaAocsAlmacenUpdate);

        respuesta.estado = "ok";
        respuesta.msg = "Datos actualizados correctamente";

        return Ok(respuesta);
    }

    [Authorize(Policy = "Policy_SystemTraza")]
    [HttpGet("f7b3b3b4-1b3b-4b3b-8b3b-1b3b3b3b3b3b")]
    public IActionResult SystemTrazaAocsProductoList()
    {
        var user = HttpContext.User;
        UserAD = UserService.GetUserDataAsync(user);
        SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
        ViewBag.User = UserAD;
        ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

        List<SystemTrazaProductoDto> SystemTrazaProductoList = new();
        SystemTrazaProductoList = _repositorio.SystemTrazaAocsProductoList();
        ViewBag.SystemTrazaProductoList = SystemTrazaProductoList;
        return View();
    }

    [Authorize(Policy = "Policy_SystemTraza")]
    [HttpPost("a605d8b8-4a4b-4fd3-ac7e-f6b09683302b")]
    public IActionResult SystemTrazaAocsProductoInsert(int CodProd, string Especie, string ProductoNombre, string EspecieCientifico, string LineaElaboracion, string ProductoTipo, string Presentacion, string TipoPresentacion, string ProductoDescripcion)
    {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            SystemTrazaAocsProductoInsertDto SystemTrazaAocsProductoNew = new();
            SystemTrazaAocsProductoNew.CodProd = CodProd;
            SystemTrazaAocsProductoNew.Especie = Especie;
            SystemTrazaAocsProductoNew.ProductoNombre = ProductoNombre;
            SystemTrazaAocsProductoNew.EspecieCientifico = EspecieCientifico;
            SystemTrazaAocsProductoNew.LineaElaboracion = LineaElaboracion;
            SystemTrazaAocsProductoNew.ProductoTipo = ProductoTipo;
            SystemTrazaAocsProductoNew.Presentacion = Presentacion;
            SystemTrazaAocsProductoNew.TipoPresentacion = TipoPresentacion;
            SystemTrazaAocsProductoNew.ProductoDescripcion = ProductoDescripcion;

            _repositorio.SystemTrazaAocsProductoInsert(SystemTrazaAocsProductoNew);

            respuesta.estado = "ok";
            respuesta.msg = "Datos guardados correctamente";    

            return Ok(respuesta);   
    }
    
    }
}