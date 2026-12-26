// <copyright file="GetMigrationTemplateFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="GetMigrationTemplateFileQuery"/>.</summary>
public sealed class GetMigrationTemplateFileQueryHandler : IRequestHandler<GetMigrationTemplateFileQuery, BulkFile>
{
    /// <inheritdoc/>
    public Task<BulkFile> Handle(GetMigrationTemplateFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var fields = MigrationSchema.Of(request.EntityType!);
        List<string> headers = [.. fields.Select(f => f.Field)];
        IReadOnlyList<object?> samples = [.. fields.Select(f => f.Sample)];
        var csv = string.Equals(request.Format, "csv", StringComparison.Ordinal);
        var locale = LocaleCode.ResolveBestMatch(request.Locale ?? "en")?.Value ?? "en";
        var name = $"fatturafacile-migration-{request.EntityType!.ToUpperInvariant()}-{locale}".Replace("..", ".", StringComparison.Ordinal);
        var file = csv
            ? new BulkFile(BulkCsvWriter.Write([headers, samples], ";", bom: true), BulkFile.Csv, name + ".csv")
            : new BulkFile(new XlsxWorkbookWriter().AddSheet("Data", headers, [samples]).ToArray(), BulkFile.Xlsx, name + ".xlsx");
        return Task.FromResult(file);
    }
}
