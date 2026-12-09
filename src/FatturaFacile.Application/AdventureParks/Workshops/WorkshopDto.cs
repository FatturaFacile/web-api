// <copyright file="WorkshopDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// A workshop of the educational farm.
/// </summary>
/// <param name="Id">The workshop.</param>
/// <param name="Code">The code.</param>
/// <param name="DurationMinutes">The duration.</param>
/// <param name="MaxParticipants">The capacity.</param>
/// <param name="PricePerStudent">The price per student.</param>
/// <param name="IsActive">Whether it can be booked.</param>
/// <param name="Name">The name in the language of the request.</param>
/// <param name="NameTranslations">The names by language.</param>
/// <param name="DescriptionTranslations">The descriptions by language.</param>
/// <param name="IsStandard">Whether it belongs to the standard catalogue.</param>
public sealed record WorkshopDto(
    Guid Id,
    string Code,
    int DurationMinutes,
    int MaxParticipants,
    decimal PricePerStudent,
    bool IsActive,
    string Name,
    IReadOnlyDictionary<string, string?> NameTranslations,
    IReadOnlyDictionary<string, string?> DescriptionTranslations,
    bool IsStandard)
{
    /// <summary>Builds a workshop in the language of the current request.</summary>
    /// <param name="workshop">The stored workshop.</param>
    /// <returns>The workshop.</returns>
    public static WorkshopDto From(EducationalWorkshop workshop)
    {
        ArgumentNullException.ThrowIfNull(workshop);
        return new WorkshopDto(
            workshop.Id,
            workshop.Code,
            workshop.DurationMinutes,
            workshop.MaxParticipants,
            workshop.PricePerStudent,
            workshop.IsActive,
            workshop.LocalizedName(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName),
            workshop.NameTranslations,
            workshop.DescriptionTranslations,
            workshop.TenantId is null);
    }
}
