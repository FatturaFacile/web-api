// <copyright file="PassiveInvoiceWithholding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A withholding tax read from a received document (table "passive_invoice_withholdings"): the amount the buyer pays to the
/// tax authority instead of the supplier.
/// </summary>
/// <param name="passiveInvoiceId">The owning document.</param>
/// <param name="supplierId">The supplier the tax is withheld from.</param>
/// <param name="type">The withholding type (RT01 and so on).</param>
/// <param name="rate">The withholding rate percentage.</param>
/// <param name="amount">The amount withheld.</param>
public sealed class PassiveInvoiceWithholding(Guid passiveInvoiceId, Guid supplierId, string type, decimal rate, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The withholding type of a document that states none.
    /// </summary>
    public const string DefaultType = "RT01";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning document.
    /// </summary>
    public Guid PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets the supplier the tax is withheld from.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the withholding type.
    /// </summary>
    public string Type { get; } = CatalogText.Optional(type, 10, nameof(type)) ?? DefaultType;

    /// <summary>
    /// Gets the payment reason code (two characters), when stated.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets the withholding rate percentage.
    /// </summary>
    public decimal Rate { get; } = rate;

    /// <summary>
    /// Gets the amount the tax is computed on, when known.
    /// </summary>
    public decimal? TaxableAmount { get; private set; }

    /// <summary>
    /// Gets the amount withheld.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <summary>
    /// Gets the year the tax is withheld in.
    /// </summary>
    public int? WithheldYear { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the details of the withholding.
    /// </summary>
    /// <param name="reason">The payment reason code (the first two characters are kept), or <see langword="null"/>.</param>
    /// <param name="taxableAmount">The taxable amount, or <see langword="null"/>.</param>
    /// <param name="withheldYear">The year, or <see langword="null"/>.</param>
    public void SetDetails(string? reason, decimal? taxableAmount, int? withheldYear)
    {
        var trimmed = CatalogText.Optional(reason, int.MaxValue, nameof(reason));
        Reason = trimmed?[..Math.Min(2, trimmed.Length)];
        TaxableAmount = taxableAmount;
        WithheldYear = withheldYear;
    }
}
