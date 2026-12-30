// <copyright file="GetBulkErrorReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="GetBulkErrorReportQuery"/>.</summary>
/// <param name="reader">The operations.</param>
/// <param name="errors">The rejected rows.</param>
/// <param name="texts">The texts.</param>
public sealed class GetBulkErrorReportQueryHandler(BulkOperationReader reader, IRepository<BulkOperationError> errors, BulkTexts texts) : IRequestHandler<GetBulkErrorReportQuery, BulkFile>
{
    /// <inheritdoc/>
    public Task<BulkFile> Handle(GetBulkErrorReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkFile> HandleCoreAsync(GetBulkErrorReportQuery request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await errors.ListAsync(e => e.BulkOperationId == request.Id, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            throw new EntityNotFoundException("bulk_error_report_not_found", "There is no error report.", parameters: null);
        }

        var headers = BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson).File?.Headers ?? [];
        var title = new List<string>();
        foreach (var key in new[] { "row_number", "failing_columns", "error_messages" })
        {
            title.Add(await texts.TextAsync("REPORT." + key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false));
        }

        title.AddRange(headers);
        var lines = new List<IReadOnlyList<object?>>();
        foreach (var error in rows.OrderBy(r => r.RowNumber))
        {
            var issues = BulkJson.Deserialize<List<BulkIssue>>(error.IssuesJson);
            var messages = new List<string>();
            foreach (var issue in issues)
            {
                messages.Add(await texts.IssueAsync(issue.Code, issue.Parameters, cancellationToken).ConfigureAwait(false));
            }

            var raw = BulkJson.Deserialize<Dictionary<string, string?>>(error.RawJson);
            var failing = issues.Select(i => i.Column ?? i.Field).Where(c => !string.IsNullOrEmpty(c)).Distinct(StringComparer.Ordinal);
            lines.Add([error.RowNumber, string.Join(", ", failing), string.Join(" | ", messages), .. headers.Select(h => (object?)raw.GetValueOrDefault(h))]);
        }

        var xlsx = string.Equals(request.Format, "xlsx", StringComparison.Ordinal);
        var name = $"error-report-{operation.EntityType}-{operation.Id.ToString("N")[^8..]}.{(xlsx ? "xlsx" : "csv")}";
        var content = xlsx
            ? new XlsxWorkbookWriter().AddSheet("errors", title, lines).ToArray()
            : BulkCsvWriter.Write([title, .. lines], ";", bom: true);
        return new BulkFile(content, xlsx ? BulkFile.Xlsx : BulkFile.Csv, name);
    }
}
