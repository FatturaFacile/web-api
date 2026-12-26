// <copyright file="KpiSegment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The part of a figure that was clicked.</summary>
/// <param name="Period">The month as yyyy-MM.</param>
/// <param name="Bucket">The aging bucket.</param>
/// <param name="Side">"receivable" or "payable".</param>
/// <param name="StageId">The pipeline stage.</param>
/// <param name="Outcome">"won" or "lost".</param>
/// <param name="ContactId">The customer.</param>
/// <param name="ProductId">The product.</param>
/// <param name="TeamId">The team.</param>
public sealed record KpiSegment(string? Period, string? Bucket, string? Side, string? StageId, string? Outcome, string? ContactId, string? ProductId, string? TeamId)
{
    /// <summary>Lists the values that were given, by query name.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<KeyValuePair<string, string>> Values() =>
    [
        .. new[]
        {
            KeyValuePair.Create("period", Period),
            KeyValuePair.Create("bucket", Bucket),
            KeyValuePair.Create("side", Side),
            KeyValuePair.Create("stage_id", StageId),
            KeyValuePair.Create("outcome", Outcome),
            KeyValuePair.Create("contact_id", ContactId),
            KeyValuePair.Create("product_id", ProductId),
            KeyValuePair.Create("team_id", TeamId),
        }.Where(p => !string.IsNullOrEmpty(p.Value)).Select(p => KeyValuePair.Create(p.Key, p.Value!)),
    ];
}
