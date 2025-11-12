
using api.Data.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace api.Data.Repositories
{
    public class TareaRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TareaRepository> _logger;

        public TareaRepository(AppDbContext context, ILogger<TareaRepository> logger)
        {
            _context = context;
            _logger = logger;

        }


        public async Task<List<Tarea>> ListarTareasAsync()
        {
            try
            {
                return await _context.Tareas
                    .FromSqlRaw("EXEC Sp_ListarTareas")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Aquí puedes loguear el error con tu logger preferido
                Console.WriteLine($"Error al listar tareas: {ex.Message}");
                _logger.LogError(ex, "Error al listar tareas");

                return new List<Tarea>();
            }
        }

        public async Task<int> AgregarTareaAsync(string nombre)
        {
            try
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Sp_AgregarTarea @NombreTarea={0}", nombre);
            }
            catch (Exception ex)
            {
          
                Console.WriteLine($"Error al agregar tarea: {ex.Message}");
                _logger.LogError(ex, "Error al agregar tareas");

                return -1;
            }
        }

        public async Task<int> ActualizarTareaAsync(int id, string nombre, bool estatus)
        {
            try
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Sp_ActualizarTarea @IdTarea={0}, @NombreTarea={1}, @EstatusTarea={2}",
                    id, nombre, estatus);
            }
            catch (Exception ex)
            {
              
                Console.WriteLine($"Error al actualizar tarea {id}: {ex.Message}");
                _logger.LogError(ex, "Error al Actualizar tareas");
                return -1;
            }
        }

        public async Task<int> EliminarTareaAsync(int id)
        {
            try
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Sp_EliminarTarea @IdTarea={0}", id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar tarea {id}: {ex.Message}");
                _logger.LogError(ex, "Error al Eliminar tareas");
                return -1;
            }
        }
    }
}