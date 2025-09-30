
using System;
using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using WebApplicationPlanta.Controllers;
using WebApplicationPlanta.Models;

//<sumary>
// Middleware para manejo de excepciones
//</sumary>
namespace WebApplicationPlanta
{
    public class ExceptionHandlingMiddleware
    {

        private readonly RequestDelegate _next;
        private static SystemAdminUserADModel UserAD = new();

        //<sumary>
        // Constructor
        //</sumary>
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        //<sumary>
        // Invocación del middleware
        //</sumary>
        public async Task InvokeAsync(HttpContext httpContext)
        {

            Guid uuid = Guid.NewGuid();

            try
            {
                await _next(httpContext);

            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex, uuid.ToString());
            }
        }

        //<sumary>
        // Manejo de excepciones
        //</sumary>
        private Task HandleExceptionAsync(HttpContext context, Exception exception, string errorCode)
        {

            try
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var user = context.User;
                UserAD = UserService.GetUserDataAsync(user);

                var options = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

                string json = JsonSerializer.Serialize(new
                {
                    error = exception.Message,
                    user = UserAD,
                    errorCode = errorCode,
                    stackTracer = exception.StackTrace,
                    timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                }, options);


                SystemAdminExceptionHandlingModel obM = new SystemAdminExceptionHandlingModel();

                obM.VQspSystemAdminExceptionHandlingAdd(json);

                //context.SignOutAsync();

                UtilController.AddUserLog(UserAD, "excepción controlada");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ExceptionHandlingMiddleware: {ex.Message} ");

            }

            Console.WriteLine($"--Error en ExceptionHandlingMiddleware: {exception.Message} {exception.StackTrace} ");
            return context.Response.WriteAsync($"¡Oops! Algo salió mal. Por favor, toma nota del código de seguimiento: {errorCode} y contáctanos para recibir apoyo. ¡Gracias por tu paciencia!");

        }

    }
}