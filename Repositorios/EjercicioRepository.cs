
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para trabajar con los ejercicios
    public class EjercicioRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public EjercicioRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos todos los ejercicios registrados
        public async Task<List<Ejercicio>> ObtenerTodosAsync()
        {
            return await _context.Ejercicios.ToListAsync();
        }

        // Buscamos un ejercicio por su identificador
        public async Task<Ejercicio?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ejercicios
                .FirstOrDefaultAsync(e => e.EjercicioId == id);
        }


        // Verificamos si ya existe un ejercicio con ese nombre
        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            return await _context.Ejercicios
                .AnyAsync(e => e.Nombre == nombre);
        }

        // Verificamos si otro ejercicio utiliza el mismo nombre
        public async Task<bool> ExisteOtroNombreAsync(string nombre, int id)
        {
            return await _context.Ejercicios
                .AnyAsync(e => e.Nombre == nombre && e.EjercicioId != id);
        }


        // Registramos un nuevo ejercicio
        public async Task AgregarAsync(Ejercicio ejercicio)
        {
            await _context.Ejercicios.AddAsync(ejercicio);
            await _context.SaveChangesAsync();
        }

        // Actualizamos los datos de un ejercicio
        public async Task ActualizarAsync(Ejercicio ejercicio)
        {
            _context.Ejercicios.Update(ejercicio);
            await _context.SaveChangesAsync();
        }
    }
}
