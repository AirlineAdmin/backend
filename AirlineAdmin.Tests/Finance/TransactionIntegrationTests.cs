using Aspire.Hosting;
using Microsoft.Extensions.Logging;

namespace AirlineAdmin.Tests.Finance;

public class TransactionIntegrationTests
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
    private DistributedApplication _app;
    private CancellationToken _cancellationToken;
    
    [OneTimeSetUp]
    public async Task Arrange()
    {
        // Arrange
        using var cts = new CancellationTokenSource(DefaultTimeout);
        _cancellationToken = cts.Token;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.AirlineAdmin_AppHost>(_cancellationToken);
        appHost.Services.AddLogging(logging =>
        {
            logging.SetMinimumLevel(LogLevel.Debug);
            // Override the logging filters from the app's configuration
            logging.AddFilter(appHost.Environment.ApplicationName, LogLevel.Debug);
            logging.AddFilter("Aspire.", LogLevel.Debug);
        });
        appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
        {
            clientBuilder.AddStandardResilienceHandler();
        });
    
        _app = await appHost.BuildAsync(_cancellationToken).WaitAsync(DefaultTimeout, _cancellationToken);
        await _app.StartAsync(_cancellationToken).WaitAsync(DefaultTimeout, _cancellationToken);
        
        
    }
    
    [Test]
    public async Task GetEndpointWithCorrectApiVersionReturnsUnauthorized()
    {
        
        using var httpClient = _app.CreateHttpClient("financeApi");
        
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("financeApi", _cancellationToken).WaitAsync(DefaultTimeout, _cancellationToken);
        
        using var response = await httpClient.GetAsync("/api/v1/transaction/detail", _cancellationToken);
    
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }
    
    [Test]
    public async Task GetEndpointWithWrongApiVersionReturnsNotFound()
    {
        
        using var httpClient = _app.CreateHttpClient("financeApi");
        
        await _app.ResourceNotifications.WaitForResourceHealthyAsync("financeApi", _cancellationToken).WaitAsync(DefaultTimeout, _cancellationToken);
        
        using var response = await httpClient.GetAsync("/api/v5/transaction/detail", _cancellationToken);
    
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
