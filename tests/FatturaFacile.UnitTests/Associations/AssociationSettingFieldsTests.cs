// <copyright file="AssociationSettingFieldsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Settings;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.UnitTests.Associations;

/// <summary>Tests of the checks of each setting.</summary>
public sealed class AssociationSettingFieldsTests
{
    /// <summary>Acceptable values are applied.</summary>
    /// <param name="name">The setting.</param>
    /// <param name="json">The value.</param>
    [Theory]
    [InlineData("card_prefix", "null")]
    [InlineData("card_padding", "8")]
    [InlineData("receipt_prefix", "\"R-\"")]
    [InlineData("default_receipt_kind", "\"full\"")]
    [InlineData("fee_reminder_days", "[30,7]")]
    [InlineData("renewal_reminder_days", "[]")]
    [InlineData("certificate_alert_days", "\"15\"")]
    [InlineData("presence_max_hours", "24")]
    [InlineData("ledger_enabled", "false")]
    [InlineData("default_revenue_account_id", "null")]
    [InlineData("max_proxies_per_holder", "3")]
    [InlineData("max_proxies_per_holder", "null")]
    [InlineData("reimbursement_account_id", "\"0197b3a0-0000-7000-8000-000000000001\"")]
    [InlineData("shift_alert_days", "0")]
    [InlineData("volunteer_expiry_alert_days", "30")]
    [InlineData("donation_receipt_prefix", "\"D-\"")]
    [InlineData("donation_revenue_account_id", "\"\"")]
    [InlineData("five_per_mille_revenue_account_id", "null")]
    [InlineData("lex398_enabled", "true")]
    [InlineData("lex398_since", "\"2026-01-01\"")]
    [InlineData("lex398_since", "null")]
    public void TryApply_AcceptsValidValues(string name, string json) => Assert.True(Apply(name, json));

    /// <summary>Values out of range or of the wrong kind are refused.</summary>
    /// <param name="name">The setting.</param>
    /// <param name="json">The value.</param>
    [Theory]
    [InlineData("card_padding", "13")]
    [InlineData("receipt_prefix", "null")]
    [InlineData("default_receipt_kind", "\"other\"")]
    [InlineData("fee_reminder_days", "[400]")]
    [InlineData("fee_reminder_days", "\"7\"")]
    [InlineData("ledger_enabled", "1")]
    [InlineData("lex398_enabled", "null")]
    [InlineData("default_revenue_account_id", "\"x\"")]
    [InlineData("max_proxies_per_holder", "0")]
    [InlineData("presence_max_hours", "true")]
    [InlineData("lex398_since", "\"01.01.2026\"")]
    public void TryApply_RefusesInvalidValues(string name, string json) => Assert.False(Apply(name, json));

    private static bool Apply(string name, string json)
    {
        using var document = JsonDocument.Parse(json);
        return AssociationSettingFields.TryApply(new AssociationSetting(), name, document.RootElement);
    }
}
