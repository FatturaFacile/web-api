// <copyright file="AssociationSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Tenant-level configuration for the Associations module ("assoc_settings").
/// </summary>
public sealed class AssociationSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets or sets the prefix of donor certificate numbers.</summary>
    public string CertificatePrefix { get; set; } = "CERT-";

    /// <summary>Gets or sets the tax exemption decision printed on certificates.</summary>
    public string? TaxExemptReference { get; set; }

    /// <summary>Gets or sets the third sector qualification.</summary>
    public string? EtsStatus { get; set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the prefix for membership card numbers.</summary>
    public string CardPrefix { get; set; } = string.Empty;

    /// <summary>Gets or sets the zero-padding width for sequential card numbers.</summary>
    public int CardPadding { get; set; } = 6;

    /// <summary>Gets or sets the prefix for association receipts.</summary>
    public string ReceiptPrefix { get; set; } = "REC-";

    /// <summary>Gets or sets the default receipt kind ("simple" or "tax_deductible").</summary>
    public string DefaultReceiptKind { get; set; } = "simple";

    /// <summary>Gets or sets the JSON array of days before due date to send fee reminders.</summary>
    public string FeeReminderDaysJson { get; set; } = "[30,15,7]";

    /// <summary>Gets or sets the JSON array of days before expiry to send renewal reminders.</summary>
    public string RenewalReminderDaysJson { get; set; } = "[30,7]";

    /// <summary>Gets or sets the number of days before medical certificate expiry to raise alerts.</summary>
    public int CertificateAlertDays { get; set; } = 30;

    /// <summary>Gets or sets the maximum hours a presence stays open without an exit scan.</summary>
    public int PresenceMaxHours { get; set; } = 12;

    /// <summary>Gets or sets a value indicating whether automatic general ledger posting is enabled.</summary>
    public bool LedgerEnabled { get; set; } = true;

    /// <summary>Gets or sets the optional default revenue account identifier.</summary>
    public Guid? DefaultRevenueAccountId { get; set; }

    /// <summary>Gets or sets the jurisdiction (CH or IT); the country of the company when null.</summary>
    public string? Jurisdiction { get; set; }

    /// <summary>Gets or sets the prefix of the donation receipt numbers.</summary>
    public string DonationReceiptPrefix { get; set; } = "DON-";

    /// <summary>Gets or sets the revenue account of donations without a campaign account.</summary>
    public Guid? DonationRevenueAccountId { get; set; }

    /// <summary>Gets or sets the revenue account of the 5x1000; without it nothing is posted.</summary>
    public Guid? FivePerMilleRevenueAccountId { get; set; }

    /// <summary>Gets or sets a value indicating whether the company keeps the register of Law 398/1991.</summary>
    public bool Lex398Enabled { get; set; }

    /// <summary>Gets or sets the optional federation/network code.</summary>
    public string? NetworkCode { get; set; }

    /// <summary>Gets or sets the maximum number of proxies a single participant may hold in a meeting.</summary>
    public int? MaxProxiesPerHolder { get; set; }

    /// <summary>Gets or sets the ledger account of reimbursements without one of their own or of their campaign.</summary>
    public Guid? ReimbursementAccountId { get; set; }

    /// <summary>Gets or sets how many days before a shift its missing volunteers are reported.</summary>
    public int ShiftAlertDays { get; set; } = 3;

    /// <summary>Gets or sets how many days before expiry trainings and insurance are reported.</summary>
    public int VolunteerExpiryAlertDays { get; set; } = 30;

    /// <summary>Gets or sets the day the regime of law 398/1991 was opted for.</summary>
    public DateOnly? Lex398Since { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
