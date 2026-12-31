// <copyright file="CustomsQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A price offered for a dossier ("customs_quotes").</summary>
public sealed class CustomsQuote : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string QuoteNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, see <see cref="CustomsQuoteStatuses"/>.</summary>
    public string Status { get; set; } = CustomsQuoteStatuses.Draft;

    /// <summary>Gets or sets a value indicating whether the lines were written by hand.</summary>
    public bool IsSpot { get; set; }

    /// <summary>Gets or sets the tariff grid the price came from.</summary>
    public Guid? TariffGridId { get; set; }

    /// <summary>Gets or sets the discount of the customer in percent.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the total of the lines.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the last day the quote holds.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
