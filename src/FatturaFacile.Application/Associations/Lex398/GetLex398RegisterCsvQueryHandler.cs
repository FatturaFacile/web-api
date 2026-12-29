// <copyright file="GetLex398RegisterCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Handles <see cref="GetLex398RegisterCsvQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="register">The register.</param>
public sealed class GetLex398RegisterCsvQueryHandler(AssociationCapabilityGate gate, Lex398Register register)
    : IRequestHandler<GetLex398RegisterCsvQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetLex398RegisterCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Safe(string? value) => LedgerAccountsExporter.Neutralize(value ?? string.Empty);

    private async Task<AssociationFileDto> HandleCoreAsync(GetLex398RegisterCsvQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var csv = new CsvBuilder();
        csv.Row("date", "document", "counterparty", "description", "taxable", "vat_rate", "vat", "total", "source");
        foreach (var row in await register.EntriesAsync(request.Year, cancellationToken).ConfigureAwait(false))
        {
            csv.Row(
                row.EntryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Safe(row.DocumentNumber),
                Safe(row.Counterparty),
                Safe(row.Description),
                row.TaxableAmount,
                row.VatRate,
                row.VatAmount,
                row.TotalAmount,
                row.SourceType);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new AssociationFileDto(content, "text/csv; charset=utf-8", string.Create(CultureInfo.InvariantCulture, $"lex398-{request.Year}.csv"));
    }
}
