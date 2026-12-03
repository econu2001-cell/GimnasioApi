
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para trabajar con las rutinas
    public class RutinaRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public RutinaRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos todas las rutinas registradas
        public async Task<List<Rutina>> ObtenerTodasAsync()
        {
            return await _context.Rutinas
                .Include(r => r.Socio)
                    .ThenInclude(s => s.User)
                .Include(r => r.Entrenador)
                    .ThenInclude(e => e!.User)
                .ToListAsync();
        }

        // Buscamos una rutina por su identificador
        public async Task<Rutina?> ObtenerPorIdAsync(int id)
        {
            return await _context.Rutinas
                .Include(r => r.RutinaEjercicios)
                    .ThenInclude(re => re.Ejercicio)
                .FirstOrDefaultAsync(r => r.RutinaId == id);
        }

        // Registramos una nueva rutina
        public async Task AgregarAsync(Rutina rutina)
        {
            await _context.Rutinas.AddAsync(rutina);
            await _context.SaveChangesAsync();
        }

        // Actualizamos los datos de una rutina
        public async Task ActualizarAsync(Rutina rutina)
        {
            _context.Rutinas.Update(rutina);
            await _context.SaveChangesAsync();
        }
    }
}
