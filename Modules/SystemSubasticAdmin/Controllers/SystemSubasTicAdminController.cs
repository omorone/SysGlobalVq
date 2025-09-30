using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WebApplicationPlanta.Models;
using static WebApplicationPlanta.Models.SystemSubasTicModel;


namespace WebApplicationPlanta.Controllers
{

	public class SystemSubasTicAdminController : Controller
	{

		protected static SystemAdminUserADModel UserAD = new();
		protected static List<SystemForUsers> SistemasDelUsuario = new();

		// <summary>
		// Página Principal del módulo
		// Visualizar productos que serán subastados
		// </summary>
		[Authorize(Policy = "Policy_SystemSubasTicAdmin")]
		[HttpGet("72ac8faf-7817-41db-a2cd-a977982fae3a")]
		public IActionResult Index()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			// Get all products
			var objP = new SystemSubasTicModel();
			var products = objP.VQspSystemSubasTicProducList();
			//Console.WriteLine(products.Count);
			ViewBag.Products = products;



			return View();
		}


		[Authorize(Policy = "Policy_SystemSubasTicAdmin")]
		[HttpPost("d85f724c-dd94-47b3-9117-df4eed57b273")]
		public IActionResult SubmitProduct(
			IFormFileCollection images,
			[FromForm] string name,
			[FromForm] string description,
			[FromForm] decimal price,
			[FromForm] string category,
			[FromForm] string inventoryplate)
		{

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);

			if (ModelState.IsValid)
			{
				// Process the form data here
				// For example, save the product information to the database

				var productId = Guid.NewGuid();
				int imageCounter = 1;

				// Save images to a specific path and convert to PNG
				foreach (var image in images)
				{
					var newFileName = $"{productId}_{imageCounter}.png";
					var filePath = Path.Combine("wwwroot/img/subastic", newFileName);
					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						using (var imageStream = image.OpenReadStream())
						{
							using (var bitmap = new System.Drawing.Bitmap(imageStream))
							{
								bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
							}
						}
					}
					imageCounter++;
				}

				//Console.WriteLine($"name: {name}");
				//Console.WriteLine($"description: {description}");
				//Console.WriteLine($"price: {price}");
				//Console.WriteLine($"category: {category}");
				//Console.WriteLine($"inventoryplate: {inventoryplate}");

				var objP = new VQtbSystemSubasTicProduct();
				objP.ProductName = name;
				objP.ProductPrice = Convert.ToInt32(price);
				objP.ProductDescription = description;
				objP.ProductCategory = category;
				objP.ProductUuid = productId.ToString();
				objP.ProductInventoryPlate = inventoryplate;
				var objPM = new SystemSubasTicModel();
				objPM.VQspSystemSubasTicProductInsert(objP);

				imageCounter = 1;
				foreach (var image in images)
				{
					var newFileName = $"{productId}_{imageCounter}.png";
					//Console.WriteLine($"image: {newFileName}");
					var objPI = new VQtbSystemSubasTicProductImage();
					objPI.ProductImageName = newFileName;
					objPI.ProductUuid = productId.ToString();
					var objPIM = new SystemSubasTicModel();
					objPIM.VQspSystemSubasTicProductImageInsert(objPI);
					imageCounter++;
				}

				// Create a response object
				var response = new
				{
					status = "success",
					message = "Product submitted successfully"
				};

				// Return the response as JSON
				return Json(response);
			}

			// If we got this far, something failed; redisplay form
			return View("Index");
		}


		[Authorize(Policy = "Policy_SystemSubasTicAdmin")]
		[HttpGet("aae2432e-0f14-4a1e-bdac-2506d0c2496a")]
		public IActionResult SystemSubasTicAdminProductListLastOferta()
		{
			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			// Get all products
			var objP = new SystemSubasTicModel();
			var products = objP.VQspSystemSubasTicProducListLastOferta();
			//Console.WriteLine(products.Count);
			ViewBag.Products = products;

			return View();
		}


		[Authorize(Policy = "Policy_SystemSubasTicAdmin")]
		[HttpGet("f133fd73-c716-4a8f-bc71-594eadc4805c/{ProductUuid?}")]
		public IActionResult SystemSubasTicAdminProductEdit(string ProductUuid = null)
		{
			if (string.IsNullOrEmpty(ProductUuid))
			{
				return RedirectToAction("SystemSubasTicAdmin", "Index");
			}

			var user = HttpContext.User;
			UserAD = UserService.GetUserDataAsync(user);
			SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
			ViewBag.User = UserAD;
			ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

			//Console.WriteLine($"ProductUuid: {ProductUuid}");
			TempData["ProductUuid"] = ProductUuid;

			var objP = new SystemSubasTicModel();

			var products = objP.VQspSystemSubasTicProductDetail(ProductUuid);

			ViewBag.ProductDetail = products;
			TempData["ProductImagesCount"] = products.Images.Count();

			// Categorías de Producto

			var categories = objP.GetProductCategories();
			ViewBag.Categories = categories;

			// Estados del Producto

			var estados = objP.GetProductStatus();
			ViewBag.Status = estados;


			return View();
		}

		[Authorize(Policy = "Policy_SystemSubasTicAdmin")]
		[HttpPost("a1327883-9e35-4efc-811d-93e33e3c2edb")]
		public IActionResult UpdateProduct(
			IFormFileCollection images,
			[FromForm] string name,
			[FromForm] string description,
			[FromForm] decimal price,
			[FromForm] string category,
			[FromForm] string inventoryplate,
			[FromForm] int status
			)
		{

			var user = HttpContext.User;
			UserService.GetUserDataAsync(user);
			UserService.GetUserPermissionsAsync(user);

			if (ModelState.IsValid)
			{
				

				var productId = TempData["ProductUuid"];
				//Console.WriteLine($"ProductUuid en actualizar: {productId} {TempData["ProductImagesCount"]}");
				var objP = new VQtbSystemSubasTicProduct();
				objP.ProductName = name;
				objP.ProductPrice = Convert.ToInt32(price);
				objP.ProductDescription = description;
				objP.ProductCategory = category.ToLower();
				objP.ProductUuid = productId.ToString();
				objP.ProductInventoryPlate = inventoryplate;

				objP.ProductStatus = status;
				var objPM = new SystemSubasTicModel();
				objPM.VQspSystemSubasTicProductUpdate(objP);

				int imageCounter = (int)TempData["ProductImagesCount"] + 1;

				// Save images to a specific path and convert to PNG
				foreach (var image in images)
				{
					var newFileName = $"{productId}_{imageCounter}.png";
					var filePath = Path.Combine("wwwroot/img/subastic", newFileName);
					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						using (var imageStream = image.OpenReadStream())
						{
							using (var bitmap = new System.Drawing.Bitmap(imageStream))
							{
								bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
							}
						}
					}
					imageCounter++;
				}

				imageCounter = (int)TempData["ProductImagesCount"] + 1;
				foreach (var image in images)
				{
					var newFileName = $"{productId}_{imageCounter}.png";
					var objPI = new VQtbSystemSubasTicProductImage();
					objPI.ProductImageName = newFileName;
					objPI.ProductUuid = productId.ToString();
					var objPIM = new SystemSubasTicModel();
					objPIM.VQspSystemSubasTicProductImageInsert(objPI);
					imageCounter++;
				}

				// Create a response object
				var response = new
				{
					status = "success",
					message = "Product submitted successfully"
				};

				// Return the response as JSON
				return Json(response);
			}

			// If we got this far, something failed; redisplay form
			return View("Index");
		}


		// eliminar imagen de producto
		[Authorize(Policy = "Policy_SystemSubasTicAdmin")]
		[HttpPost("127e430e-ce09-4903-8b02-8e5ec9b24201")]
		public IActionResult EliminarImagen([FromForm] int id,[FromForm] string ProductImageName)
		{
			var user = HttpContext.User;
			UserService.GetUserDataAsync(user);
			UserService.GetUserPermissionsAsync(user);

			if (ModelState.IsValid)
			{

				// Process the form data here
				// For example, save the product information to the database

				var productId = TempData["ProductUuid"];

				//Console.WriteLine($"ProductUuid en actualizar: {productId} {id} {ProductImageName}");
				
				var objPM = new SystemSubasTicModel();
				objPM.VQspSystemSubasTicProductImageDelete(productId.ToString(),id);
				
				// Create a response object
				var response = new
				{
					status = "success",
					message = "Product submitted successfully"
				};



			// Delete or move the image to a "deleted" directory
			var sourceFilePath = Path.Combine("wwwroot/img/subastic", ProductImageName);
			var deletedDirectory = Path.Combine("wwwroot/img/subastic/deleted");
			if (!Directory.Exists(deletedDirectory))
			{
				Directory.CreateDirectory(deletedDirectory);
			}
			var destinationFilePath = Path.Combine(deletedDirectory, ProductImageName);

			if (System.IO.File.Exists(sourceFilePath))
			{
				System.IO.File.Move(sourceFilePath, destinationFilePath);
			}

				// Return the response as JSON
				return Json(response);

			}

			// If we got this far, something failed; redisplay form
			return View("Index");

		}





	}





}
