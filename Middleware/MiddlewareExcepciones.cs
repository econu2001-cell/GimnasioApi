
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GimnasioApi.Middleware
{
    public class MiddlewareExcepciones
    {
        // Permite continuar con el siguiente componente de la aplicación
        private readonly RequestDelegate _siguiente;

        // Constructor que recibe el siguiente componente
        public MiddlewareExcepciones(RequestDelegate siguiente)
        {
            _siguiente = siguiente;
        }

        // Método que procesa cada petición HTTP
        public async Task InvokeAsync(HttpContext contexto)
        {
            try
            {
                // Continuamos con el siguiente componente de la aplicación
                await _siguiente(contexto);
            }
            catch (DbUpdateException ex)
            {
                // Capturamos los errores al guardar datos en SQL Server
                Console.WriteLine(ex.Message);

                // Obtenemos el error generado por SQL Server
                var errorSql = ex.InnerException as SqlException;

                // Definimos el código y mensaje de respuesta
                int codigoEstado = (int)HttpStatusCode.InternalServerError;
                string mensaje = "Ocurrió un error al guardar los datos";

                if (errorSql != null)
                {
                    // Error por registro duplicado
                    if (errorSql.Number == 2601 || errorSql.Number == 2627)
                    {
                        codigoEstado = (int)HttpStatusCode.Conflict;
                        mensaje = "Ya existe un registro con esos datos";
                    }
                    // Error por una relación entre registros
                    else if (errorSql.Number == 547)
                    {
                        codigoEstado = (int)HttpStatusCode.BadRequest;
                        mensaje = "No se puede realizar la operación debido a una relación entre registros";
                    }
                }

                await EnviarRespuesta(contexto, codigoEstado, mensaje);
            }
            catch (Exception ex)
            {
                // Capturamos cualquier otro error no controlado
                Console.WriteLine(ex.Message);

                await EnviarRespuesta(
                    contexto,
                    (int)HttpStatusCode.InternalServerError,
                    "Ocurrió un error interno en el servidor"
                );
            }
        }

        // Método que envía la respuesta de error en formato JSON
        private async Task EnviarRespuesta(
            HttpContext contexto,
            int codigoEstado,
            string mensaje)
        {
            contexto.Response.StatusCode = codigoEstado;
            contexto.Response.ContentType = "application/json";

            // Creamos el objeto con los datos del error
            var respuesta = new RespuestaError
            {
                CodigoEstado = codigoEstado,
                Mensaje = mensaje,
                Ruta = contexto.Request.Path
            };

            // Convertimos la respuesta a formato JSON
            var json = JsonSerializer.Serialize(respuesta);

            // Enviamos la respuesta al cliente
            await contexto.Response.WriteAsync(json);
        }
    }
}
