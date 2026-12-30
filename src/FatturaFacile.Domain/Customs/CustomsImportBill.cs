// <copyright file="CustomsImportBill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>An import customs bill, duties kept apart from the import VAT ("customs_import_bills").</summary>
public sealed class CustomsImportBill : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customs declaration.</summary>
    public Guid? DeclarationId { get; set; }

    /// <summary>Gets or sets the supplier invoice of the customs broker.</summary>
    public Guid? PassiveInvoiceId { get; set; }

    /// <summary>Gets or sets the number of the bill, unique in the company.</summary>
    public string BillNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the bill.</summary>
    public DateOnly BillDate { get; set; }

    /// <summary>Gets or sets the reference of the broker invoice.</summary>
    public string? BrokerInvoiceReference { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the customs value.</summary>
    public decimal CustomsValue { get; set; }

    /// <summary>Gets or sets the duty that is not taxable.</summary>
    public decimal DutyAmount { get; set; }

    /// <summary>Gets or sets the ancillary costs not already in the customs value.</summary>
    public decimal AncillaryCosts { get; set; }

    /// <summary>Gets or sets the import VAT rate.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the import VAT.</summary>
    public decimal ImportVatAmount { get; set; }

    /// <summary>Gets or sets the status, see <see cref="CustomsImportBillStatuses"/>.</summary>
    public string Status { get; set; } = CustomsImportBillStatuses.Draft;

    /// <summary>Gets or sets the journal entry of the posting.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
