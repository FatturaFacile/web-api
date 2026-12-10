// <copyright file="PromotionRuleReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// Reads the keys of the rules of a promotion; a key that is missing, null or of the wrong shape reads as its default.
/// </summary>
public sealed class PromotionRuleReader
{
    private readonly JsonElement _rules;

    /// <summary>
    /// Initializes a new instance of the <see cref="PromotionRuleReader"/> class.
    /// </summary>
    /// <param name="json">The rules as stored: a JSON object.</param>
    public PromotionRuleReader(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        try
        {
            using var document = JsonDocument.Parse(json);
            _rules = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            _rules = default;
        }
    }

    /// <summary>
    /// Reads an identifier.
    /// </summary>
    /// <param name="name">The key.</param>
    /// <returns>The identifier, or <see langword="null"/>.</returns>
    public Guid? ReadGuid(string name) =>
        TryGet(name, out var value) ? ToGuid(value) : null;

    /// <summary>
    /// Reads a list of identifiers.
    /// </summary>
    /// <param name="name">The key.</param>
    /// <returns>The identifiers; empty when the key is not a list.</returns>
    public IReadOnlyList<Guid> ReadGuids(string name)
    {
        var ids = new List<Guid>();
        if (TryGet(name, out var value) && value.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < value.GetArrayLength(); index++)
            {
                if (ToGuid(value[index]) is { } id)
                {
                    ids.Add(id);
                }
            }
        }

        return ids;
    }

    /// <summary>
    /// Reads a number.
    /// </summary>
    /// <param name="name">The key.</param>
    /// <param name="fallback">The value of a missing key.</param>
    /// <returns>The number.</returns>
    public decimal ReadDecimal(string name, decimal fallback = 0m) =>
        TryGet(name, out var value) && TryNumber(value, out var number) ? number : fallback;

    /// <summary>
    /// Reads a whole number (the fraction is dropped, as PHP does).
    /// </summary>
    /// <param name="name">The key.</param>
    /// <returns>The number, zero when missing.</returns>
    public int ReadInt(string name) => (int)Math.Truncate(ReadDecimal(name));

    /// <summary>
    /// Reads a text.
    /// </summary>
    /// <param name="name">The key.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public string? ReadText(string name) =>
        TryGet(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    /// <summary>
    /// Reads the tiers of a cart value promotion.
    /// </summary>
    /// <returns>The (minimum amount, discount percent) pairs.</returns>
    public IReadOnlyList<(decimal MinAmount, decimal DiscountPercent)> ReadTiers()
    {
        var tiers = new List<(decimal, decimal)>();
        if (!TryGet("tiers", out var value) || value.ValueKind != JsonValueKind.Array)
        {
            return tiers;
        }

        for (var index = 0; index < value.GetArrayLength(); index++)
        {
            var tier = value[index];
            if (tier.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var min = tier.TryGetProperty("min_amount", out var minValue) && TryNumber(minValue, out var m) ? m : 0m;
            if (tier.TryGetProperty("discount_percent", out var percentValue) && TryNumber(percentValue, out var percent))
            {
                tiers.Add((min, percent));
            }
        }

        return tiers;
    }

    private static Guid? ToGuid(JsonElement value) =>
        value.ValueKind == JsonValueKind.String && Guid.TryParse(value.GetString(), out var id) ? id : null;

    private static bool TryNumber(JsonElement value, out decimal number)
    {
        number = 0m;
        return value.ValueKind == JsonValueKind.Number
            ? value.TryGetDecimal(out number)
            : value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out number);
    }

    private bool TryGet(string name, out JsonElement value)
    {
        value = default;
        return _rules.ValueKind == JsonValueKind.Object && _rules.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null;
    }
}
