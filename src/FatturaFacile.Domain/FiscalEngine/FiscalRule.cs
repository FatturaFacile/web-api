// <copyright file="FiscalRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalEngine;

/// <summary>
/// One effective-dated fiscal rule (table "fiscal_rules"): the value a rule type and code has in a country between two dates.
/// Rows without a company are the shared statutory values; a company may add its own rows.
/// </summary>
/// <param name="country">The ISO 3166-1 alpha-2 country code.</param>
/// <param name="ruleType">The kind of rule (see <see cref="FiscalRuleTypes"/>).</param>
/// <param name="code">The code of the rule inside its kind.</param>
public sealed class FiscalRule(string country, string ruleType, string code) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>The length of a country code.</summary>
    public const int CountryLength = 2;

    /// <summary>The maximum length of the kind.</summary>
    public const int RuleTypeMaxLength = 40;

    /// <summary>The maximum length of the code.</summary>
    public const int CodeMaxLength = 60;

    /// <summary>The maximum length of the legal reference.</summary>
    public const int LegalReferenceMaxLength = 190;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the country code, in upper case.</summary>
    public string Country { get; } = CatalogText.Required(country, CountryLength, nameof(country)).ToUpperInvariant();

    /// <summary>Gets the kind of rule.</summary>
    public string RuleType { get; } = FiscalRuleTypes.All.Contains(ruleType, StringComparer.Ordinal)
        ? ruleType
        : throw new ArgumentOutOfRangeException(nameof(ruleType), ruleType, "The rule type is not valid.");

    /// <summary>Gets the code of the rule.</summary>
    public string Code { get; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>Gets the numeric value, with up to six decimals.</summary>
    public decimal? ValueDecimal { get; private set; }

    /// <summary>Gets the structured value as JSON text.</summary>
    public string? ValueJson { get; private set; }

    /// <summary>Gets the first day the rule applies.</summary>
    public DateOnly ValidFrom { get; private set; }

    /// <summary>Gets the last day the rule applies, or <see langword="null"/> while it is open-ended.</summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>Gets a value indicating whether the rule is used.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Gets the legal source of the figure.</summary>
    public string? LegalReference { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the value of the rule.</summary>
    /// <param name="valueDecimal">The numeric value.</param>
    /// <param name="valueJson">The structured value as JSON text.</param>
    public void SetValue(decimal? valueDecimal, string? valueJson)
    {
        ValueDecimal = valueDecimal;
        ValueJson = valueJson;
    }

    /// <summary>Sets the validity period.</summary>
    /// <param name="validFrom">The first day.</param>
    /// <param name="validTo">The last day, or <see langword="null"/>.</param>
    /// <param name="isActive">Whether the rule is used.</param>
    /// <exception cref="ArgumentOutOfRangeException">The period ends before it starts.</exception>
    public void SetPeriod(DateOnly validFrom, DateOnly? validTo, bool isActive)
    {
        if (validTo < validFrom)
        {
            throw new ArgumentOutOfRangeException(nameof(validTo), validTo, "The period cannot end before it starts.");
        }

        ValidFrom = validFrom;
        ValidTo = validTo;
        IsActive = isActive;
    }

    /// <summary>Sets the legal reference and the notes.</summary>
    /// <param name="legalReference">The legal source.</param>
    /// <param name="notes">The notes.</param>
    public void Annotate(string? legalReference, string? notes)
    {
        LegalReference = CatalogText.Optional(legalReference, LegalReferenceMaxLength, nameof(legalReference));
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
