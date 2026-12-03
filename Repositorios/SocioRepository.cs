
using GimnasioApi.Datos;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Repositorios
{
    // Esta clase contiene las operaciones para trabajar con los socios
    public class SocioRepository
    {
        private readonly GimnasioContext _context;

        // Recibimos la conexión a la base de datos mediante el contexto
        public SocioRepository(GimnasioContext context)
        {
            _context = context;
        }

        // Consultamos todos los socios registrados
        public async Task<List<Socio>> ObtenerTodosAsync()
        {
            return await _context.Socios
                .Include(s => s.User)
                .ToListAsync();
        }

        // Buscamos un socio por su identificador
        public async Task<Socio?> ObtenerPorIdAsync(int id)
        {
            return await _context.Socios
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.SocioId == id);
        }


        // Buscamos el perfil de socio mediante el identificador del usuario
        public async Task<Socio?> ObtenerSocioPorUsuarioIdAsync(int userId)
        {
            return await _context.Socios
                .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);
        }


        // Registramos un nuevo socio
        public async Task AgregarAsync(Socio socio)
        {
            await _context.Socios.AddAsync(socio);
            await _context.SaveChangesAsync();
        }

        // Registramos un usuario y su perfil de socio
        public async Task AgregarConUsuarioAsync(User usuario, Socio socio)
        {
            // Relacionamos el socio con su usuario
            socio.User = usuario;

            // Guardamos el usuario y su perfil
            await _context.Socios.AddAsync(socio);

            await _context.SaveChangesAsync();
        }

        // Actualizamos los datos de un socio
        public async Task ActualizarAsync(Socio socio)
        {
            _context.Socios.Update(socio);
            await _context.SaveChangesAsync();
        }


        // Consultamos el historial de asistencias de un socio
        public async Task<List<Asistencia>> ObtenerAsistenciasPorUsuarioAsync(int userId)
        {
            return await _context.Asistencias
                .Where(a => a.Socio.UserId == userId)
                .OrderByDescending(a => a.FechaHoraEntrada)
                .ToListAsync();
        }

        // Consultamos el plan de entrenamiento activo de un socio
        public async Task<List<Rutina>> ObtenerRutinasPorUsuarioAsync(int userId)
        {
            return await _context.Rutinas
                .Where(r => r.Socio.UserId == userId && r.Activa)
                .Include(r => r.RutinaEjercicios)
                    .ThenInclude(re => re.Ejercicio)
                .OrderByDescending(r => r.FechaInicio)
                .ToListAsync();
        }


        // Consultamos las asistencias utilizando un procedimiento almacenado
        public async Task<List<Asistencia>> ObtenerAsistenciasPorProcedimientoAsync(int socioId)
        {
            return await _context.Asistencias
                .FromSqlInterpolated($"EXEC sp_ConsultarAsistenciasSocio @SocioId = {socioId}")
                .ToListAsync();
        }


    }
}
