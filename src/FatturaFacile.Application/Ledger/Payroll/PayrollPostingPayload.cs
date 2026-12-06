// <copyright file="PayrollPostingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// What a closed payroll run tells the ledger (the payload of Laravel "PayrollLedgerPosting"): the period, the payout, the amount of
/// every wage type code, the kind of every code and the number of payslips.
/// </summary>
/// <param name="Year">The payroll year, if the payload states it.</param>
/// <param name="Month">The payroll month, if the payload states it.</param>
/// <param name="PayoutAmount">The total paid out to the employees.</param>
/// <param name="AmountsByCode">The amount of every wage type code.</param>
/// <param name="Kinds">The kind of every wage type code.</param>
/// <param name="PayslipCount">The number of payslips of the run.</param>
public sealed record PayrollPostingPayload(
    int? Year,
    int? Month,
    decimal PayoutAmount,
    IReadOnlyList<KeyValuePair<string, decimal>> AmountsByCode,
    IReadOnlyDictionary<string, string> Kinds,
    int PayslipCount)
{
    /// <summary>
    /// Reads a stored payload.
    /// </summary>
    /// <param name="json">The JSON the payload was stored as.</param>
    /// <returns>The payload; one that is not an object reads as empty.</returns>
    public static PayrollPostingPayload Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Empty();
        }

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            return Empty();
        }

        var payout = root.TryGetProperty("totals", out var totals) && totals.ValueKind == JsonValueKind.Object && totals.TryGetProperty("payout_amount", out var p)
            ? Number(p)
            : 0m;
        var amounts = new List<KeyValuePair<string, decimal>>();
        if (root.TryGetProperty("amounts_by_code", out var byCode) && byCode.ValueKind == JsonValueKind.Object)
        {
            using var enumerator = byCode.EnumerateObject();
            foreach (var property in enumerator)
            {
                amounts.Add(new KeyValuePair<string, decimal>(property.Name, Number(property.Value)));
            }
        }

        var kinds = new Dictionary<string, string>(StringComparer.Ordinal);
        if (root.TryGetProperty("kinds", out var kindsElement) && kindsElement.ValueKind == JsonValueKind.Object)
        {
            using var enumerator = kindsElement.EnumerateObject();
            foreach (var property in enumerator)
            {
                if (property.Value.ValueKind == JsonValueKind.String)
                {
                    kinds[property.Name] = property.Value.GetString()!;
                }
            }
        }

        return new PayrollPostingPayload(Integer(root, "year"), Integer(root, "month"), payout, amounts, kinds, Integer(root, "payslip_count") ?? 0);
    }

    private static PayrollPostingPayload Empty() => new(Year: null, Month: null, PayoutAmount: 0m, [], new Dictionary<string, string>(StringComparer.Ordinal), PayslipCount: 0);

    private static int? Integer(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : default(int?);

    private static decimal Number(JsonElement element) => element.ValueKind == JsonValueKind.Number ? element.GetDecimal() : TextNumber(element);

    private static decimal TextNumber(JsonElement element) =>
        element.ValueKind == JsonValueKind.String && decimal.TryParse(element.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : 0m;
}
