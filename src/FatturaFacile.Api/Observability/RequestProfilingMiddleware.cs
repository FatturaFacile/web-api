// <copyright file="RequestProfilingMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Observability;
using FatturaFacile.Application.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Observability;

/// <summary>
/// Profiles the database activity of API requests and stores samples after the response. A failure of the diagnostics
/// never changes the response.
/// </summary>
/// <param name="next">The next middleware.</param>
/// <param name="scopes">The scope factory.</param>
/// <param name="options">The settings.</param>
/// <param name="counters">The traffic counters of the metric snapshots.</param>
/// <param name="metrics">The counters of the scrape.</param>
/// <param name="logger">The logger.</param>
public sealed partial class RequestProfilingMiddleware(
    RequestDelegate next,
    IServiceScopeFactory scopes,
    IOptions<ObservabilityOptions> options,
    TrafficCounters counters,
    MetricsRegistry metrics,
    ILogger<RequestProfilingMiddleware> logger)
{
    /// <summary>Runs the request, then records it.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return options.Value.CaptureEnabled && context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase)
            ? InvokeCoreAsync(context)
            : next(context);
    }

    [LoggerMessage(EventId = 3201, Level = LogLevel.Warning, Message = "The request could not be profiled")]
    private static partial void NotProfiled(ILogger logger, Exception exception);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Diagnostics must not break requests.")]
    private async Task<ProfilerSettings?> ThresholdsAsync(CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                return await scope.ServiceProvider.GetRequiredService<ProfilerSettingsStore>().GetAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            NotProfiled(logger, exception);
            return null;
        }
    }

    private async Task InvokeCoreAsync(HttpContext context)
    {
        if (await ThresholdsAsync(context.RequestAborted).ConfigureAwait(false) is not { } thresholds)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        var profile = new QueryProfile(thresholds.SlowQueryThresholdMs, options.Value.MaxCapturesPerRequest);
        var watch = Stopwatch.StartNew();
        QueryProfile.Current = profile;
        try
        {
            await next(context).ConfigureAwait(false);
        }
        finally
        {
            QueryProfile.Current = null;
            await RecordAsync(context, profile, watch.Elapsed.TotalMilliseconds).ConfigureAwait(false);
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Diagnostics must not break requests.")]
    private async Task RecordAsync(HttpContext context, QueryProfile profile, double durationMs)
    {
        try
        {
            var template = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText;
            var sample = new RequestSample(
                context.RequestServices.GetRequiredService<ITenantProvider>().TenantId,
                context.Request.Method,
                template is null ? "unmatched" : "/" + template.TrimStart('/'),
                context.Response.StatusCode,
                durationMs,
                context.RequestServices.GetRequiredService<ISiemClientContext>().TraceId,
                context.TraceIdentifier);
            counters.Record(sample.Route, sample.StatusCode, sample.DurationMs, profile.Slow.Count);
            metrics.RecordSlowQueries(profile.Slow.Count);
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
                await scope.ServiceProvider.GetRequiredService<CaptureRecorder>().RecordAsync(sample, profile, CancellationToken.None).ConfigureAwait(false);
            }
        }
        catch (Exception exception)
        {
            NotProfiled(logger, exception);
        }
    }
}
