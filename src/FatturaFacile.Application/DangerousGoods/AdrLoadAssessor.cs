// <copyright file="AdrLoadAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.CrossDocks;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The ADR assessment of warehouse loads, replacing the null assessor of the WMS.</summary>
/// <param name="evaluator">The evaluator.</param>
/// <param name="clock">The clock.</param>
public sealed class AdrLoadAssessor(AdrEvaluator evaluator, IDateTimeProvider clock) : IAdrLoadAssessor
{
    private static readonly string[] TransportWarnings =
    [
        "DRIVER_CERTIFICATE_MISSING", "DRIVER_CFP_EXPIRED", "DRIVER_CFP_CLASS_NOT_COVERED", "VEHICLE_PROFILE_MISSING", "ORANGE_PLATES_MISSING",
        "ADR_KIT_MISSING", "VEHICLE_CERTIFICATE_EXPIRED", "TUNNEL_CATEGORY_FORBIDDEN",
    ];

    /// <inheritdoc/>
    public Task<AdrAssessment> AssessAsync(IReadOnlyList<AdrLoadItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return AssessCoreAsync(items, cancellationToken);
    }

    private async Task<AdrAssessment> AssessCoreAsync(IReadOnlyList<AdrLoadItem> items, CancellationToken cancellationToken)
    {
        var rows = items.Where(i => i.Quantity > 0m).Select(i => new AdrLoadRow(Key: null, i.ProductId, i.Quantity, Unit: null, Description: null)).ToList();
        var result = await evaluator.EvaluateAsync(rows, driver: null, vehicle: null, DateOnly.FromDateTime(clock.UtcNow), requestedLanguage: null, cancellationToken).ConfigureAwait(false);
        if (!result.HasDangerousGoods)
        {
            return AdrAssessment.None;
        }

        var unNumbers = result.Lines.ToDictionary(l => l.Key, l => l.UnNumber, StringComparer.Ordinal);
        return new AdrAssessment(
            HasDangerousGoods: true,
            result.Points.TotalPoints,
            result.Points.Threshold,
            result.Points.RequiresFullAdr,
            result.Blocked,
            [.. result.MixedLoading.Violations.Select(v => new AdrViolation(unNumbers[v.LineA], unNumbers[v.LineB], v.ClassA, v.ClassB, v.Rule, v.ReasonCode, v.Reason))],
            [.. result.Warnings.Where(w => !TransportWarnings.Contains(w.Code, StringComparer.Ordinal)).Select(w => new AdrWarning(w.Code, w.Severity, w.Text))]);
    }
}
