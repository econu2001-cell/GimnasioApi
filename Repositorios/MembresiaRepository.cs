
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para trabajar con las membresías
    public class MembresiaRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public MembresiaRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos todas las membresías registradas
        public async Task<List<Membresia>> ObtenerTodasAsync()
        {
            return await _context.Membresias
                .ToListAsync();
        }

        // Buscamos una membresía por su identificador
        public async Task<Membresia?> ObtenerPorIdAsync(int id)
        {
            return await _context.Membresias
                .FirstOrDefaultAsync(m => m.MembresiaId == id);
        }

        // Registramos una nueva membresía
        public async Task AgregarAsync(Membresia membresia)
        {
            await _context.Membresias.AddAsync(membresia);
            await _context.SaveChangesAsync();
        }

        // Actualizamos los datos de una membresía
        public async Task ActualizarAsync(Membresia membresia)
        {
            _context.Membresias.Update(membresia);
            await _context.SaveChangesAsync();
        }
    }
}
