// <copyright file="Warranty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The warranty of a sold unit (serial number) or batch (lot number): product, customer, period and coverage (table
/// "returns_warranties").
/// </summary>
/// <param name="productId">The product.</param>
/// <param name="contactId">The customer.</param>
/// <param name="startsOn">The first day of the warranty.</param>
/// <param name="endsOn">The last day of the warranty.</param>
public sealed class Warranty(Guid productId, Guid contactId, DateOnly startsOn, DateOnly endsOn) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of a serial or lot number.</summary>
    public const int IdentifierMaxLength = 100;

    /// <summary>The maximum length of the coverage terms and of the void reason.</summary>
    public const int TextMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>Gets the invoice the unit was sold with.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the serial number of the unit.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the lot number of the batch.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the first day of the warranty.</summary>
    public DateOnly StartsOn { get; private set; } = startsOn <= endsOn
        ? startsOn
        : throw new ArgumentException("The warranty cannot end before it starts.", nameof(endsOn));

    /// <summary>Gets the last day of the warranty.</summary>
    public DateOnly EndsOn { get; private set; } = endsOn;

    /// <summary>Gets what the warranty covers (see <see cref="WarrantyCoverageTypes"/>).</summary>
    public string CoverageType { get; private set; } = WarrantyCoverageTypes.Full;

    /// <summary>Gets the terms of the coverage.</summary>
    public string? CoverageTerms { get; private set; }

    /// <summary>Gets the status (see <see cref="WarrantyStatuses"/>).</summary>
    public string Status { get; private set; } = WarrantyStatuses.Active;

    /// <summary>Gets why the warranty was voided.</summary>
    public string? VoidReason { get; private set; }

    /// <summary>Gets a value indicating whether the warranty was voided.</summary>
    public bool IsVoid => string.Equals(Status, WarrantyStatuses.Void, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the invoice and the unit or batch the warranty covers.
    /// </summary>
    /// <param name="invoiceId">The invoice, if any.</param>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotNumber">The lot number.</param>
    public void SetUnit(Guid? invoiceId, string? serialNumber, string? lotNumber)
    {
        InvoiceId = invoiceId;
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
    }

    /// <summary>
    /// Sets the coverage.
    /// </summary>
    /// <param name="coverageType">The coverage type.</param>
    /// <param name="terms">The terms.</param>
    /// <exception cref="ArgumentOutOfRangeException">The coverage type is unknown.</exception>
    public void SetCoverage(string coverageType, string? terms)
    {
        CoverageType = WarrantyCoverageTypes.IsValid(coverageType)
            ? coverageType
            : throw new ArgumentOutOfRangeException(nameof(coverageType), coverageType, "Unknown coverage type.");
        CoverageTerms = CatalogText.Optional(terms, TextMaxLength, nameof(terms));
    }

    /// <summary>
    /// Moves the period of the warranty.
    /// </summary>
    /// <param name="newStartsOn">The first day.</param>
    /// <param name="newEndsOn">The last day.</param>
    /// <exception cref="ArgumentException">The period ends before it starts.</exception>
    public void Reschedule(DateOnly newStartsOn, DateOnly newEndsOn)
    {
        if (newEndsOn < newStartsOn)
        {
            throw new ArgumentException("The warranty cannot end before it starts.", nameof(newEndsOn));
        }

        StartsOn = newStartsOn;
        EndsOn = newEndsOn;
    }

    /// <summary>
    /// Voids the warranty.
    /// </summary>
    /// <param name="reason">Why the warranty is voided.</param>
    public void Void(string reason)
    {
        Status = WarrantyStatuses.Void;
        VoidReason = CatalogText.Required(reason, TextMaxLength, nameof(reason));
    }
}
