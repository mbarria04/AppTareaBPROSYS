using api.application.DTOs;
using api.application.Interfaces;
using api.Data.Modelos;
using api.Data.Repositories;

namespace api.application.Services
{
    public class TareaService : ITareaService
    {
        private readonly TareaRepository _repo;

        public TareaService(TareaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<TareaDto>> ObtenerTareasAsync()
        {
            var tareas = await _repo.ListarTareasAsync();

            // Mapear entidad -> DTO
            return tareas.Select(t => new TareaDto
            {
                Id = t.Id,
                NombreTareas = t.NombreTareas,
                EstatusTarea = t.EstatusTarea,
                FechaCreacion = t.FechaCreacion,
                FechaActualizacion = t.FechaActualizacion
            }).ToList();
        }

        public async Task CrearTareaAsync(string nombre)
        {
            await _repo.AgregarTareaAsync(nombre);
        }

        public async Task EditarTareaAsync(int id, string nombre, bool estatus)
        {
            await _repo.ActualizarTareaAsync(id, nombre, estatus);
        }

        public async Task BorrarTareaAsync(int id)
        {
            await _repo.EliminarTareaAsync(id);
        }
    }
}