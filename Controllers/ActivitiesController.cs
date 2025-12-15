using Microsoft.AspNetCore.Mvc;
using GestorActDiariasAPI.Models;
using GestorActDiariasAPI.Services;

namespace GestorActDiariasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivitiesController : ControllerBase
    {
        private readonly IActivityService _activityService;
        private readonly ILogger<ActivitiesController> _logger;

        public ActivitiesController(IActivityService activityService, ILogger<ActivitiesController> logger)
        {
            _activityService = activityService;
            _logger = logger;
        }

        /// <summary>
        /// Health check endpoint para Docker
        /// </summary>
        [HttpGet("/health")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult HealthCheck()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Obtiene todas las actividades
        /// </summary>
        /// <returns>Lista de todas las actividades ordenadas por fecha descendente</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<Activity>>> GetAllActivities()
        {
            try
            {
                var activities = await _activityService.GetAllActivitiesAsync();
                 return Ok(activities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las actividades");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error al obtener las actividades" });
            }
        }

        /// <summary>
        /// Obtiene actividades de una fecha específica
        /// </summary>
        /// <param name="date">Fecha en formato yyyy-MM-dd</param>
        /// <returns>Lista de actividades para esa fecha</returns>
        [HttpGet("by-date")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<Activity>>> GetActivitiesByDate([FromQuery] string date)
        {
            try
            {
                if (!DateTime.TryParse(date, out var parsedDate))
                {
                    return BadRequest(new { message = "Formato de fecha inválido. Use yyyy-MM-dd" });
                }

                var activities = await _activityService.GetActivitiesByDateAsync(parsedDate);
                return Ok(activities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener actividades por fecha");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error al obtener las actividades" });
            }
        }

        /// <summary>
        /// Obtiene una actividad por su ID
        /// </summary>
        /// <param name="id">ID de la actividad</param>
        /// <returns>La actividad solicitada</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Activity>> GetActivityById(int id)
        {
            try
            {
                var activity = await _activityService.GetActivityByIdAsync(id);

                if (activity == null)
                {
                    return NotFound(new { message = $"Actividad con ID {id} no encontrada" });
                }

                return Ok(activity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener actividad por ID");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error al obtener la actividad" });
            }
        }

        /// <summary>
        /// Crea una nueva actividad
        /// </summary>
        /// <param name="activity">Datos de la actividad a crear</param>
        /// <returns>La actividad creada</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Activity>> CreateActivity([FromBody] Activity activity)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(activity.Description))
                {
                    return BadRequest(new { message = "La descripción es requerida" });
                }

                var createdActivity = await _activityService.CreateActivityAsync(activity);
                return CreatedAtAction(nameof(GetActivityById), new { id = createdActivity.Id }, createdActivity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear actividad");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error al crear la actividad" });
            }
        }

        /// <summary>
        /// Actualiza una actividad existente
        /// </summary>
        /// <param name="id">ID de la actividad a actualizar</param>
        /// <param name="activity">Datos actualizados de la actividad</param>
        /// <returns>La actividad actualizada</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Activity>> UpdateActivity(int id, [FromBody] Activity activity)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(activity.Description))
                {
                    return BadRequest(new { message = "La descripción es requerida" });
                }

                var updatedActivity = await _activityService.UpdateActivityAsync(id, activity);

                if (updatedActivity == null)
                {
                    return NotFound(new { message = $"Actividad con ID {id} no encontrada" });
                }

                return Ok(updatedActivity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar actividad");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error al actualizar la actividad" });
            }
        }

        /// <summary>
        /// Elimina una actividad
        /// </summary>
        /// <param name="id">ID de la actividad a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            try
            {
                var success = await _activityService.DeleteActivityAsync(id);

                if (!success)
                {
                    return NotFound(new { message = $"Actividad con ID {id} no encontrada" });
                }

                return Ok(new { message = "Actividad eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar actividad");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error al eliminar la actividad" });
            }
        }
    }
}
