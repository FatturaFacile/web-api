// <copyright file="ExportCuRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ExportCuRecordsQuery"/>.</summary>
/// <param name="records">The annual records.</param>
/// <param name="views">The presenter.</param>
public sealed class ExportCuRecordsQueryHandler(IRepository<CuAutonomousRecord> records, CuRecordViews views)
    : IRequestHandler<ExportCuRecordsQuery, WithholdingExportFile>
{
    private static readonly string[] Header =
    [
        "tax_year", "return_type", "recipient", "tax_code", "avs_number", "causal", "currency", "gross", "non_taxable", "non_taxable_code",
        "taxable", "withholding", "inps_worker", "inps_company", "enasarco", "avs", "source_tax",
    ];

    /// <inheritdoc/>
    public Task<WithholdingExportFile> Handle(ExportCuRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static IReadOnlyList<string> Row(CuRecordDto record, RecipientProfile? profile) =>
    [
        record.TaxYear.ToString(CultureInfo.InvariantCulture), record.ReturnType, record.RecipientName ?? string.Empty, record.TaxCode ?? string.Empty,
        profile?.AvsNumber ?? string.Empty, record.Causal ?? string.Empty, record.Currency, Money(record.GrossTotal), Money(record.NonTaxableTotal),
        record.NonTaxableCode ?? string.Empty, Money(record.TaxableTotal), Money(record.WithholdingTotal), Money(record.InpsWorkerTotal),
        Money(record.InpsCompanyTotal), Money(record.EnasarcoTotal), Money(record.AvsTotal), Money(record.SourceTaxTotal),
    ];

    private async Task<WithholdingExportFile> HandleCoreAsync(ExportCuRecordsQuery request, CancellationToken cancellationToken)
    {
        var year = request.TaxYear!.Value;
        var rows = await records.ListAsync(r => r.TaxYear == year, cancellationToken).ConfigureAwait(false);
        var presented = await views.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> lines = [Header];
        lines.AddRange(presented.Select(p => Row(p.Record, p.Profile)));
        return new WithholdingExportFile(
            CsvDocument.ToBytes(lines),
            "text/csv; charset=UTF-8",
            string.Create(CultureInfo.InvariantCulture, $"cu-{year}.csv"));
    }
}
