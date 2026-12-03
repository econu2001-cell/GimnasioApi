
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para asignar membresías a los socios
    public class SocioMembresiaRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public SocioMembresiaRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos las membresías asignadas a los socios
        public async Task<List<SocioMembresium>> ObtenerTodasAsync()
        {
            return await _context.SocioMembresia
                .Include(sm => sm.Socio)
                    .ThenInclude(s => s.User)
                .Include(sm => sm.Membresia)
                .ToListAsync();
        }

        // Buscamos una asignación por su identificador
        public async Task<SocioMembresium?> ObtenerPorIdAsync(int id)
        {
            return await _context.SocioMembresia
                .Include(sm => sm.Socio)
                    .ThenInclude(s => s.User)
                .Include(sm => sm.Membresia)
                .FirstOrDefaultAsync(sm => sm.SocioMembresiaId == id);
        }

        // Registramos una nueva asignación de membresía
        public async Task AgregarAsync(SocioMembresium socioMembresia)
        {
            await _context.SocioMembresia.AddAsync(socioMembresia);
            await _context.SaveChangesAsync();
        }


        // Consultamos la última membresía de un socio utilizando la vista SQL
        public async Task<VSocioUltimaMembresium?> ObtenerUltimaPorSocioAsync(int socioId)
        {
            return await _context.VSocioUltimaMembresia
                .FirstOrDefaultAsync(m => m.SocioId == socioId);
        }

    }
}
