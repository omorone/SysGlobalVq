using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text.Json;
using WebApplicationPlanta.Models;
using static WebApplicationPlanta.Models.SystemSubasTicModel;


namespace WebApplicationPlanta.Controllers
{

	public class SystemSubasTicController : Controller
	{

		static readonly DateTime DateNow = DateTime.Now;
		protected static SystemAdminUserADModel UserAD = new();
		protected static List<SystemForUsers> SistemasDelUsuario = new();

		// <summary>
		// Página Principal del módulo
		// Visualizar productos que serán subastados
		// </summary>
		[Authorize(Policy = "Policy_SystemSubastTic")]
		[HttpGet("26e6a29d-01bb-40c6-933b-fa16cdd9690e")]
		public IActionResult Index()
		{

			var user = HttpContext.User;

			UserAD = UserService.GetUserDataAsync(user);

			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;


			// carga productos subastables...
			// Get all products
			
			var objP = new SystemSubasTicModel();
			var products = objP.VQspSystemSubasTicProducList();
			
			//Console.WriteLine(products.Count);
			
			
			ViewBag.Products = products;


			return View();

		}

		// <summary>
		// Página Términos y Condiciones
		// Visualizar términos y condiciones del sitio de subastas
		// </summary>
		[Authorize(Policy = "Policy_SystemSubastTic")]
		[HttpGet("3a2f6e04-697b-49b5-b990-89af41ccf655")]
		public IActionResult SystemSubasTicTermsAndConditions()
		{

			var user = HttpContext.User;

			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			return View();

		}

	
		// <summary>
		// Detalle del Producto Seleccionado
		// Visualizar detalle de producto utilizando como parámetro de entrada 'ProductUuid'
		// </summary>
		[Authorize(Policy = "Policy_SystemSubastTic")]
        [HttpGet("e0e05409-f53f-4301-899d-9277aa09349c/{ProductUuid?}")]
        public IActionResult SystemSubasTicProductDetail(string ProductUuid = null)
        {

            if (string.IsNullOrEmpty(ProductUuid))
            {
                return RedirectToAction("SystemSubasTic", "Index");
            }

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            
			ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            ViewBag.User = UserAD;
            
			//Console.WriteLine($"ProductUuid: {ProductUuid}");

			var objP = new SystemSubasTicModel();
			
			var products = objP.VQspSystemSubasTicProductDetail(ProductUuid);

			ViewBag.ProductDetail = products;

            return View();
        }

		[Authorize(Policy = "Policy_SystemSubastTic")]
        [HttpPost("5653ed7d-d3d7-4f65-8c4d-210674d400f3")]
        public IActionResult SystemSubasTicProductOfertar(int Monto, string ProductUuid)
        {
            
			if(Monto == 0 || string.IsNullOrEmpty(ProductUuid))
			{
				return RedirectToAction("Index", "SystemSubasTic");
			}
			
			
			
			dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";


            
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            ViewBag.User = UserAD;

			//Console.WriteLine($"ProductUuid: {ProductUuid}");
			//Console.WriteLine($"Monto: {Monto}");

			SystemSubasTicModel objP = new SystemSubasTicModel();
			VQtbSystemSubasTicProductAuction objPA = new VQtbSystemSubasTicProductAuction();
			objPA.ProductUuid = ProductUuid;
			objPA.UserName = UserAD.UserName;
			objPA.Amount = Monto;
			objP.VQspSystemSubasTicProductAuctionInsert(objPA);
			respuesta.estado = "ok";
			respuesta.msg = "Datos Almacenados";

			return Json(respuesta);
			
        }

		[Authorize(Policy = "Policy_SystemSubastTic")]
		[HttpGet("f0ad7cdf-5c16-4f48-a4ed-a89d83ea495d")]
		public IActionResult SystemSubasTicProductOfertados()
		{

			var user = HttpContext.User;

			UserAD = UserService.GetUserDataAsync(user);

			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;


			// carga productos subastables...
			// Get all products
			
			var objP = new SystemSubasTicModel();
			var products = objP.VQspSystemSubasTicProducListByUserName(UserAD.UserName);
			
			//Console.WriteLine(products.Count);
			
			
			ViewBag.Products = products;


			return View();

		}


		[Authorize(Policy = "Policy_SystemSubastTic")]
        [HttpPost("c99c8c02-a6ac-4ac0-8136-43463f349eb0")]
        public IActionResult SystemSubasTicProductFav(string ProductUuid)
        {
            
			if(string.IsNullOrEmpty(ProductUuid))
			{
				return RedirectToAction("Index", "SystemSubasTic");
			}
			

			dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";


            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            ViewBag.User = UserAD;

			//Console.WriteLine($"ProductUuid: {ProductUuid}");
		

			SystemSubasTicModel objP = new SystemSubasTicModel();
			VQtbSystemSubasTicProductAuction objPA = new VQtbSystemSubasTicProductAuction();
			objPA.ProductUuid = ProductUuid;
			objPA.UserName = UserAD.UserName;
		
			objP.VQspSystemSubasTicProductFavInsert(objPA);
			respuesta.estado = "ok";
			respuesta.msg = "Datos Almacenados";

			return Json(respuesta);
			
        }






	}

}
