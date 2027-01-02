// <copyright file="AssociationSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>The settings of the module for one company.</summary>
public sealed record AssociationSettingsDto
{
    /// <summary>Gets the prefix of card numbers.</summary>
    public string CardPrefix { get; init; } = string.Empty;

    /// <summary>Gets the digits of card numbers.</summary>
    public int CardPadding { get; init; }

    /// <summary>Gets the prefix of receipts.</summary>
    public string ReceiptPrefix { get; init; } = string.Empty;

    /// <summary>Gets the default kind of receipt.</summary>
    public string DefaultReceiptKind { get; init; } = string.Empty;

    /// <summary>Gets the days before the due date of the fee reminders.</summary>
    public IReadOnlyList<int> FeeReminderDays { get; init; } = [];

    /// <summary>Gets the days before the expiry of the renewal reminders.</summary>
    public IReadOnlyList<int> RenewalReminderDays { get; init; } = [];

    /// <summary>Gets the days before which certificates are reported.</summary>
    public int CertificateAlertDays { get; init; }

    /// <summary>Gets after how many hours a presence is closed.</summary>
    public int PresenceMaxHours { get; init; }

    /// <summary>Gets a value indicating whether fees are posted to the ledger.</summary>
    public bool LedgerEnabled { get; init; }

    /// <summary>Gets the revenue account of fees.</summary>
    public Guid? DefaultRevenueAccountId { get; init; }

    /// <summary>Gets the most proxies one person may hold.</summary>
    public int? MaxProxiesPerHolder { get; init; }

    /// <summary>Gets the default expense account of reimbursements.</summary>
    public Guid? ReimbursementAccountId { get; init; }

    /// <summary>Gets how many days before a shift missing volunteers are reported.</summary>
    public int ShiftAlertDays { get; init; }

    /// <summary>Gets how many days before expiry trainings and insurance are reported.</summary>
    public int VolunteerExpiryAlertDays { get; init; }

    /// <summary>Gets the prefix of donation receipts.</summary>
    public string DonationReceiptPrefix { get; init; } = string.Empty;

    /// <summary>Gets the revenue account of donations.</summary>
    public Guid? DonationRevenueAccountId { get; init; }

    /// <summary>Gets the revenue account of the 5 per mille.</summary>
    public Guid? FivePerMilleRevenueAccountId { get; init; }

    /// <summary>Gets a value indicating whether the regime of law 398/1991 applies.</summary>
    public bool Lex398Enabled { get; init; }

    /// <summary>Gets the day the regime was opted for.</summary>
    public DateOnly? Lex398Since { get; init; }

    /// <summary>Gets the prefix of donor certificates.</summary>
    public string CertificatePrefix { get; init; } = string.Empty;

    /// <summary>Gets the tax exemption reference.</summary>
    public string? TaxExemptReference { get; init; }

    /// <summary>Gets the third-sector status.</summary>
    public string? EtsStatus { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the code in the affiliation network.</summary>
    public string? NetworkCode { get; init; }
}
