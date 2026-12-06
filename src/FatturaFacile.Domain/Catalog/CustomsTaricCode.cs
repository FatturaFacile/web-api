// <copyright file="CustomsTaricCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A customs tariff code (table "customs_taric_codes"): reference data shared by every tenant, with localized
/// descriptions, duty rates and measures.
/// </summary>
public sealed class CustomsTaricCode : BaseEnterpriseEntity
{
    /// <summary>
    /// The maximum length of the supplementary unit.
    /// </summary>
    public const int SupplementaryUnitMaxLength = 255;

    /// <summary>
    /// The maximum length of the specific duty unit.
    /// </summary>
    public const int DutyUnitMaxLength = 20;

    /// <summary>
    /// The largest duty rate, in percent.
    /// </summary>
    public const decimal MaxDutyRatePercent = 1000m;

    /// <summary>
    /// The code of an invalid validity window.
    /// </summary>
    public const string InvalidValidityCode = "taric_invalid_validity";

    /// <summary>
    /// The code of an invalid specific duty.
    /// </summary>
    public const string InvalidDutyCode = "taric_invalid_duty";

    private static readonly JsonSerializerOptions DescriptionJson = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private readonly List<TaricMeasure> _measures = [];

    /// <summary>
    /// The descriptions by locale, stored as a JSON object so that the column can be searched as text.
    /// </summary>
    private string _descriptionJson = "{}";

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomsTaricCode"/> class; the level and the chapter are derived
    /// from the code.
    /// </summary>
    /// <param name="code">The code (6, 8 or 10 digits).</param>
    /// <exception cref="ArgumentException">The code is malformed.</exception>
    public CustomsTaricCode(string code)
    {
        Code = ValidCode(code);
        Level = TaricCodeLevels.ForCode(Code);
        Chapter = Code[..2];
    }

    /// <summary>
    /// Gets the tenant column of the table; always <see langword="null"/>, the table is shared by every tenant.
    /// </summary>
    public Guid? TenantId { get; }

    /// <summary>
    /// Gets the code, unique among all rows.
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// Gets the level (see <see cref="TaricCodeLevels"/>).
    /// </summary>
    public string Level { get; private set; }

    /// <summary>
    /// Gets the two-digit chapter.
    /// </summary>
    public string Chapter { get; private set; }

    /// <summary>
    /// Gets the descriptions by locale.
    /// </summary>
    public IReadOnlyDictionary<string, string> Description =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(_descriptionJson, DescriptionJson) ?? [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the supplementary unit, when any.
    /// </summary>
    public string? SupplementaryUnit { get; private set; }

    /// <summary>
    /// Gets the free notes on the duty rate, when any.
    /// </summary>
    public string? DutyRateNotes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the code is in use.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the first day of validity, when limited.
    /// </summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>
    /// Gets the last day of validity, when limited.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>
    /// Gets the ad valorem duty rate in percent (0 to 1000), when any.
    /// </summary>
    public decimal? DutyRatePercent { get; private set; }

    /// <summary>
    /// Gets the specific duty amount, when any.
    /// </summary>
    public decimal? DutySpecificAmount { get; private set; }

    /// <summary>
    /// Gets the currency of the specific duty, when any.
    /// </summary>
    public string? DutySpecificCurrency { get; private set; }

    /// <summary>
    /// Gets the unit of the specific duty, when any.
    /// </summary>
    public string? DutySpecificUnit { get; private set; }

    /// <summary>
    /// Gets the tariff measures.
    /// </summary>
    public IReadOnlyList<TaricMeasure> Measures => _measures.AsReadOnly();

    /// <summary>
    /// Gets the origin of the row (an import source), when known.
    /// </summary>
    public string? Source { get; private set; }

    /// <summary>
    /// Gets when the row was imported (UTC), when it was.
    /// </summary>
    public DateTime? ImportedAt { get; private set; }

    /// <summary>
    /// Changes the code and derives the level and the chapter from it again.
    /// </summary>
    /// <param name="code">The code (6, 8 or 10 digits).</param>
    /// <exception cref="ArgumentException">The code is malformed.</exception>
    public void Recode(string code)
    {
        Code = ValidCode(code);
        Level = TaricCodeLevels.ForCode(Code);
        Chapter = Code[..2];
    }

    /// <summary>
    /// Overrides the level.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <exception cref="ArgumentOutOfRangeException">The level is not supported.</exception>
    public void SetLevel(string level) =>
        Level = TaricCodeLevels.IsValid(level) ? level : throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown tariff code level.");

    /// <summary>
    /// Overrides the chapter.
    /// </summary>
    /// <param name="chapter">The two-digit chapter.</param>
    /// <exception cref="ArgumentException">The chapter is malformed.</exception>
    public void SetChapter(string chapter) =>
        Chapter = TaricCodeLevels.IsValidChapter(chapter) ? chapter : throw new ArgumentException("A chapter has two digits.", nameof(chapter));

    /// <summary>
    /// Replaces the descriptions; a null text is dropped.
    /// </summary>
    /// <param name="description">The descriptions by locale.</param>
    public void Describe(IReadOnlyDictionary<string, string?> description)
    {
        ArgumentNullException.ThrowIfNull(description);
        var kept = description.Where(pair => pair.Value is not null).ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        _descriptionJson = JsonSerializer.Serialize(kept, DescriptionJson);
    }

    /// <summary>
    /// Sets the supplementary unit.
    /// </summary>
    /// <param name="unit">The unit, or <see langword="null"/>.</param>
    public void SetSupplementaryUnit(string? unit) =>
        SupplementaryUnit = CatalogText.Optional(unit, SupplementaryUnitMaxLength, nameof(unit));

    /// <summary>
    /// Sets the notes on the duty rate.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetDutyRateNotes(string? notes) => DutyRateNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

    /// <summary>
    /// Enables or disables the code.
    /// </summary>
    /// <param name="isActive">The new state.</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    /// <summary>
    /// Sets the validity window; the end cannot precede the start.
    /// </summary>
    /// <param name="validFrom">The first day, or <see langword="null"/>.</param>
    /// <param name="validTo">The last day, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The end precedes the start.</exception>
    public void SetValidity(DateOnly? validFrom, DateOnly? validTo)
    {
        if (validFrom is not null && validTo is not null && validTo < validFrom)
        {
            throw new BusinessRuleViolationException(InvalidValidityCode, "The validity of a tariff code cannot end before it starts.");
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    /// <summary>
    /// Sets the ad valorem duty rate.
    /// </summary>
    /// <param name="percent">The rate in percent (0 to 1000), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is out of range.</exception>
    public void SetDutyRatePercent(decimal? percent)
    {
        if (percent is < 0 or > MaxDutyRatePercent)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), percent, "The duty rate must be between 0 and 1000.");
        }

        DutyRatePercent = percent;
    }

    /// <summary>
    /// Sets the specific duty; an amount needs a three-letter currency.
    /// </summary>
    /// <param name="amount">The amount (not negative), or <see langword="null"/>.</param>
    /// <param name="currency">The ISO 4217 currency, or <see langword="null"/>.</param>
    /// <param name="unit">The unit (at most 20 characters), or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The amount is negative or has no valid currency.</exception>
    public void SetSpecificDuty(decimal? amount, string? currency, string? unit)
    {
        var normalizedCurrency = string.IsNullOrWhiteSpace(currency) ? null : currency.Trim();
        var currencyValid = normalizedCurrency is null || normalizedCurrency.Length == 3;
        var amountValid = amount is null || (amount >= 0 && normalizedCurrency is not null);
        if (!currencyValid || !amountValid)
        {
            throw new BusinessRuleViolationException(InvalidDutyCode, "The specific duty cannot be negative and needs a three-letter ISO code.");
        }

        DutySpecificAmount = amount;
        DutySpecificCurrency = normalizedCurrency;
        DutySpecificUnit = CatalogText.Optional(unit, DutyUnitMaxLength, nameof(unit));
    }

    /// <summary>
    /// Replaces the tariff measures.
    /// </summary>
    /// <param name="measures">The measures.</param>
    public void SetMeasures(IEnumerable<TaricMeasure> measures)
    {
        ArgumentNullException.ThrowIfNull(measures);
        _measures.Clear();
        _measures.AddRange(measures);
    }

    /// <summary>
    /// Records that the row comes from an import.
    /// </summary>
    /// <param name="source">The import source.</param>
    /// <param name="importedAt">The import time (UTC).</param>
    public void MarkImported(string source, DateTime importedAt)
    {
        Source = CatalogText.Required(source, 255, nameof(source));
        ImportedAt = importedAt;
    }

    private static string ValidCode(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        var trimmed = code.Trim();
        return TaricCodeLevels.IsValidCode(trimmed) ? trimmed : throw new ArgumentException("A tariff code has 6, 8 or 10 digits.", nameof(code));
    }
}
