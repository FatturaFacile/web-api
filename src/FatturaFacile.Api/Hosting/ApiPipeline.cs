// <copyright file="ApiPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Health;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Observability;
using FatturaFacile.Api.Realtime;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Siem;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.Extensions.Options;
using Serilog;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// HTTP pipeline and endpoint mapping of the API host.
/// </summary>
public static class ApiPipeline
{
    /// <summary>
    /// The route prefix of the authentication endpoints.
    /// </summary>
    public const string AuthPrefix = "/api/v1/auth";

    /// <summary>
    /// Configures the middleware pipeline and maps the endpoints.
    /// </summary>
    /// <param name="app">The application.</param>
    /// <returns>The same instance, for chaining.</returns>
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        _ = app.UseForwardedHeaders();
        _ = app.UseMiddleware<CorrelationIdMiddleware>();
        // Outside the exception handler, so the request log records the status the client actually receives.
        _ = app.UseSerilogRequestLogging();
        _ = app.UseMiddleware<RequestMetricsMiddleware>();
        _ = app.UseMiddleware<RequestProfilingMiddleware>();
        _ = app.UseExceptionHandler();
        _ = app.UseStatusCodePages();
        _ = app.UseMiddleware<SecurityHeadersMiddleware>();
        if (!app.Environment.IsDevelopment())
        {
            _ = app.UseHsts();
        }

        _ = app.UseHttpsRedirection();
        _ = app.UseRouting();
        _ = app.UseCors(CorsSettings.PolicyName);
        _ = app.UseMiddleware<RealtimeOriginMiddleware>();
        _ = app.UseAuthentication();
        _ = app.UseMiddleware<SessionValidationMiddleware>();
        _ = app.UseRequestLocalization();
        _ = app.UseRateLimiter();
        _ = app.UseMiddleware<CsrfProtectionMiddleware>();
        _ = app.UseMiddleware<TenantContextMiddleware>();
        _ = app.UseMiddleware<ImpersonationGuardMiddleware>();
        _ = app.UseMiddleware<MobileDeviceMiddleware>();
        _ = app.UseAuthorization();
        _ = app.UseMiddleware<PersonalDataJournalMiddleware>();
        _ = app.UseMiddleware<IdempotencyMiddleware>();

        MapEndpoints(app);
        return app;
    }

    /// <summary>
    /// Determines whether a path is the Identity self-registration endpoint.
    /// </summary>
    /// <param name="path">The request path.</param>
    /// <returns><see langword="true"/> for ".../register".</returns>
    internal static bool IsRegistration(PathString path) =>
        path.Value?.EndsWith("/register", StringComparison.OrdinalIgnoreCase) == true;

    private static void MapEndpoints(WebApplication app)
    {
        var allowRegistration = app.Services.GetRequiredService<IOptions<AuthSettings>>().Value.AllowRegistration;
        _ = app.MapGroup(AuthPrefix)
            .WithTags("Auth")
            .RequireRateLimiting(RateLimitingSettings.AuthPolicy)
            .AddEndpointFilter<AuthenticationAuditFilter>()
            .AddEndpointFilter<LoginChallengeEndpointFilter>()
            .AddEndpointFilter(async (context, next) =>
                !allowRegistration && IsRegistration(context.HttpContext.Request.Path)
                    ? Results.NotFound()
                    : await next(context).ConfigureAwait(false))
            .MapIdentityApi<ApplicationUser>();

        _ = app.MapControllers();

        // Authenticated by the session cookie; the tenant is resolved by TenantContextMiddleware from the query string
        // (tenant_id) because the WebSocket upgrade cannot carry custom headers.
        _ = app.MapHub<RealtimeHub>(RealtimeHubSettings.Path, options =>
                options.Transports = HttpTransportType.WebSockets | HttpTransportType.ServerSentEvents | HttpTransportType.LongPolling)
            .WithMetadata(new RouteNameMetadata(RealtimeHubSettings.EndpointName))
            .WithMetadata(new RequireTenantContextAttribute());

        _ = app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(HealthCheckResponseWriter.LiveTag),
            ResponseWriter = HealthCheckResponseWriter.WriteAsync,
        }).AllowAnonymous().DisableRateLimiting();

        _ = app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(HealthCheckResponseWriter.ReadyTag),
            ResponseWriter = HealthCheckResponseWriter.WriteAsync,
        }).AllowAnonymous().DisableRateLimiting();

        if (app.Environment.IsDevelopment())
        {
            _ = app.MapOpenApi().AllowAnonymous();
        }
    }
}
