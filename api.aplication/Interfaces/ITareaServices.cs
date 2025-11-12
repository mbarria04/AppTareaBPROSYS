using api.application.DTOs;
namespace api.application.Interfaces
{
  

    public interface ITareaService
    {
        Task<List<TareaDto>> ObtenerTareasAsync();
        Task CrearTareaAsync(string nombre);
        Task EditarTareaAsync(int id, string nombre, bool estatus);
        Task BorrarTareaAsync(int id);
    }
}