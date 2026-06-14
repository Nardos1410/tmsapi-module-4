namespace TmsApi;

public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EnrollmentWorker> _logger;

    public EnrollmentWorker(IServiceScopeFactory scopeFactory, ILogger<EnrollmentWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task ProcessBatchAsync()
    {
        _logger.LogInformation("Processing scholarship batch...");
        
        using var scope = _scopeFactory.CreateScope();
        var enrollmentService = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();
        
        var allEnrollments = await enrollmentService.GetAllAsync();
        _logger.LogInformation("Processed {Count} enrollments for scholarship calculation", allEnrollments.Count);
    }
}