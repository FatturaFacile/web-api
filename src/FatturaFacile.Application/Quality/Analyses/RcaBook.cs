// <copyright file="RcaBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Reads and journals root cause analyses.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="analyses">The analyses.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RcaBook(NonconformityBook records, IRepository<QualityRootCauseAnalysis> analyses, IMapper mapper)
{
    /// <summary>Gets an analysis of the company.</summary>
    /// <param name="id">The analysis.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored analysis.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<QualityRootCauseAnalysis> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await analyses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.AnalysisNotFound();

    /// <summary>Lists the analyses of a non-conformity, oldest first.</summary>
    /// <param name="nonconformityId">The non-conformity.</param>
    /// <param name="method">The method filter, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching analyses.</returns>
    public async Task<IReadOnlyList<QualityRootCauseAnalysis>> OfAsync(Guid nonconformityId, string? method, CancellationToken cancellationToken)
    {
        var found = await analyses.ListAsync(a => a.NonconformityId == nonconformityId, cancellationToken).ConfigureAwait(false);
        var matching = found
            .Where(a => string.IsNullOrEmpty(method) || string.Equals(a.Method, method, StringComparison.Ordinal))
            .OrderBy(a => a.CreatedAt)
            .ThenBy(a => a.Id);
        return [.. matching];
    }

    /// <summary>Builds the representation of an analysis.</summary>
    /// <param name="analysis">The analysis.</param>
    /// <returns>The representation.</returns>
    public RcaAnalysisDto Describe(QualityRootCauseAnalysis analysis)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        return mapper.Map<RcaAnalysisDto>(analysis) with { Content = JsonSerializer.Deserialize<JsonElement>(analysis.Content) };
    }

    /// <summary>Gets an analysis whose non-conformity can still change.</summary>
    /// <param name="id">The analysis.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analysis with its non-conformity.</returns>
    public async Task<(QualityRootCauseAnalysis Analysis, QualityNonconformity Record)> RequireEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var analysis = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var record = await records.RequireOpenAsync(analysis.NonconformityId, cancellationToken).ConfigureAwait(false);
        return (analysis, record);
    }

    /// <summary>Adds a timeline entry about an analysis.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="name">The event.</param>
    /// <param name="analysis">The analysis.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LogAsync(QualityNonconformity record, string name, QualityRootCauseAnalysis analysis, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["analysis_id"] = analysis.Id, ["method"] = analysis.Method };
        return records.Journal.LogAsync(record, name, payload, from: null, to: null, cancellationToken);
    }

    /// <summary>Records an analysis action in the audit ledger.</summary>
    /// <param name="action">The ledger action.</param>
    /// <param name="analysis">The analysis.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(string action, QualityRootCauseAnalysis analysis, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["method"] = analysis.Method };
        return records.Journal.AuditAsync(action, nameof(QualityRootCauseAnalysis), analysis.Id, details, cancellationToken);
    }
}
