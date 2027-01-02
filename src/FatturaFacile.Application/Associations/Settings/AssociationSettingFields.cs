// <copyright file="AssociationSettingFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>The settings a company may change: how each value is checked and stored.</summary>
public static class AssociationSettingFields
{
    private static readonly string[] ReceiptKinds = ["simple", "full"];

    private static readonly Dictionary<string, Func<AssociationSetting, JsonElement, bool>> Writers = new(StringComparer.Ordinal)
    {
        ["card_prefix"] = (s, v) => Set(v.ValueKind == JsonValueKind.Null ? string.Empty : Text(v, 20), x => s.CardPrefix = x),
        ["card_padding"] = (s, v) => SetNumber(Number(v, 1, 12), x => s.CardPadding = x),
        ["receipt_prefix"] = (s, v) => Set(Text(v, 20), x => s.ReceiptPrefix = x),
        ["default_receipt_kind"] = (s, v) => Set(Text(v, 20) is { } kind && ReceiptKinds.Contains(kind, StringComparer.Ordinal) ? kind : null, x => s.DefaultReceiptKind = x),
        ["fee_reminder_days"] = (s, v) => Set(Days(v), x => s.FeeReminderDaysJson = x),
        ["renewal_reminder_days"] = (s, v) => Set(Days(v), x => s.RenewalReminderDaysJson = x),
        ["certificate_alert_days"] = (s, v) => SetNumber(Number(v, 1, 365), x => s.CertificateAlertDays = x),
        ["presence_max_hours"] = (s, v) => SetNumber(Number(v, 1, 72), x => s.PresenceMaxHours = x),
        ["ledger_enabled"] = (s, v) => SetFlag(Flag(v), x => s.LedgerEnabled = x),
        ["default_revenue_account_id"] = (s, v) => SetId(v, x => s.DefaultRevenueAccountId = x),
        ["max_proxies_per_holder"] = (s, v) =>
        {
            var empty = IsEmpty(v);
            var number = empty ? null : Number(v, 1, 100);
            s.MaxProxiesPerHolder = number;
            return empty || number is not null;
        },
        ["reimbursement_account_id"] = (s, v) => SetId(v, x => s.ReimbursementAccountId = x),
        ["shift_alert_days"] = (s, v) => SetNumber(Number(v, 0, 60), x => s.ShiftAlertDays = x),
        ["volunteer_expiry_alert_days"] = (s, v) => SetNumber(Number(v, 1, 365), x => s.VolunteerExpiryAlertDays = x),
        ["donation_receipt_prefix"] = (s, v) => Set(Text(v, 20), x => s.DonationReceiptPrefix = x),
        ["donation_revenue_account_id"] = (s, v) => SetId(v, x => s.DonationRevenueAccountId = x),
        ["five_per_mille_revenue_account_id"] = (s, v) => SetId(v, x => s.FivePerMilleRevenueAccountId = x),
        ["lex398_enabled"] = (s, v) => SetFlag(Flag(v), x => s.Lex398Enabled = x),
        ["lex398_since"] = (s, v) =>
        {
            var empty = IsEmpty(v);
            DateOnly? day = null;
            if (v.ValueKind == JsonValueKind.String && DateOnly.TryParseExact(v.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                day = parsed;
            }

            s.Lex398Since = day;
            return empty || day is not null;
        },
    };

    /// <summary>Gets the settings that name a ledger account.</summary>
    public static IReadOnlyList<string> Accounts { get; } =
        ["default_revenue_account_id", "reimbursement_account_id", "donation_revenue_account_id", "five_per_mille_revenue_account_id"];

    /// <summary>Gets the names that may be changed.</summary>
    public static IEnumerable<string> Names => Writers.Keys;

    /// <summary>Applies one value.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="name">A name of <see cref="Names"/>.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="false"/> when the value is not acceptable.</returns>
    public static bool TryApply(AssociationSetting settings, string name, JsonElement value) => Writers[name](settings, value);

    private static bool IsEmpty(JsonElement value) =>
        value.ValueKind == JsonValueKind.Null || (value.ValueKind == JsonValueKind.String && string.IsNullOrEmpty(value.GetString()));

    private static bool Set(string? value, Action<string> assign)
    {
        if (value is null)
        {
            return false;
        }

        assign(value);
        return true;
    }

    private static bool SetNumber(int? value, Action<int> assign)
    {
        if (value is not { } number)
        {
            return false;
        }

        assign(number);
        return true;
    }

    private static bool SetFlag(bool? value, Action<bool> assign)
    {
        if (value is not { } flag)
        {
            return false;
        }

        assign(flag);
        return true;
    }

    private static bool SetId(JsonElement value, Action<Guid?> assign)
    {
        if (IsEmpty(value))
        {
            assign(null);
            return true;
        }

        if (value.ValueKind != JsonValueKind.String || !Guid.TryParse(value.GetString(), out var id))
        {
            return false;
        }

        assign(id);
        return true;
    }

    private static string? Text(JsonElement value, int maximum) =>
        value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text && text.Length <= maximum ? text : null;

    private static int? Number(JsonElement value, int minimum, int maximum)
    {
        var text = value.ValueKind is JsonValueKind.Number or JsonValueKind.String ? value.ToString() : null;
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number >= minimum && number <= maximum
            ? number
            : null;
    }

    private static bool? Flag(JsonElement value) =>
        value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean() : null;

    private static string? Days(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Array || value.GetArrayLength() > 10)
        {
            return null;
        }

        var days = new List<int>();
        for (var index = 0; index < value.GetArrayLength(); index++)
        {
            if (Number(value[index], 0, 365) is not { } day)
            {
                return null;
            }

            days.Add(day);
        }

        return JsonSerializer.Serialize(days);
    }
}
