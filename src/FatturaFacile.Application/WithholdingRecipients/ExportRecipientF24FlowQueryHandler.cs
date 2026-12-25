// <copyright file="ExportRecipientF24FlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ExportRecipientF24FlowQuery"/>.</summary>
/// <param name="flow">The monthly flow.</param>
public sealed class ExportRecipientF24FlowQueryHandler(RecipientMonthFlow flow) : IRequestHandler<ExportRecipientF24FlowQuery, WithholdingExportFile>
{
    /// <inheritdoc/>
    public Task<WithholdingExportFile> Handle(ExportRecipientF24FlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Month!, cancellationToken);
    }

    private static IReadOnlyList<string> Row(RecipientF24PreviewLineDto line, string due) =>
    [
        line.Section, line.TaxCode, line.ReferenceMonth, line.ReferenceYear.ToString(CultureInfo.InvariantCulture), line.Amount.ToString("0.00", CultureInfo.InvariantCulture), due,
    ];

    private async Task<WithholdingExportFile> HandleCoreAsync(string month, CancellationToken cancellationToken)
    {
        var preview = await flow.F24Async(month, cancellationToken).ConfigureAwait(false);
        var due = preview.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
        List<IReadOnlyList<string>> lines = [["section", "tax_code", "reference_month", "reference_year", "amount_debit", "due_date"]];
        lines.AddRange(preview.Lines.Select(l => Row(l, due)));
        return new WithholdingExportFile(CsvDocument.ToBytes(lines), "text/csv; charset=UTF-8", "f24-" + month + ".csv");
    }
}
