
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para asignar socios a entrenadores
    public class SocioEntrenadorRepository
    {
        private readonly GimnasioContext _context;

        public SocioEntrenadorRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos las asignaciones registradas
        public async Task<List<SocioEntrenador>> ObtenerTodasAsync()
        {
            return await _context.SocioEntrenadors
                .Include(se => se.Socio)
                    .ThenInclude(s => s.User)
                .Include(se => se.Entrenador)
                    .ThenInclude(e => e.User)
                .ToListAsync();
        }

        // Registramos la asignación de un socio a un entrenador
        public async Task AgregarAsync(SocioEntrenador asignacion)
        {
            await _context.SocioEntrenadors.AddAsync(asignacion);
            await _context.SaveChangesAsync();
        }
    }
}
