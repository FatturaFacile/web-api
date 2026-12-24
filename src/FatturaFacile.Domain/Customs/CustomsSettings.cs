// <copyright file="CustomsSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>The customs setup of the company ("customs_settings"). No secret is kept here.</summary>
public sealed class CustomsSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the channel, see <see cref="CustomsChannels"/>.</summary>
    public string Channel { get; set; } = CustomsChannels.Local;

    /// <summary>Gets or sets a value indicating whether assessment decisions are retrieved daily.</summary>
    public bool AutoRetrieve { get; set; }

    /// <summary>Gets or sets the trader identification number (UID) of the declarant.</summary>
    public string? TraderIdentificationNumber { get; set; }

    /// <summary>Gets or sets the declarant number.</summary>
    public int? DeclarantNumber { get; set; }

    /// <summary>Gets or sets the declarant name.</summary>
    public string? DeclarantName { get; set; }

    /// <summary>Gets or sets the declarant street.</summary>
    public string? DeclarantStreet { get; set; }

    /// <summary>Gets or sets the declarant postal code.</summary>
    public string? DeclarantPostalCode { get; set; }

    /// <summary>Gets or sets the declarant city.</summary>
    public string? DeclarantCity { get; set; }

    /// <summary>Gets or sets the declarant country.</summary>
    public string? DeclarantCountry { get; set; }

    /// <summary>Gets or sets the customs account (ZAZ).</summary>
    public string? CustomsAccount { get; set; }

    /// <summary>Gets or sets the VAT account at customs.</summary>
    public string? VatAccount { get; set; }

    /// <summary>Gets or sets the VAT number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the role used to request receipts (0 to 2).</summary>
    public int? ReceiptRole { get; set; }

    /// <summary>Gets or sets the ledger account of the duty expense.</summary>
    public Guid? DutyExpenseAccountId { get; set; }

    /// <summary>Gets or sets the ledger account owed to customs.</summary>
    public Guid? CustomsPayableAccountId { get; set; }

    /// <summary>Gets or sets the ledger account of the import VAT.</summary>
    public Guid? ImportVatAccountId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
