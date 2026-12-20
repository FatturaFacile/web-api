// <copyright file="SelfInvoiceSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Esterometro;

/// <summary>The settings of the self-invoices of a company, table "self_invoice_settings" (Laravel "SelfInvoiceSetting").</summary>
public sealed class SelfInvoiceSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default sectional of the sales register.</summary>
    public const string DefaultSalesSection = "VEN-AUT";

    /// <summary>The default sectional of the purchase register.</summary>
    public const string DefaultPurchaseSection = "ACQ-RC";

    /// <summary>The default prefix of the document numbers.</summary>
    public const string DefaultPrefix = "AF-";

    /// <summary>The recipient code of a file sent to the channel of the company.</summary>
    public const string DefaultRecipient = "0000000";

    /// <summary>The value of the signature format that does not sign.</summary>
    public const string NoSignature = "none";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets how the self-invoices are generated from the supplier invoices.</summary>
    public string AutoGenerateMode { get; set; } = "auto_draft";

    /// <summary>Gets or sets a value indicating whether a validated self-invoice is recorded in the VAT registers.</summary>
    public bool AutoPostVatRegisters { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the neutral ledger entry is booked.</summary>
    public bool AutoPostJournal { get; set; } = true;

    /// <summary>Gets or sets the code of the sectional of the sales register.</summary>
    public string SalesVatSectionCode { get; set; } = DefaultSalesSection;

    /// <summary>Gets or sets the code of the sectional of the purchase register.</summary>
    public string PurchaseVatSectionCode { get; set; } = DefaultPurchaseSection;

    /// <summary>Gets or sets the prefix of the document numbers.</summary>
    public string NumberingPrefix { get; set; } = DefaultPrefix;

    /// <summary>Gets or sets the number of digits of the sequential number.</summary>
    public int NumberingPadding { get; set; } = 5;

    /// <summary>Gets or sets the recipient code written in the file.</summary>
    public string DefaultRecipientCode { get; set; } = DefaultRecipient;

    /// <summary>Gets or sets a value indicating whether the SDI code of the company is the recipient code.</summary>
    public bool UseTenantSdiCode { get; set; } = true;

    /// <summary>Gets or sets the signature format of the files.</summary>
    public string SignatureFormat { get; set; } = NoSignature;

    /// <summary>Gets or sets the clearing ledger account.</summary>
    public Guid? ClearingAccountId { get; set; }

    /// <summary>Gets or sets the ledger account of the VAT that cannot be deducted.</summary>
    public Guid? NonDeductibleAccountId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
