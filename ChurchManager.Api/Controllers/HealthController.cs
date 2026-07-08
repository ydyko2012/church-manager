using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChurchManager.Api.Data;

namespace ChurchManager.Api.Controllers;

/// <summary>
/// Health check endpoint pour Docker/Kubernetes
/// </summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    private readonly ChurchManagerContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(ChurchManagerContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Healthcheck endpoint pour Docker/Kubernetes
    /// </summary>
    /// <returns>200 OK si l'API et la base de données sont saines</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get()
    {
        try
        {
            // Vérifier la connexion à la base de données
            var canConnect = await _context.Database.CanConnectAsync();
            
            if (!canConnect)
            {
                _logger.LogWarning("Health check: Database connection failed");
                return StatusCode(StatusCodes.Status503ServiceUnavailable, 
                    new { status = "unhealthy", message = "Database connection failed" });
            }

            var response = new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                service = "ChurchManager.Api",
                version = "1.0.0",
                database = "connected"
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed with exception");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, 
                new { status = "unhealthy", message = "Service unavailable" });
        }
    }

    /// <summary>
    /// Liveness probe pour Kubernetes (juste vérifier que le service tourne)
    /// </summary>
    /// <returns>200 OK si le service tourne</returns>
    [HttpGet("live")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Live()
    {
        return Ok(new { status = "alive" });
    }

    /// <summary>
    /// Readiness probe pour Kubernetes (vérifie que le service est prêt à recevoir du trafic)
    /// </summary>
    /// <returns>200 OK si le service est prêt</returns>
    [HttpGet("ready")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Ready()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();
            
            if (!canConnect)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, 
                    new { status = "not_ready" });
            }

            return Ok(new { status = "ready" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Readiness check failed with exception");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, 
                new { status = "not_ready" });
        }
    }
}
