// <copyright file="ReadReportingFeedCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Reads the feed inside the tenant of the key; null when the key is not valid.</summary>
/// <param name="keys">The API keys.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="datasets">The datasets.</param>
/// <param name="audit">The audit.</param>
public sealed class ReadReportingFeedCommandHandler(IReportingApiKeyVerifier keys, ITenantProvider tenants, ReportingDatasets datasets, DataExportAudit audit)
    : IRequestHandler<ReadReportingFeedCommand, ReportingFeedDto?>
{
    /// <summary>The scope a key needs.</summary>
    public const string Scope = "reporting.read";

    private const int MaxPageSize = 1000;

    /// <inheritdoc/>
    public Task<ReportingFeedDto?> Handle(ReadReportingFeedCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Row(IReadOnlyList<string> columns, object?[] cells) =>
        columns.Select((column, index) => KeyValuePair.Create(column, cells[index])).ToDictionary(StringComparer.Ordinal);

    private async Task<ReportingFeedDto?> HandleCoreAsync(ReadReportingFeedCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Token) || await keys.VerifyAsync(request.Token, cancellationToken).ConfigureAwait(false) is not { } key)
        {
            return null;
        }

        if (!key.Scopes.Contains(Scope, StringComparer.Ordinal))
        {
            throw DataExportErrors.ScopeMissing();
        }

        tenants.SetTenant(key.TenantId);
        var columns = ReportingDatasets.Columns(request.Dataset);
        var from = DataExportDates.Parse(request.From);
        var to = DataExportDates.Parse(request.To);
        var top = Math.Clamp(request.Top, 1, MaxPageSize);
        var skip = Math.Max(0, request.Skip);
        var count = await datasets.CountAsync(request.Dataset, from, to, cancellationToken).ConfigureAwait(false);
        var rows = await datasets.RowsAsync(request.Dataset, from, to, skip, top, cancellationToken).ConfigureAwait(false);
        if (skip == 0)
        {
            await audit.AppendAsync(DataExportAudit.FeedRead, request.Dataset, details: null, cancellationToken).ConfigureAwait(false);
        }

        return new ReportingFeedDto
        {
            Count = count,
            Value = [.. rows.Select(row => Row(columns, row))],
        };
    }
}
