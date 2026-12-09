// <copyright file="TenantPreferencesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TenantPreferencesTests
{
    private readonly Tenant _tenant = new("Acme", "Acme SA", "CH", "CHF");

    [Fact]
    public void Preferences_OfAFreshTenant_AreEmptyArraysInTheDeclaredOrder()
    {
        var all = _tenant.Preferences();

        Assert.Equal(TenantPreferenceGroups.All, all.Keys);
        Assert.All(all.Values, group =>
        {
            Assert.Equal(JsonValueKind.Array, group.ValueKind);
            Assert.Equal(0, group.GetArrayLength());
        });
    }

    [Fact]
    public void UpdatePreferences_StoresOnlyTheTouchedGroupAndReturnsIt()
    {
        var stored = _tenant.UpdatePreferences("company", Values(/*lang=json,strict*/ """{ "city": "Lugano", "country": "CH" }"""));

        Assert.Equal("Lugano", stored.GetProperty("city").GetString());
        Assert.Equal("Lugano", _tenant.Preferences()["company"].GetProperty("city").GetString());
        Assert.Equal(["preferences"], _tenant.Settings!.Keys);
        Assert.Equal(["company"], _tenant.Settings["preferences"].EnumerateObject().Select(p => p.Name));
        Assert.Equal(0, _tenant.Preferences()["email"].GetArrayLength());
    }

    [Fact]
    public void UpdatePreferences_NullRemovesAnOption_AndAnEmptyGroupReturnsAnEmptyArray()
    {
        _ = _tenant.UpdatePreferences("company", Values(/*lang=json,strict*/ """{ "city": "Lugano", "street": "Via 1" }"""));

        var partial = _tenant.UpdatePreferences("company", Values(/*lang=json,strict*/ """{ "city": null }"""));
        var empty = _tenant.UpdatePreferences("company", Values(/*lang=json,strict*/ """{ "street": null }"""));

        Assert.False(partial.TryGetProperty("city", out _));
        Assert.Equal("Via 1", partial.GetProperty("street").GetString());
        Assert.Equal(JsonValueKind.Array, empty.ValueKind);
        Assert.Equal(JsonValueKind.Array, _tenant.Preferences()["company"].ValueKind);
    }

    [Fact]
    public void UpdatePreferences_NestedOptions_AreMergedAndNullsRemoveKeys()
    {
        _ = _tenant.UpdatePreferences("banking", Values(/*lang=json,strict*/ """{ "reconciliation": { "auto_match_tolerance_amount": 1, "allow_partial_reconciliation": true }, "ledger_defaults": { "tax_account_code": "2200" } }"""));

        var merged = _tenant.UpdatePreferences("banking", Values(/*lang=json,strict*/ """{ "reconciliation": { "max_fee_deduction_amount": 5, "allow_partial_reconciliation": null }, "ledger_defaults": { "tax_account_code": null } }"""));

        var reconciliation = merged.GetProperty("reconciliation");
        Assert.Equal(1, reconciliation.GetProperty("auto_match_tolerance_amount").GetInt32());
        Assert.Equal(5, reconciliation.GetProperty("max_fee_deduction_amount").GetInt32());
        Assert.False(reconciliation.TryGetProperty("allow_partial_reconciliation", out _));
        Assert.False(merged.TryGetProperty("ledger_defaults", out _));
    }

    [Fact]
    public void UpdatePreferences_BankAccounts_AreKeyedByTheNormalizedIban()
    {
        _ = _tenant.UpdatePreferences("accounting", Values(/*lang=json,strict*/ """{ "bank_accounts": { "ch93 0076 2011 6238 5295 7": "1021" } }"""));

        var stored = _tenant.UpdatePreferences("accounting", Values(/*lang=json,strict*/ """{ "bank_accounts": { "CH9300762011623852957": "1022", "de89 3704 0044 0532 0130 00": "1023" } }"""));

        var accounts = stored.GetProperty("bank_accounts");
        Assert.Equal("1022", accounts.GetProperty("CH9300762011623852957").GetString());
        Assert.Equal("1023", accounts.GetProperty("DE89370400440532013000").GetString());
        Assert.Equal(2, accounts.EnumerateObject().Count());
    }

    [Fact]
    public void UpdatePreferences_ANestedKeyWithAScalar_ReplacesTheStoredObject()
    {
        _ = _tenant.UpdatePreferences("accounting", Values(/*lang=json,strict*/ """{ "accounts": { "bank_account_code": "1020" } }"""));

        var stored = _tenant.UpdatePreferences("accounting", Values(/*lang=json,strict*/ """{ "accounts": "text" }"""));

        Assert.Equal("text", stored.GetProperty("accounts").GetString());
    }

    [Fact]
    public void UpdatePreferences_FiscalRegime_IsMirroredToTheSettings()
    {
        _ = _tenant.UpdatePreferences("fiscal", Values(/*lang=json,strict*/ """{ "regime_fiscale": "RF19", "enasarco_enabled": true }"""));
        var mirrored = _tenant.Settings!["regime_fiscale"].GetString();

        _ = _tenant.UpdatePreferences("fiscal", Values(/*lang=json,strict*/ """{ "stamp_duty_charge_mode": "issuer" }"""));
        var untouched = _tenant.Settings["regime_fiscale"].GetString();
        _ = _tenant.UpdatePreferences("fiscal", Values(/*lang=json,strict*/ """{ "regime_fiscale": null }"""));

        Assert.Equal("RF19", mirrored);
        Assert.Equal("RF19", untouched);
        Assert.False(_tenant.Settings.ContainsKey("regime_fiscale"));
    }

    [Fact]
    public void UpdatePreferences_OtherGroups_DoNotMirrorTheRegime()
    {
        _ = _tenant.UpdatePreferences("company", Values(/*lang=json,strict*/ """{ "regime_fiscale": "RF01" }"""));

        Assert.False(_tenant.Settings!.ContainsKey("regime_fiscale"));
    }

    [Fact]
    public void UpdatePreferences_KeepsTheOtherSettingsAndTheUnknownStoredGroups()
    {
        _tenant.MergeSettings(Values(/*lang=json,strict*/ """{ "branding": { "default_theme": "dark" } }"""));
        typeof(Tenant).GetProperty(nameof(Tenant.Settings))!.SetValue(
            _tenant,
            Values(/*lang=json,strict*/ """{ "branding": { "default_theme": "dark" }, "security": { "two_factor": true }, "preferences": { "legacy_group": { "x": 1 }, "company": { "city": "Old" } } }"""));

        _ = _tenant.UpdatePreferences("email", Values(/*lang=json,strict*/ """{ "sender_name": "Acme" }"""));

        var settings = _tenant.Settings!;
        Assert.Equal("dark", settings["branding"].GetProperty("default_theme").GetString());
        Assert.True(settings["security"].GetProperty("two_factor").GetBoolean());
        Assert.Equal(1, settings["preferences"].GetProperty("legacy_group").GetProperty("x").GetInt32());
        Assert.Equal("Old", settings["preferences"].GetProperty("company").GetProperty("city").GetString());
        Assert.Equal("Acme", settings["preferences"].GetProperty("email").GetProperty("sender_name").GetString());
    }

    [Fact]
    public void UpdatePreferences_RejectsAnUnknownGroupAndNullValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _tenant.UpdatePreferences("nope", Values("{}")));
        Assert.Throws<ArgumentNullException>(() => _tenant.UpdatePreferences("company", null!));
    }

    [Fact]
    public void Groups_ListTheThirteenGroups()
    {
        Assert.Equal(13, TenantPreferenceGroups.All.Count);
        Assert.True(TenantPreferenceGroups.IsValid("time_tracking"));
        Assert.False(TenantPreferenceGroups.IsValid("Company"));
        Assert.False(TenantPreferenceGroups.IsValid(null));
        Assert.Equal(["reconciliation", "ledger_defaults"], TenantPreferenceGroups.NestedOptions("banking"));
        Assert.Equal(["accounts", "bank_accounts"], TenantPreferenceGroups.NestedOptions("accounting"));
        Assert.Empty(TenantPreferenceGroups.NestedOptions("company"));
    }

    [Fact]
    public void DocumentQuotaAndLimits_AreValidated()
    {
        _tenant.ChangeDocumentQuotaPoints(100.5m);
        var set = _tenant.DocumentQuotaPoints;
        _tenant.ChangeDocumentQuotaPoints(null);
        _tenant.ChangeDocumentQuotaPoints(0m);
        _tenant.ChangeDocumentQuotaPoints(Tenant.MaxDocumentQuotaPoints);
        _tenant.ChangeLimits(5, 2);

        Assert.Equal(100.5m, set);
        Assert.Equal(Tenant.MaxDocumentQuotaPoints, _tenant.DocumentQuotaPoints);
        Assert.Equal(5, _tenant.MaxUsers);
        Assert.Equal(2, _tenant.MaxCustomRoles);
        Assert.Throws<ArgumentOutOfRangeException>(() => _tenant.ChangeDocumentQuotaPoints(-0.1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => _tenant.ChangeDocumentQuotaPoints(Tenant.MaxDocumentQuotaPoints + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _tenant.ChangeLimits(-1, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => _tenant.ChangeLimits(null, -1));
        _tenant.ChangeLimits(null, null);
        Assert.Null(_tenant.MaxUsers);
    }

    private static Dictionary<string, JsonElement> Values(string json) =>
        JsonElement.Parse(json).Deserialize<Dictionary<string, JsonElement>>() ?? [];
}
