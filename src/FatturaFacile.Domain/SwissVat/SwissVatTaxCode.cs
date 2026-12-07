// <copyright file="SwissVatTaxCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// A Swiss VAT tax code (Laravel "SwissVatTaxCode", table "swiss_vat_tax_codes"): a rate with the box of the VAT form it is
/// reported in. A row without a tenant is a shared code that every tenant sees and none can change.
/// </summary>
/// <param name="code">The code (never changes).</param>
public sealed class SwissVatTaxCode(string code) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 40;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 160;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>
    /// The maximum length of the form box.
    /// </summary>
    public const int AfcBoxMaxLength = 10;

    /// <summary>
    /// The maximum length of the flat rate sector code.
    /// </summary>
    public const int SectorCodeMaxLength = 30;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the rate type.
    /// </summary>
    public string RateType { get; private set; } = "standard";

    /// <summary>
    /// Gets the exemption type.
    /// </summary>
    public string ExemptionType { get; private set; } = "none";

    /// <summary>
    /// Gets the rate in percent.
    /// </summary>
    public decimal RatePercent { get; private set; }

    /// <summary>
    /// Gets the box of the VAT form.
    /// </summary>
    public string AfcBox { get; private set; } = "303";

    /// <summary>
    /// Gets a value indicating whether the code is an acquisition tax code.
    /// </summary>
    public bool IsBezugsteuer { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the input tax of the code is deductible.
    /// </summary>
    public bool IsInputTaxDeductible { get; private set; } = true;

    /// <summary>
    /// Gets the flat rate sector code.
    /// </summary>
    public string? SssSectorCode { get; private set; }

    /// <summary>
    /// Gets the first day the code applies.
    /// </summary>
    public DateOnly EffectiveFrom { get; private set; }

    /// <summary>
    /// Gets the last day the code applies.
    /// </summary>
    public DateOnly? EffectiveTo { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the code can be used.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant, or <see langword="null"/> for a shared code.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Reads the changeable settings as one value.
    /// </summary>
    /// <returns>The settings.</returns>
    public SwissVatTaxCodeValues ToValues() => new(
        Name,
        Description,
        RateType,
        ExemptionType,
        RatePercent,
        AfcBox,
        IsBezugsteuer,
        IsInputTaxDeductible,
        SssSectorCode,
        EffectiveFrom,
        EffectiveTo,
        IsActive);

    /// <summary>
    /// Replaces the changeable settings.
    /// </summary>
    /// <param name="values">The settings.</param>
    /// <exception cref="ArgumentException">A type is not in its vocabulary.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The rate is outside 0 to 100 or the code ends before it starts.</exception>
    public void Revise(SwissVatTaxCodeValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (!SwissVatVocabulary.IsRateType(values.RateType))
        {
            throw new ArgumentException("The rate type is not supported.", nameof(values));
        }

        if (!SwissVatVocabulary.IsExemptionType(values.ExemptionType))
        {
            throw new ArgumentException("The exemption type is not supported.", nameof(values));
        }

        if (values.RatePercent is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(values), values.RatePercent, "The rate must be between 0 and 100.");
        }

        if (values.EffectiveTo is { } end && end < values.EffectiveFrom)
        {
            throw new ArgumentOutOfRangeException(nameof(values), values.EffectiveTo, "The code cannot end before it starts.");
        }

        Name = CatalogText.Required(values.Name, NameMaxLength, nameof(values));
        Description = CatalogText.Optional(values.Description, DescriptionMaxLength, nameof(values));
        RateType = values.RateType;
        ExemptionType = values.ExemptionType;
        RatePercent = Math.Round(values.RatePercent, 2, MidpointRounding.AwayFromZero);
        AfcBox = CatalogText.Required(values.AfcBox, AfcBoxMaxLength, nameof(values));
        IsBezugsteuer = values.IsBezugsteuer;
        IsInputTaxDeductible = values.IsInputTaxDeductible;
        SssSectorCode = CatalogText.Optional(values.SssSectorCode, SectorCodeMaxLength, nameof(values));
        EffectiveFrom = values.EffectiveFrom;
        EffectiveTo = values.EffectiveTo;
        IsActive = values.IsActive;
    }
}
