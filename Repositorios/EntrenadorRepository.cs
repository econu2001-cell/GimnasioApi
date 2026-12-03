using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para trabajar con los entrenadores
    public class EntrenadorRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public EntrenadorRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Buscamos un entrenador por el identificador de su usuario
        public async Task<Entrenadore?> ObtenerPorUsuarioIdAsync(int userId)
        {
            return await _context.Entrenadores
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId && e.IsActive);
        }

        
// Consultamos los socios asignados a un entrenador
public async Task<List<Socio>> ObtenerSociosAsignadosAsync(int entrenadorId)
{
    return await _context.SocioEntrenadors
        .Where(se => se.EntrenadorId == entrenadorId && se.Activo)
        .Include(se => se.Socio)
            .ThenInclude(s => s.User)
        .Select(se => se.Socio)
        .Where(s => s.IsActive)
        .ToListAsync();
}


        // Verificamos si un socio está asignado a un entrenador
        public async Task<bool> SocioEstaAsignadoAsync(int socioId, int entrenadorId)
        {
            return await _context.SocioEntrenadors
                .AnyAsync(se =>
                    se.SocioId == socioId &&
                    se.EntrenadorId == entrenadorId &&
                    se.Activo);
        }

        // Registramos una nueva asistencia
        public async Task RegistrarAsistenciaAsync(Asistencia asistencia)
        {
            await _context.Asistencias.AddAsync(asistencia);
            await _context.SaveChangesAsync();
        }


    }

}