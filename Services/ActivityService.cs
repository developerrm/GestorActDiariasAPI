using Microsoft.EntityFrameworkCore;
using GestorActDiariasAPI.Models;
using GestorActDiariasAPI.Data;

namespace GestorActDiariasAPI.Services
{
    public interface IActivityService
    {
        Task<List<Activity>> GetAllActivitiesAsync();
        Task<List<Activity>> GetActivitiesByDateAsync(DateTime date);
        Task<Activity?> GetActivityByIdAsync(int id);
        Task<Activity> CreateActivityAsync(Activity activity);
        Task<Activity?> UpdateActivityAsync(int id, Activity activity);
        Task<bool> DeleteActivityAsync(int id);
    }

    public class ActivityService : IActivityService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ActivityService> _logger;

        public ActivityService(AppDbContext context, ILogger<ActivityService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Activity>> GetAllActivitiesAsync()
        {
            try
            {
                return await _context.Activities
                    .OrderByDescending(a => a.ActivityDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las actividades");
                throw;
            }
        }

        public async Task<List<Activity>> GetActivitiesByDateAsync(DateTime date)
        {
            try
            {
                var startDate = date.Date;
                var endDate = startDate.AddDays(1);

                return await _context.Activities
                    .Where(a => a.ActivityDate >= startDate && a.ActivityDate < endDate)
                    .OrderByDescending(a => a.ActivityDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener actividades por fecha");
                throw;
            }
        }

        public async Task<Activity?> GetActivityByIdAsync(int id)
        {
            try
            {
                return await _context.Activities.FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener actividad por ID");
                throw;
            }
        }

        public async Task<Activity> CreateActivityAsync(Activity activity)
        {
            try
            {
                activity.CreatedAt = DateTime.UtcNow;
                activity.UpdatedAt = DateTime.UtcNow;

                _context.Activities.Add(activity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Actividad creada exitosamente con ID: {ActivityId}", activity.Id);
                return activity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear actividad");
                throw;
            }
        }

        public async Task<Activity?> UpdateActivityAsync(int id, Activity activity)
        {
            try
            {
                var existingActivity = await _context.Activities.FirstOrDefaultAsync(a => a.Id == id);
                
                if (existingActivity == null)
                {
                    _logger.LogWarning("Actividad con ID {ActivityId} no encontrada", id);
                    return null;
                }

                existingActivity.ActivityDate = activity.ActivityDate;
                existingActivity.Description = activity.Description;
                existingActivity.UpdatedAt = DateTime.UtcNow;

                _context.Activities.Update(existingActivity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Actividad con ID {ActivityId} actualizada exitosamente", id);
                return existingActivity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar actividad");
                throw;
            }
        }

        public async Task<bool> DeleteActivityAsync(int id)
        {
            try
            {
                var activity = await _context.Activities.FirstOrDefaultAsync(a => a.Id == id);
                
                if (activity == null)
                {
                    _logger.LogWarning("Actividad con ID {ActivityId} no encontrada para eliminar", id);
                    return false;
                }

                _context.Activities.Remove(activity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Actividad con ID {ActivityId} eliminada exitosamente", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar actividad");
                throw;
            }
        }
    }
}
