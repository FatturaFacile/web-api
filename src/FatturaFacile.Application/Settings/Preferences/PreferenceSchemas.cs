// <copyright file="PreferenceSchemas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// The validation rules of every preference group (Laravel "TenantPreferences::rules"). Only the options defined here
/// are validated and kept.
/// </summary>
public static partial class PreferenceSchemas
{
    private const int Days = 365;
    private const int YearsMinimum = 5;
    private const int YearsMaximum = 30;
    private const int VisitorDaysMaximum = 3650;

    private static readonly string[] BarcodeTypes = ["ean13", "code128", "qrcode"];
    private static readonly string[] CreditCheckModes = ["block", "warn", "off"];
    private static readonly string[] StampDutyModes = ["customer", "issuer"];
    private static readonly string[] NaturaCodes =
    [
        "N1", "N2.1", "N2.2", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4", "N5",
        "N6.1", "N6.2", "N6.3", "N6.4", "N6.5", "N6.6", "N6.7", "N6.8", "N6.9", "N7",
    ];

    private static readonly string[] AccountingAccountCodes =
    [
        "receivables_account_code", "payables_account_code", "revenue_account_code", "output_vat_account_code",
        "cost_account_code", "input_vat_account_code", "bank_account_code", "rounding_account_code", "cash_discount_account_code",
    ];

    private static readonly string[] LedgerAccountCodes =
    [
        "tax_account_code", "payroll_account_code", "bank_charges_account_code", "riba_unpaid_fee_account_code",
        "internal_transfer_account_code", "generic_expense_account_code", "interest_income_account_code",
        "interest_expense_account_code", "fx_unrealised_gain_account_code", "fx_unrealised_loss_account_code",
        "cash_difference_account_code", "fx_realised_gain_account_code", "fx_realised_loss_account_code",
        "sdd_receivables_account_code",
        "f24_vat_payable_account_code", "f24_withholding_payable_account_code", "f24_income_tax_payable_account_code",
        "f24_social_security_payable_account_code", "f24_local_tax_payable_account_code", "f24_interest_expense_account_code",
        "f24_penalty_expense_account_code", "f24_tax_credit_account_code",
    ];

    private static readonly string[] FundTypes = [.. Enumerable.Range(1, 22).Select(n => "TC" + n.ToString("00", System.Globalization.CultureInfo.InvariantCulture))];
    private static readonly string[] WithholdingTypes = ["RT01", "RT02", "RT03", "RT04", "RT05", "RT06"];

    private static readonly string[] WithholdingReasons =
    [
        "A", "B", "C", "D", "E", "G", "H", "I", "J", "K", "L", "L1", "M", "M1", "M2", "N", "O", "O1",
        "P", "Q", "R", "S", "T", "U", "V", "V1", "V2", "W", "X", "Y", "ZO",
    ];

    [GeneratedRegex(@"^[A-Z]{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    [GeneratedRegex(@"^[A-Za-z0-9.\-]{1,20}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AccountCodePattern { get; }

    [GeneratedRegex(@"^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IbanPattern { get; }

    /// <summary>
    /// Gets the rules of a group.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <returns>The object rule of the group, or <see langword="null"/> for an unknown group.</returns>
    public static PreferenceRule? ForGroup(string? group) => group switch
    {
        "invoice" => Obj(
            ("default_payment_term_id", PreferenceRules.Uuid()),
            ("footer_text", PreferenceRules.Text(1000)),
            ("reminder_grace_days", PreferenceRules.Whole(0, Days)),
            ("reminder_interval_days", PreferenceRules.Whole(1, Days)),
            ("reminder_max_level", PreferenceRules.Whole(1, 3))),
        "email" => Obj(
            ("sender_name", PreferenceRules.Text(100)),
            ("reply_to", PreferenceRules.Email(255)),
            ("bcc", PreferenceRules.Email(255)),
            ("signature", PreferenceRules.Text(2000))),
        "sdi" => Obj(("send_enabled", PreferenceRules.Boolean())),
        "company" => Obj(
            ("street", PreferenceRules.Text(70)),
            ("house_number", PreferenceRules.Text(16)),
            ("postal_code", PreferenceRules.Text(16)),
            ("city", PreferenceRules.Text(35)),
            ("country", PreferenceRules.Matching(CountryPattern)),
            ("address_line_1", PreferenceRules.Text(70)),
            ("address_line_2", PreferenceRules.Text(70)),
            ("timezone", PreferenceRules.Timezone())),
        "labels" => Labels(),
        "accounting" => Accounting(),
        "banking" => Banking(),
        "inventory" => Obj(
            ("auto_deactivate_on_zero_stock", PreferenceRules.Boolean()),
            ("sync_deactivation_to_ecommerce", PreferenceRules.Boolean())),
        "time_tracking" => Obj(("retention_years", PreferenceRules.Whole(YearsMinimum, YearsMaximum))),
        "visitors" => Obj(("retention_days", PreferenceRules.Whole(1, VisitorDaysMaximum))),
        "sales" => Obj(
            ("credit_check_mode", PreferenceRules.OneOf(CreditCheckModes)),
            ("credit_block_overdue_days", PreferenceRules.Whole(1, VisitorDaysMaximum))),
        "work_orders" => Obj(
            ("auto_invoice", PreferenceRules.Boolean()),
            ("auto_email", PreferenceRules.Boolean())),
        "fiscal" => Fiscal(),
        _ => null,
    };

    private static PreferenceRule Obj(params (string Name, PreferenceRule Rule)[] children) =>
        PreferenceRules.Section(children.ToDictionary(c => c.Name, c => c.Rule, StringComparer.Ordinal));

    private static PreferenceRule AccountCode() => PreferenceRules.Matching(AccountCodePattern);

    private static PreferenceRule AccountCodes(IEnumerable<string> names) =>
        PreferenceRules.Section(names.ToDictionary(name => name, _ => AccountCode(), StringComparer.Ordinal));

    private static PreferenceRule Required(PreferenceRule rule) => PreferenceRules.AsRequired(rule);

    private static PreferenceRule Accounting()
    {
        var accounts = AccountCodes(AccountingAccountCodes);
        var bankAccounts = PreferenceRules.MapOf(AccountCode(), IbanKeyError);
        return Obj(("accounts", accounts), ("bank_accounts", bankAccounts));
    }

    private static string? IbanKeyError(string iban) =>
        IbanPattern.IsMatch(IbanChecks.Normalize(iban)) ? null : "The key " + iban + " is not a valid IBAN.";

    private static PreferenceRule Banking()
    {
        var reconciliation = Obj(
            ("auto_match_tolerance_amount", PreferenceRules.Number(0, 100)),
            ("max_fee_deduction_amount", PreferenceRules.Number(0, 10000)),
            ("allow_partial_reconciliation", PreferenceRules.Boolean()),
            ("fx_tolerance_percent", PreferenceRules.Number(0, 100)),
            ("name_similarity", PreferenceRules.Number(0, 1)),
            ("min_confidence", PreferenceRules.Number(0, 100)),
            ("auto_apply_confidence", PreferenceRules.Number(0, 100)));
        var ledger = new Dictionary<string, PreferenceRule>(StringComparer.Ordinal);
        foreach (var name in LedgerAccountCodes)
        {
            ledger[name] = AccountCode();
        }

        ledger["auto_categorize_standard_codes"] = PreferenceRules.Boolean();
        return Obj(("reconciliation", reconciliation), ("ledger_defaults", PreferenceRules.Section(ledger)));
    }

    private static PreferenceRule Fiscal() => Obj(
        ("regime_fiscale", PreferenceRules.OneOf(TaxRegimes.All)),
        (
            "default_fund",
            Obj(
                ("type", Required(PreferenceRules.OneOf(FundTypes))),
                ("percent", Required(PreferenceRules.Number(0, 100))),
                ("vat_rate", PreferenceRules.Number(0, 100)),
                ("natura", PreferenceRules.OneOf(NaturaCodes)),
                ("withholding_applies", PreferenceRules.Boolean()))),
        (
            "default_withholding",
            Obj(
                ("type", Required(PreferenceRules.OneOf(WithholdingTypes))),
                ("reason", Required(PreferenceRules.OneOf(WithholdingReasons))),
                ("rate", Required(PreferenceRules.Number(0, 100))),
                ("taxable_percent", PreferenceRules.Number(0, 100)),
                ("includes_fund", PreferenceRules.Boolean()))),
        ("stamp_duty_charge_mode", PreferenceRules.OneOf(StampDutyModes)),
        ("enasarco_enabled", PreferenceRules.Boolean()));

    private static PreferenceRule Labels()
    {
        var preset = new Dictionary<string, PreferenceRule>(StringComparer.Ordinal)
        {
            ["name"] = Required(PreferenceRules.Text(100)),
            ["page_width_mm"] = Required(PreferenceRules.Number(10, 1000)),
            ["page_height_mm"] = Required(PreferenceRules.Number(10, 1500)),
            ["margin_top_mm"] = Required(PreferenceRules.Number(0, 100)),
            ["margin_right_mm"] = Required(PreferenceRules.Number(0, 100)),
            ["margin_bottom_mm"] = Required(PreferenceRules.Number(0, 100)),
            ["margin_left_mm"] = Required(PreferenceRules.Number(0, 100)),
            ["rows"] = Required(PreferenceRules.Whole(1, 100)),
            ["cols"] = Required(PreferenceRules.Whole(1, 50)),
            ["label_width_mm"] = Required(PreferenceRules.Number(5, 500)),
            ["label_height_mm"] = Required(PreferenceRules.Number(5, 500)),
            ["gap_x_mm"] = Required(PreferenceRules.Number(0, 50)),
            ["gap_y_mm"] = Required(PreferenceRules.Number(0, 50)),
            ["defaults"] = Obj(
                ("show_name", PreferenceRules.Boolean()),
                ("show_sku", PreferenceRules.Boolean()),
                ("show_price", PreferenceRules.Boolean()),
                ("price_includes_tax", PreferenceRules.Boolean()),
                ("show_barcode", PreferenceRules.Boolean()),
                ("barcode_type", PreferenceRules.OneOf(BarcodeTypes)),
                ("font_size_pt", PreferenceRules.Number(4, 48))),
        };

        return Obj(
            ("default_preset", PreferenceRules.Text(50)),
            ("custom_presets", PreferenceRules.ListOf(PreferenceRules.Section(preset), 20)));
    }
}
