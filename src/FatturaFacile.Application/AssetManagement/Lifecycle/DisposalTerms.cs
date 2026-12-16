// <copyright file="DisposalTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The money and the document of a disposal after the sales invoice has been taken into account.</summary>
/// <param name="Percentage">The percentage disposed of, four decimals.</param>
/// <param name="Proceeds">The proceeds.</param>
/// <param name="Costs">The costs of the disposal.</param>
/// <param name="DocumentNumber">The number of the disposal document.</param>
public sealed record DisposalTerms(decimal Percentage, decimal Proceeds, decimal Costs, string? DocumentNumber)
{
    private const decimal FullDisposal = 100m;

    /// <summary>
    /// Resolves the terms: the percentage defaults to 100; the document number and, for a sale without proceeds, the proceeds come from the
    /// sales invoice when there is one.
    /// </summary>
    /// <param name="fields">The disposal fields.</param>
    /// <param name="invoice">The sales invoice, if any.</param>
    /// <returns>The terms.</returns>
    public static DisposalTerms Resolve(DisposalFields fields, Invoice? invoice)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var proceeds = AssetFormat.Round2(fields.ProceedsAmount.Value ?? 0m);
        var document = fields.DisposalDocumentNumber.Value;
        if (invoice is not null)
        {
            document ??= invoice.InvoiceNumber;
            if (proceeds <= 0m && string.Equals(fields.DisposalType.Value, "sale", StringComparison.Ordinal))
            {
                proceeds = AssetFormat.Round2(invoice.TotalNet);
            }
        }

        return new DisposalTerms(
            Math.Round(fields.DisposedPercentage.Value ?? FullDisposal, 4, MidpointRounding.AwayFromZero),
            proceeds,
            AssetFormat.Round2(fields.DisposalCosts.Value ?? 0m),
            document);
    }
}
