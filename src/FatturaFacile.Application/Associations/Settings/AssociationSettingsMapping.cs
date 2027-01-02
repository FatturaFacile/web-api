// <copyright file="AssociationSettingsMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>Maps the settings to what the screens read.</summary>
public static class AssociationSettingsMapping
{
    /// <summary>Maps the settings.</summary>
    /// <param name="row">The settings.</param>
    /// <returns>The data transfer object.</returns>
    public static AssociationSettingsDto ToDto(AssociationSetting row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new AssociationSettingsDto
        {
            CardPrefix = row.CardPrefix,
            CardPadding = row.CardPadding,
            ReceiptPrefix = row.ReceiptPrefix,
            DefaultReceiptKind = row.DefaultReceiptKind,
            FeeReminderDays = JsonSerializer.Deserialize<int[]>(row.FeeReminderDaysJson) ?? [],
            RenewalReminderDays = JsonSerializer.Deserialize<int[]>(row.RenewalReminderDaysJson) ?? [],
            CertificateAlertDays = row.CertificateAlertDays,
            PresenceMaxHours = row.PresenceMaxHours,
            LedgerEnabled = row.LedgerEnabled,
            DefaultRevenueAccountId = row.DefaultRevenueAccountId,
            MaxProxiesPerHolder = row.MaxProxiesPerHolder,
            ReimbursementAccountId = row.ReimbursementAccountId,
            ShiftAlertDays = row.ShiftAlertDays,
            VolunteerExpiryAlertDays = row.VolunteerExpiryAlertDays,
            DonationReceiptPrefix = row.DonationReceiptPrefix,
            DonationRevenueAccountId = row.DonationRevenueAccountId,
            FivePerMilleRevenueAccountId = row.FivePerMilleRevenueAccountId,
            Lex398Enabled = row.Lex398Enabled,
            Lex398Since = row.Lex398Since,
            CertificatePrefix = row.CertificatePrefix,
            TaxExemptReference = row.TaxExemptReference,
            EtsStatus = row.EtsStatus,
            Jurisdiction = row.Jurisdiction,
            NetworkCode = row.NetworkCode,
        };
    }
}
