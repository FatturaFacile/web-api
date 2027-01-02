// <copyright file="DocumentQuotaUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Settings.DocumentQuota;

/// <summary>
/// The point rules of the document quota: an invoice costs one point, a commercial document a tenth.
/// </summary>
public static class DocumentQuotaUsage
{
    /// <summary>
    /// The points an invoice costs.
    /// </summary>
    public const decimal InvoicePoints = 1.0m;

    /// <summary>
    /// The points a commercial document costs.
    /// </summary>
    public const decimal CommercialDocumentPoints = 0.1m;

    /// <summary>
    /// Builds the quota of a year from the documents issued in it.
    /// </summary>
    /// <param name="limit">The limit in points, or <see langword="null"/> when the quota is not enforced.</param>
    /// <param name="invoices">The number of invoices.</param>
    /// <param name="commercialDocuments">The number of commercial documents.</param>
    /// <param name="year">The calendar year.</param>
    /// <returns>The usage.</returns>
    public static DocumentQuotaDto Describe(decimal? limit, int invoices, int commercialDocuments, int year)
    {
        var used = (invoices * InvoicePoints) + (commercialDocuments * CommercialDocumentPoints);
        return new DocumentQuotaDto(
            Enabled: limit is not null,
            Limit: limit is null ? null : Format(limit.Value),
            Used: Format(used),
            Remaining: limit is null ? null : Format(limit.Value - used),
            Year: year);
    }

    private static string Format(decimal points) => points.ToString("0.0", CultureInfo.InvariantCulture);
}
