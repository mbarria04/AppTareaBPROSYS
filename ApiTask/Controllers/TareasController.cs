using api.application.DTOs;
using api.application.DTOs;
using api.application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace api.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly ITareaService _service;

        public TareasController(ITareaService service)
        {
            _service = service;
        }

        // 📋 GET: api/tareas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TareaDto>>> Get()
        {
            var tareas = await _service.ObtenerTareasAsync();
            return Ok(tareas);
        }

        // ➕ POST: api/tareas
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] string nombre)
        {
            await _service.CrearTareaAsync(nombre);
            return Ok("Tarea creada correctamente");
        }

        // 🔄 PUT: api/tareas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] TareaDto tarea)
        {
            await _service.EditarTareaAsync(id, tarea.NombreTareas, tarea.EstatusTarea);
            return Ok("Tarea actualizada correctamente");
        }

        // 🗑️ DELETE: api/tareas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.BorrarTareaAsync(id);
            return Ok("Tarea eliminada correctamente");
        }
    }
}