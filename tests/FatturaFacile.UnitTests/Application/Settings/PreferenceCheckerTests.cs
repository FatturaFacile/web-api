// <copyright file="PreferenceCheckerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Settings.Preferences;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.Application.Settings;

public sealed class PreferenceCheckerTests
{
    [Fact]
    public void EveryGroupHasRules_AndUnknownGroupsHaveNone()
    {
        Assert.All(TenantPreferenceGroups.All, group => Assert.NotNull(PreferenceSchemas.ForGroup(group)));
        Assert.Null(PreferenceSchemas.ForGroup("nope"));
        Assert.Null(PreferenceSchemas.ForGroup(null));
    }

    [Fact]
    public void UnknownGroupsAndNonObjectBodies_KeepNothing()
    {
        var unknown = PreferenceChecker.Check("nope", Json(/*lang=json,strict*/ """{ "a": 1 }"""));
        var list = PreferenceChecker.Check("company", Json("[1]"));

        Assert.True(unknown.IsValid);
        Assert.Empty(unknown.Values);
        Assert.True(list.IsValid);
        Assert.Empty(list.Values);
    }

    [Fact]
    public void OnlyTheDefinedOptionsAreKept_AndTextsAreTrimmed()
    {
        var check = PreferenceChecker.Check("company", Json(/*lang=json,strict*/ """{ "city": "  Lugano ", "street": "  ", "unknown": 1, "country": "CH" }"""));

        Assert.True(check.IsValid);
        Assert.Equal(["city", "country", "street"], check.Values.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(JsonValueKind.Null, check.Values["street"].ValueKind);
        Assert.Equal("Lugano", check.Values["city"].GetString());
    }

    [Fact]
    public void ExplicitNullsAreKept_SoTheyCanClearAnOption()
    {
        var check = PreferenceChecker.Check("company", Json(/*lang=json,strict*/ """{ "city": null, "street": "" }"""));

        Assert.True(check.IsValid);
        Assert.Equal(JsonValueKind.Null, check.Values["city"].ValueKind);
        Assert.Equal(JsonValueKind.Null, check.Values["street"].ValueKind);
    }

    [Theory]
    [InlineData("company", /*lang=json,strict*/ """{ "street": 5 }""", "street")]
    [InlineData("company", /*lang=json,strict*/ """{ "street": "x" }""", null)]
    [InlineData("company", /*lang=json,strict*/ """{ "city": "01234567890123456789012345678901234567" }""", "city")]
    [InlineData("company", /*lang=json,strict*/ """{ "country": "ch" }""", "country")]
    [InlineData("company", /*lang=json,strict*/ """{ "country": "CHE" }""", "country")]
    [InlineData("company", /*lang=json,strict*/ """{ "timezone": "Nowhere/City" }""", "timezone")]
    [InlineData("company", /*lang=json,strict*/ """{ "timezone": "UTC" }""", null)]
    [InlineData("email", /*lang=json,strict*/ """{ "reply_to": "nope" }""", "reply_to")]
    [InlineData("email", /*lang=json,strict*/ """{ "reply_to": "a b@c.it" }""", "reply_to")]
    [InlineData("email", /*lang=json,strict*/ """{ "bcc": "a@b@c.it" }""", "bcc")]
    [InlineData("email", /*lang=json,strict*/ """{ "bcc": "a@" }""", "bcc")]
    [InlineData("email", /*lang=json,strict*/ """{ "reply_to": "me@acme.ch", "bcc": "x@acme.ch" }""", null)]
    [InlineData("invoice", /*lang=json,strict*/ """{ "default_payment_term_id": "nope" }""", "default_payment_term_id")]
    [InlineData("invoice", /*lang=json,strict*/ """{ "default_payment_term_id": "0198a3b4-7d2e-7c10-9a55-0123456789ab" }""", null)]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_max_level": 4 }""", "reminder_max_level")]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_max_level": 0 }""", "reminder_max_level")]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_max_level": 2.5 }""", "reminder_max_level")]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_max_level": "2" }""", null)]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_max_level": "x" }""", "reminder_max_level")]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_grace_days": 0 }""", null)]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_interval_days": 366 }""", "reminder_interval_days")]
    [InlineData("invoice", /*lang=json,strict*/ """{ "reminder_interval_days": true }""", "reminder_interval_days")]
    [InlineData("sdi", /*lang=json,strict*/ """{ "send_enabled": "maybe" }""", "send_enabled")]
    [InlineData("sdi", /*lang=json,strict*/ """{ "send_enabled": 2 }""", "send_enabled")]
    [InlineData("sdi", /*lang=json,strict*/ """{ "send_enabled": {} }""", "send_enabled")]
    [InlineData("sdi", /*lang=json,strict*/ """{ "send_enabled": "1" }""", null)]
    [InlineData("sdi", /*lang=json,strict*/ """{ "send_enabled": 0 }""", null)]
    [InlineData("sdi", /*lang=json,strict*/ """{ "send_enabled": true }""", null)]
    [InlineData("time_tracking", /*lang=json,strict*/ """{ "retention_years": 4 }""", "retention_years")]
    [InlineData("time_tracking", /*lang=json,strict*/ """{ "retention_years": 31 }""", "retention_years")]
    [InlineData("time_tracking", /*lang=json,strict*/ """{ "retention_years": 10 }""", null)]
    [InlineData("visitors", /*lang=json,strict*/ """{ "retention_days": 0 }""", "retention_days")]
    [InlineData("visitors", /*lang=json,strict*/ """{ "retention_days": 3650 }""", null)]
    [InlineData("sales", /*lang=json,strict*/ """{ "credit_check_mode": "strict" }""", "credit_check_mode")]
    [InlineData("sales", /*lang=json,strict*/ """{ "credit_check_mode": "off", "credit_block_overdue_days": 30 }""", null)]
    [InlineData("sales", /*lang=json,strict*/ """{ "credit_block_overdue_days": 3651 }""", "credit_block_overdue_days")]
    [InlineData("inventory", /*lang=json,strict*/ """{ "auto_deactivate_on_zero_stock": "x" }""", "auto_deactivate_on_zero_stock")]
    [InlineData("work_orders", /*lang=json,strict*/ """{ "auto_invoice": false, "auto_email": true }""", null)]
    public void ScalarRules_AcceptAndRejectTheLaravelValues(string group, string body, string? invalidField)
    {
        var check = PreferenceChecker.Check(group, Json(body));

        if (invalidField is null)
        {
            Assert.True(check.IsValid, string.Join(';', check.Errors.Keys));
        }
        else
        {
            Assert.Equal([invalidField], check.Errors.Keys);
        }
    }

    [Fact]
    public void Numbers_KeepTheirSubmittedForm()
    {
        var check = PreferenceChecker.Check("banking", Json(/*lang=json,strict*/ """{ "reconciliation": { "auto_match_tolerance_amount": "1.5", "max_fee_deduction_amount": 10000, "allow_partial_reconciliation": "0" } }"""));

        var reconciliation = check.Values["reconciliation"];
        Assert.True(check.IsValid);
        Assert.Equal("1.5", reconciliation.GetProperty("auto_match_tolerance_amount").GetString());
        Assert.Equal(10000, reconciliation.GetProperty("max_fee_deduction_amount").GetInt32());
        Assert.Equal("0", reconciliation.GetProperty("allow_partial_reconciliation").GetString());
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "reconciliation": { "auto_match_tolerance_amount": 101 } }""", "reconciliation.auto_match_tolerance_amount")]
    [InlineData(/*lang=json,strict*/ """{ "reconciliation": { "max_fee_deduction_amount": -1 } }""", "reconciliation.max_fee_deduction_amount")]
    [InlineData(/*lang=json,strict*/ """{ "reconciliation": { "auto_match_tolerance_amount": "abc" } }""", "reconciliation.auto_match_tolerance_amount")]
    [InlineData(/*lang=json,strict*/ """{ "reconciliation": "text" }""", "reconciliation")]
    [InlineData(/*lang=json,strict*/ """{ "ledger_defaults": { "tax_account_code": "bad code!" } }""", "ledger_defaults.tax_account_code")]
    [InlineData(/*lang=json,strict*/ """{ "ledger_defaults": { "auto_categorize_standard_codes": "x" } }""", "ledger_defaults.auto_categorize_standard_codes")]
    public void BankingRules_RejectInvalidOptions(string body, string field) =>
        Assert.Equal([field], PreferenceChecker.Check("banking", Json(body)).Errors.Keys);

    [Fact]
    public void BankingLedgerDefaults_AcceptEveryAccountCode()
    {
        var check = PreferenceChecker.Check("banking", Json(/*lang=json,strict*/ """{ "ledger_defaults": { "tax_account_code": "2200", "payroll_account_code": "2210", "bank_charges_account_code": "6900", "riba_unpaid_fee_account_code": "6901", "internal_transfer_account_code": "1090", "generic_expense_account_code": "6999", "interest_income_account_code": "7000", "interest_expense_account_code": "6800", "fx_unrealised_gain_account_code": "7100", "fx_unrealised_loss_account_code": "6810", "cash_difference_account_code": "6990", "auto_categorize_standard_codes": true } }"""));

        Assert.True(check.IsValid);
        Assert.Equal(12, check.Values["ledger_defaults"].EnumerateObject().Count());
    }

    [Fact]
    public void AccountingAccounts_AcceptEveryCode_AndRejectBadOnes()
    {
        var valid = PreferenceChecker.Check("accounting", Json(/*lang=json,strict*/ """{ "accounts": { "receivables_account_code": "1100", "payables_account_code": "2000", "revenue_account_code": "3000", "output_vat_account_code": "2200", "cost_account_code": "4000", "input_vat_account_code": "1170", "bank_account_code": "1020", "rounding_account_code": "6950", "cash_discount_account_code": "3800" } }"""));
        var invalid = PreferenceChecker.Check("accounting", Json(/*lang=json,strict*/ """{ "accounts": { "bank_account_code": "this-code-is-way-too-long-for-it" } }"""));

        Assert.True(valid.IsValid);
        Assert.Equal(9, valid.Values["accounts"].EnumerateObject().Count());
        Assert.Equal(["accounts.bank_account_code"], invalid.Errors.Keys);
    }

    [Fact]
    public void BankAccounts_NeedAnIbanKeyAndAnAccountCodeValue()
    {
        var valid = PreferenceChecker.Check("accounting", Json(/*lang=json,strict*/ """{ "bank_accounts": { "ch93 0076 2011 6238 5295 7": "1021", "DE89370400440532013000": null } }"""));
        var badKey = PreferenceChecker.Check("accounting", Json(/*lang=json,strict*/ """{ "bank_accounts": { "nope": "1021" } }"""));
        var badValue = PreferenceChecker.Check("accounting", Json(/*lang=json,strict*/ """{ "bank_accounts": { "CH9300762011623852957": "bad value!" } }"""));
        var notAnObject = PreferenceChecker.Check("accounting", Json(/*lang=json,strict*/ """{ "bank_accounts": [1] }"""));

        Assert.True(valid.IsValid);
        Assert.Equal(2, valid.Values["bank_accounts"].EnumerateObject().Count());
        Assert.Equal(["bank_accounts"], badKey.Errors.Keys);
        Assert.Equal("The key nope is not a valid IBAN.", badKey.Errors["bank_accounts"].Single());
        Assert.Equal(["bank_accounts.CH9300762011623852957"], badValue.Errors.Keys);
        Assert.Equal(["bank_accounts"], notAnObject.Errors.Keys);
    }

    [Fact]
    public void Fiscal_RequiresTheFundAndWithholdingKeysWhenTheObjectIsPresent()
    {
        var empty = PreferenceChecker.Check("fiscal", Json(/*lang=json,strict*/ """{ "default_fund": {}, "default_withholding": {} }"""));
        var nulls = PreferenceChecker.Check("fiscal", Json(/*lang=json,strict*/ """{ "default_fund": null, "default_withholding": null }"""));
        var valid = PreferenceChecker.Check("fiscal", Json(/*lang=json,strict*/ """{ "regime_fiscale": "RF19", "default_fund": { "type": "TC22", "percent": 4, "vat_rate": 22, "natura": "N2.2", "withholding_applies": false }, "default_withholding": { "type": "RT01", "reason": "A", "rate": 20, "taxable_percent": 100, "includes_fund": true }, "stamp_duty_charge_mode": "customer", "enasarco_enabled": false }"""));

        Assert.Equal(["default_fund.percent", "default_fund.type", "default_withholding.rate", "default_withholding.reason", "default_withholding.type"], empty.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.True(nulls.IsValid);
        Assert.Equal(JsonValueKind.Null, nulls.Values["default_fund"].ValueKind);
        Assert.True(valid.IsValid);
        Assert.Equal(5, valid.Values.Count);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "default_fund": { "type": "TC99", "percent": 4 } }""", "default_fund.type")]
    [InlineData(/*lang=json,strict*/ """{ "default_fund": { "type": "TC01", "percent": 101 } }""", "default_fund.percent")]
    [InlineData(/*lang=json,strict*/ """{ "default_fund": { "type": "TC01", "percent": 4, "natura": "N9" } }""", "default_fund.natura")]
    [InlineData(/*lang=json,strict*/ """{ "default_withholding": { "type": "RT09", "reason": "A", "rate": 20 } }""", "default_withholding.type")]
    [InlineData(/*lang=json,strict*/ """{ "default_withholding": { "type": "RT01", "reason": "ZZ", "rate": 20 } }""", "default_withholding.reason")]
    [InlineData(/*lang=json,strict*/ """{ "stamp_duty_charge_mode": "both" }""", "stamp_duty_charge_mode")]
    [InlineData(/*lang=json,strict*/ """{ "regime_fiscale": "RF03" }""", "regime_fiscale")]
    [InlineData(/*lang=json,strict*/ """{ "default_fund": "x" }""", "default_fund")]
    public void Fiscal_RejectsInvalidOptions(string body, string field) =>
        Assert.Equal([field], PreferenceChecker.Check("fiscal", Json(body)).Errors.Keys);

    [Fact]
    public void Labels_ValidateThePresetsOneByOne()
    {
        const string Preset = /*lang=json,strict*/ """{ "name": "A4 3x8", "page_width_mm": 210, "page_height_mm": 297, "margin_top_mm": 10, "margin_right_mm": 5, "margin_bottom_mm": 10, "margin_left_mm": 5, "rows": 8, "cols": 3, "label_width_mm": 66, "label_height_mm": 33, "gap_x_mm": 2, "gap_y_mm": 0, "defaults": { "show_name": true, "show_sku": false, "show_price": true, "price_includes_tax": true, "show_barcode": true, "barcode_type": "ean13", "font_size_pt": 10 }, "ignored": 1 }""";

        var valid = PreferenceChecker.Check("labels", Json($$"""{ "default_preset": "A4", "custom_presets": [{{Preset}}] }"""));
        var invalid = PreferenceChecker.Check("labels", Json(/*lang=json,strict*/ """{ "custom_presets": [{ "name": "", "rows": 0, "cols": 51, "defaults": { "barcode_type": "pdf417", "font_size_pt": 3 } }, 5] }"""));
        var tooMany = PreferenceChecker.Check("labels", Json($$"""{ "custom_presets": [{{string.Join(',', Enumerable.Repeat(Preset, 21))}}] }"""));
        var notAList = PreferenceChecker.Check("labels", Json(/*lang=json,strict*/ """{ "custom_presets": {} }"""));

        Assert.True(valid.IsValid, string.Join(';', valid.Errors.Keys));
        var stored = valid.Values["custom_presets"][0];
        Assert.False(stored.TryGetProperty("ignored", out _));
        Assert.Equal(66, stored.GetProperty("label_width_mm").GetInt32());
        Assert.Contains("custom_presets.0.name", invalid.Errors.Keys);
        Assert.Contains("custom_presets.0.rows", invalid.Errors.Keys);
        Assert.Contains("custom_presets.0.cols", invalid.Errors.Keys);
        Assert.Contains("custom_presets.0.page_width_mm", invalid.Errors.Keys);
        Assert.Contains("custom_presets.0.defaults.barcode_type", invalid.Errors.Keys);
        Assert.Contains("custom_presets.0.defaults.font_size_pt", invalid.Errors.Keys);
        Assert.Contains("custom_presets.1", invalid.Errors.Keys);
        Assert.Equal(["custom_presets"], tooMany.Errors.Keys);
        Assert.Equal(["custom_presets"], notAList.Errors.Keys);
    }

    [Fact]
    public void ErrorMessages_NameTheOptionLikeLaravelDoes()
    {
        var check = PreferenceChecker.Check("invoice", Json(/*lang=json,strict*/ """{ "footer_text": 5, "reminder_max_level": 9, "reminder_interval_days": 1.5, "default_payment_term_id": "x" }"""));

        Assert.Equal("The footer text field must be a string.", check.Errors["footer_text"].Single());
        Assert.Equal("The reminder max level field must be between 1 and 3.", check.Errors["reminder_max_level"].Single());
        Assert.Equal("The reminder interval days field must be an integer.", check.Errors["reminder_interval_days"].Single());
        Assert.Equal("The default payment term id field format is invalid.", check.Errors["default_payment_term_id"].Single());
        var long2000 = PreferenceChecker.Check("email", Json($$"""{ "signature": "{{new string('s', 2001)}}", "reply_to": "nope" }"""));
        Assert.Equal("The signature field must not be greater than 2000 characters.", long2000.Errors["signature"].Single());
        Assert.Equal("The reply to field must be a valid email address.", long2000.Errors["reply_to"].Single());
        Assert.Equal("The selected credit check mode is invalid.", PreferenceChecker.Check("sales", Json(/*lang=json,strict*/ """{ "credit_check_mode": "x" }""")).Errors["credit_check_mode"].Single());
    }

    [Fact]
    public void Rules_RejectAnUnsupportedKind()
    {
        var rule = new PreferenceRule { Kind = (PreferenceKind)99, Children = new Dictionary<string, PreferenceRule>(StringComparer.Ordinal) { ["x"] = new() { Kind = (PreferenceKind)99 } } };

        Assert.NotNull(PreferenceRules.AsRequired(rule));
        Assert.Throws<ArgumentNullException>(() => PreferenceRules.AsRequired(null!));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
