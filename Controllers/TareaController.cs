using Microsoft.AspNetCore.Mvc;
namespace repaso1er_parcia.Controllers
{
    [ApiController]
    [Route("api/{controller}")]
    public class TareaController : ControllerBase
    {
        private GestorTareas gestorTareas;
        private AccesoADatos ADatos;

        public TareaController()
        {
            ADatos = new AccesoADatos();
            gestorTareas = new GestorTareas(ADatos.Obtener("nombreArchivo.json"));
        }

        //endpoints

        [HttpGet("listarTareas")]

        public IActionResult listarTareas()
        {
            return Ok(gestorTareas.listarTodasLasTareas());
        }

        [HttpGet("listarTareasCompletadas")]
        public IActionResult listarTareasCompletadas()
        {
            return Ok(gestorTareas.listarTareasCompletadas());
        }


        [HttpGet("obtenerTareasCompletas")]

        public IActionResult obtenerTareasCompletas()
        {
            return Ok(gestorTareas.listarTareasCompletadas());
        }


        [HttpGet("obtenerTareaId/{id}")] 

        public IActionResult obtenerTareaId(int id)
        {
            var tarea = gestorTareas.obtenerTarea(id);
            if (tarea != null)
            {
                return Ok(tarea);
            }

            return NotFound("No se encontro la tarea");
        }


        [HttpPost("agregarTarea")] //en los POST, los datos viajan por el body, no por la url, por lo que no es necesario marcar el objeto en la url, es un método estandar

        public IActionResult agregarTarea([FromBody] Tarea tarea) //[FromBody] le dice al framework que espere los datos en el body de la petición, generalmente en formato JSON. Es común en métodos POST y PUT para recibir objetos completos desde el cliente.
        {
            if (gestorTareas.crearTarea(tarea))
            {
                return Ok("Tareada creada correctamente");
            }

            return BadRequest("No se agrego titulo y descripcion, o la tarea ya existe");
        }


        [HttpDelete("eliminarTarea/{id}")]
        public IActionResult eliminarTarea(int id)
        {
            if (gestorTareas.eliminarTarea(id))
            {
                return Ok("Tarea eliminada exitosamente");
            }

            return BadRequest("No se pudo eliminar la tarea");
        }


        [HttpPut("actualizarTarea/{id}")]
        public IActionResult actualizarTarea(int id)
        {
            if (gestorTareas.actualizarTarea(id))
            {
                return Ok("Tarea actualizada");
            }

            return BadRequest("No se pudo realizar la tarea");
        }


    }


}