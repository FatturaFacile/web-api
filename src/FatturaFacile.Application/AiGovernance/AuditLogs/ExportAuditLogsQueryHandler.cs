// <copyright file="ExportAuditLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Handles <see cref="ExportAuditLogsQuery"/>. The JSON export stops at <see cref="AiGovernanceDefaults.JsonExportLimit"/> rows and
/// the CSV file at <see cref="AiGovernanceDefaults.CsvExportLimit"/> (the Laravel CSV streams without a limit).
/// </summary>
/// <param name="logs">The register.</param>
/// <param name="logger">The register verifier.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportAuditLogsQueryHandler(IRepository<AiAuditLog> logs, AiAuditLogger logger, IQueryExecutor executor, IDateTimeProvider clock)
    : IRequestHandler<ExportAuditLogsQuery, AuditLogExport>
{
    /// <inheritdoc/>
    public Task<AuditLogExport> Handle(ExportAuditLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AuditLogExport> HandleCoreAsync(ExportAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var asJson = string.Equals(request.Format, "json", StringComparison.OrdinalIgnoreCase);
        var limit = asJson ? AiGovernanceDefaults.JsonExportLimit : AiGovernanceDefaults.CsvExportLimit;
        var selection = request.Filter.Apply(logs.Query()).OrderBy(l => l.ChainSequence).Take(limit);
        var records = await executor.ToListAsync(selection, cancellationToken).ConfigureAwait(false);
        if (!asJson)
        {
            var rows = new List<IReadOnlyList<string>> { AuditLogExportRows.Columns };
            rows.AddRange(records.Select(AuditLogExportRows.Cells));
            var name = "ai-audit-register-" + clock.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".csv";
            return new AuditLogExport(Json: null, new AuditLogFile(name, AuditLogExportRows.ToCsv(rows)));
        }

        var chain = await logger.VerifyAsync(cancellationToken).ConfigureAwait(false);
        var objects = records
            .Select(record => (IReadOnlyDictionary<string, string>)AuditLogExportRows.Columns
                .Zip(AuditLogExportRows.Cells(record), (column, cell) => (column, cell))
                .ToDictionary(pair => pair.column, pair => pair.cell, StringComparer.Ordinal))
            .ToList();
        return new AuditLogExport(new AuditLogJsonExport(chain, objects), File: null);
    }
}
