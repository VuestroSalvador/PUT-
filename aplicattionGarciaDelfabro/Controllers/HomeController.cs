

  using Microsoft.AspNetCore.Mvc;

    namespace aplicattionGarciaDelfabro.Controllers
    {
        public class HomeController : Controller
        {
            [HttpPut("Actualizar/{id}/{nombrenuevo}")]
            public string get(string id, string nombrenuevo)
            {
                return id switch
                {
                    "1" => $"Se actualizo el id {id} con el nuevonombre {nombrenuevo}",
                    "2" => $"Se actualizo el id {id} con el nuevonombre {nombrenuevo}",
                    _ => throw new NotSupportedException("El id ingresado no es válido"),
                };
            }
        }
    }