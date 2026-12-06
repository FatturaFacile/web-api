// <copyright file="PaymentImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// One import of an e-banking camt.053 or camt.054 statement (table "payment_imports"): its counters tell how many credits
/// the file held, how many were matched to an invoice and how many were already imported before.
/// </summary>
/// <param name="fileName">The name of the uploaded file.</param>
/// <param name="userId">The user who uploaded the file, when known.</param>
public sealed class PaymentImport(string fileName, Guid? userId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the file name.
    /// </summary>
    public const int FileNameMaxLength = 255;

    /// <summary>
    /// The format of the imports of this API.
    /// </summary>
    public const string CamtFormat = "camt";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user who uploaded the file.
    /// </summary>
    public Guid? UserId { get; } = userId;

    /// <summary>
    /// Gets the name of the uploaded file.
    /// </summary>
    public string FileName { get; } = CatalogText.Required(fileName, FileNameMaxLength, nameof(fileName));

    /// <summary>
    /// Gets the format of the file.
    /// </summary>
    public string Format { get; } = CamtFormat;

    /// <summary>
    /// Gets the number of credits found in the file.
    /// </summary>
    public int TotalEntries { get; private set; }

    /// <summary>
    /// Gets the number of credits matched to an invoice.
    /// </summary>
    public int MatchedEntries { get; private set; }

    /// <summary>
    /// Gets the number of credits skipped because they were imported before.
    /// </summary>
    public int DuplicateEntries { get; private set; }

    /// <summary>
    /// Gets the bank charges of the imported credits.
    /// </summary>
    public decimal TotalFees { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the number of credits found in the file.
    /// </summary>
    /// <param name="totalEntries">The number of credits (not negative).</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is negative.</exception>
    public void SetTotalEntries(int totalEntries)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalEntries);
        TotalEntries = totalEntries;
    }

    /// <summary>
    /// Records the outcome of the matching.
    /// </summary>
    /// <param name="matched">The number of credits matched.</param>
    /// <param name="duplicates">The number of credits skipped as duplicates.</param>
    /// <param name="fees">The bank charges of the imported credits.</param>
    /// <exception cref="ArgumentOutOfRangeException">A number is negative.</exception>
    public void SetOutcome(int matched, int duplicates, decimal fees)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(matched);
        ArgumentOutOfRangeException.ThrowIfNegative(duplicates);
        ArgumentOutOfRangeException.ThrowIfNegative(fees);
        MatchedEntries = matched;
        DuplicateEntries = duplicates;
        TotalFees = fees;
    }

    /// <summary>
    /// Counts one more matched credit (a manual match).
    /// </summary>
    public void CountMatch() => MatchedEntries++;
}
