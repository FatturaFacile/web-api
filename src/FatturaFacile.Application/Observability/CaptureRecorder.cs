// <copyright file="CaptureRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Observability;

/// <summary>Stores the sample and the statement captures of a finished request.</summary>
/// <param name="samples">The request samples.</param>
/// <param name="captures">The statement captures.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="settings">The thresholds.</param>
/// <param name="planner">The plan source.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
public sealed class CaptureRecorder(
    IRepository<EndpointSample> samples,
    IRepository<SlowQueryCapture> captures,
    IUnitOfWork unitOfWork,
    ProfilerSettingsStore settings,
    IQueryPlanner planner,
    IDateTimeProvider clock,
    IOptions<ObservabilityOptions> options)
{
    private const int MaxSqlLength = 4000;

    /// <summary>Records a request: every slow one and a share of the others, plus slow and repeated statements.</summary>
    /// <param name="sample">The request.</param>
    /// <param name="profile">Its database activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(RequestSample sample, QueryProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sample);
        ArgumentNullException.ThrowIfNull(profile);
        return RecordCoreAsync(sample, profile, cancellationToken);
    }

    private static bool Picked(double ratio) => ratio >= 1 || (ratio > 0 && RandomNumberGenerator.GetInt32(1_000_000) < ratio * 1_000_000);

    private async Task RecordCoreAsync(RequestSample sample, QueryProfile profile, CancellationToken cancellationToken)
    {
        var thresholds = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var sampled = sample.DurationMs >= thresholds.SlowQueryThresholdMs || Picked(options.Value.EndpointSampleRatio);
        if (sampled)
        {
            await samples.AddAsync(
                new EndpointSample
                {
                    TenantId = sample.TenantId,
                    Method = sample.Method,
                    Route = SiemClient.Truncate(sample.Route, 190) ?? string.Empty,
                    StatusCode = sample.StatusCode,
                    DurationMs = Math.Round(sample.DurationMs, 3, MidpointRounding.ToEven),
                    DbQueryCount = profile.QueryCount,
                    DbTimeMs = Math.Round(profile.DbMs, 3, MidpointRounding.ToEven),
                    TraceId = sample.TraceId,
                    CorrelationId = SiemClient.Truncate(sample.CorrelationId, 64),
                    CapturedAt = clock.UtcNow,
                },
                cancellationToken).ConfigureAwait(false);
        }

        var explained = 0;
        foreach (var statement in profile.Slow)
        {
            var capture = Capture(sample, SlowQueryKinds.Slow, statement.Fingerprint, statement.Sql, statement.DurationMs, 1);
            capture.ConnectionName = statement.Provider;
            if (thresholds.ExplainEnabled && explained < options.Value.MaxExplainsPerRequest)
            {
                explained++;
                var plan = await planner.ExplainAsync(statement, options.Value.ExplainTimeoutMs, cancellationToken).ConfigureAwait(false);
                capture.PlanStatus = plan.Status;
                capture.PlanJson = plan.Json;
                var indexes = plan.Json is null ? [] : IndexAdvisor.Advise(plan.Json, options.Value.AdvisorMinTotalCost);
                capture.SuggestedIndexesJson = indexes.Count == 0 ? null : JsonSerializer.Serialize(indexes);
            }

            await captures.AddAsync(capture, cancellationToken).ConfigureAwait(false);
        }

        var repeated = profile.Repeated(thresholds.NPlusOneThreshold);
        foreach (var read in repeated)
        {
            await captures.AddAsync(Capture(sample, SlowQueryKinds.NPlusOne, read.Fingerprint, read.Sql, read.TotalMs, read.Count), cancellationToken).ConfigureAwait(false);
        }

        if (sampled || profile.Slow.Count > 0 || repeated.Count > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private SlowQueryCapture Capture(RequestSample sample, string kind, string fingerprint, string sql, double durationMs, int count) => new()
    {
        TenantId = sample.TenantId,
        Kind = kind,
        Fingerprint = fingerprint,
        SqlText = SiemClient.Truncate(TelemetryRedactor.Redact(sql), MaxSqlLength) ?? string.Empty,
        DurationMs = Math.Round(durationMs, 3, MidpointRounding.ToEven),
        ExecutionCount = count,
        TraceId = sample.TraceId,
        OriginType = "request",
        Origin = SiemClient.Truncate(sample.Method + " " + sample.Route, 190),
        CapturedAt = clock.UtcNow,
    };
}
