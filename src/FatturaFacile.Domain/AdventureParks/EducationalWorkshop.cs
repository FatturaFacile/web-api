// <copyright file="EducationalWorkshop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A workshop of the educational farm. Rows without tenant are the standard catalogue; a company overrides one with its own row
/// of the same code.
/// </summary>
public sealed class EducationalWorkshop : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>Longest name in a language.</summary>
    public const int NameMaxLength = 150;

    /// <summary>Longest description in a language.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="EducationalWorkshop"/> class.
    /// </summary>
    /// <param name="code">The code.</param>
    public EducationalWorkshop(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Code = code;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; }

    /// <summary>Gets or sets the duration.</summary>
    public int DurationMinutes { get; set; }

    /// <summary>Gets or sets the capacity.</summary>
    public int MaxParticipants { get; set; }

    /// <summary>Gets or sets the price per student.</summary>
    public decimal PricePerStudent { get; set; }

    /// <summary>Gets or sets the names by language.</summary>
    public IReadOnlyDictionary<string, string?> NameTranslations { get; set; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets or sets the descriptions by language.</summary>
    public IReadOnlyDictionary<string, string?> DescriptionTranslations { get; set; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets or sets a value indicating whether the workshop can be booked.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Builds the own copy of a company with the values of this workshop.</summary>
    /// <param name="tenantId">The company.</param>
    /// <returns>The copy.</returns>
    public EducationalWorkshop CopyFor(Guid tenantId)
    {
        var copy = new EducationalWorkshop(Code)
        {
            DurationMinutes = DurationMinutes,
            MaxParticipants = MaxParticipants,
            PricePerStudent = PricePerStudent,
            NameTranslations = new Dictionary<string, string?>(NameTranslations, StringComparer.Ordinal),
            DescriptionTranslations = new Dictionary<string, string?>(DescriptionTranslations, StringComparer.Ordinal),
            IsActive = IsActive,
        };
        copy.AssignTenant(tenantId);
        return copy;
    }

    /// <summary>Gets the name in a language, else in English, else the code.</summary>
    /// <param name="language">The two-letter language.</param>
    /// <returns>The name.</returns>
    public string LocalizedName(string language)
    {
        ArgumentNullException.ThrowIfNull(language);
        return NameTranslations.GetValueOrDefault(language) ?? NameTranslations.GetValueOrDefault("en") ?? Code;
    }
}
