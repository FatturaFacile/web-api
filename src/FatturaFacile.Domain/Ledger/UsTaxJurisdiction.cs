// <copyright file="UsTaxJurisdiction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A US sales tax jurisdiction of the tenant (table "us_tax_jurisdictions", Laravel "UsTaxJurisdiction"): a state, county, city or
/// special district that levies a sales tax. Its rates are the <see cref="UsTaxRate"/> rows.
/// </summary>
public sealed class UsTaxJurisdiction : BaseEnterpriseEntity, ITenantEntity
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
    /// The maximum length of the county and of the city.
    /// </summary>
    public const int LocatorMaxLength = 80;

    /// <summary>
    /// The maximum length of the ZIP prefix.
    /// </summary>
    public const int ZipPrefixMaxLength = 10;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsTaxJurisdiction"/> class.
    /// </summary>
    /// <param name="code">The code, unique among the live jurisdictions of the tenant.</param>
    /// <param name="name">The name.</param>
    /// <param name="state">The two letter state code.</param>
    /// <param name="level">The level (see <see cref="UsTaxVocabulary.Levels"/>).</param>
    /// <param name="county">The county, required for a county.</param>
    /// <param name="city">The city, required for a city.</param>
    /// <param name="zipPrefix">The ZIP prefix, required for a special district.</param>
    /// <exception cref="ArgumentException">The level is unknown or the field the level needs is blank.</exception>
    public UsTaxJurisdiction(string code, string name, string state, string level, string? county = null, string? city = null, string? zipPrefix = null)
    {
        Level = UsTaxVocabulary.IsLevel(level) ? level : throw new ArgumentException("The level is not supported.", nameof(level));
        State = UsTaxVocabulary.NormalizeState(state);
        Revise(code, name, county, city, zipPrefix, isActive: true);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the two letter state code, upper case.
    /// </summary>
    public string State { get; }

    /// <summary>
    /// Gets the level; it never changes.
    /// </summary>
    public string Level { get; }

    /// <summary>
    /// Gets the county.
    /// </summary>
    public string? County { get; private set; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    public string? City { get; private set; }

    /// <summary>
    /// Gets the ZIP prefix a special district covers.
    /// </summary>
    public string? ZipPrefix { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the jurisdiction is used by the calculation.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the changeable attributes of the jurisdiction.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <param name="county">The county.</param>
    /// <param name="city">The city.</param>
    /// <param name="zipPrefix">The ZIP prefix.</param>
    /// <param name="isActive">Whether the jurisdiction is used by the calculation.</param>
    /// <exception cref="ArgumentException">The field the level needs is blank.</exception>
    public void Revise(string code, string name, string? county, string? city, string? zipPrefix, bool isActive)
    {
        var newCounty = CatalogText.Optional(county, LocatorMaxLength, nameof(county));
        var newCity = CatalogText.Optional(city, LocatorMaxLength, nameof(city));
        var newZip = CatalogText.Optional(zipPrefix, ZipPrefixMaxLength, nameof(zipPrefix));
        var required = UsTaxVocabulary.RequiredLocator(Level);
        if (required is not null && string.IsNullOrEmpty(required switch { "county" => newCounty, "city" => newCity, _ => newZip }))
        {
            throw new ArgumentException("The level needs a county, city or ZIP prefix.", nameof(county));
        }

        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        County = newCounty;
        City = newCity;
        ZipPrefix = newZip;
        IsActive = isActive;
    }

    /// <summary>
    /// Determines whether the jurisdiction applies to a place of the state: a state always, a county or a city when the name
    /// matches (ignoring the case), a special district when the ZIP code starts with its prefix.
    /// </summary>
    /// <param name="county">The county of the sale.</param>
    /// <param name="city">The city of the sale.</param>
    /// <param name="zip">The ZIP code of the sale.</param>
    /// <returns><see langword="true"/> when the jurisdiction levies a tax on the sale.</returns>
    public bool Covers(string? county, string? city, string? zip) => Level switch
    {
        UsTaxVocabulary.LevelState => true,
        UsTaxVocabulary.LevelCounty => SameText(County, county),
        UsTaxVocabulary.LevelCity => SameText(City, city),
        _ => !string.IsNullOrEmpty(zip) && ZipPrefix is not null && zip.StartsWith(ZipPrefix, StringComparison.Ordinal),
    };

    private static bool SameText(string? own, string? other) =>
        own is not null && other is not null && string.Equals(own, other.Trim(), StringComparison.OrdinalIgnoreCase);
}
