
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para administrar entrenadores
    public class AdministradorEntrenadorRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public AdministradorEntrenadorRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos todos los entrenadores registrados
        public async Task<List<Entrenadore>> ObtenerTodosAsync()
        {
            return await _context.Entrenadores
                .Include(e => e.User)
                .ToListAsync();
        }

        // Buscamos un entrenador por su identificador
        public async Task<Entrenadore?> ObtenerPorIdAsync(int id)
        {
            return await _context.Entrenadores
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.EntrenadorId == id);
        }

        // Registramos un nuevo entrenador
        public async Task AgregarAsync(Entrenadore entrenador)
        {
            await _context.Entrenadores.AddAsync(entrenador);
            await _context.SaveChangesAsync();
        }

        // Actualizamos los datos de un entrenador
        public async Task ActualizarAsync(Entrenadore entrenador)
        {
            _context.Entrenadores.Update(entrenador);
            await _context.SaveChangesAsync();
        }
    }
}
