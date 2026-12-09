// <copyright file="WorkshopFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// The fields of a workshop as received; a field that is not sent keeps its value.
/// </summary>
public abstract record WorkshopFields
{
    /// <summary>Gets the code, accepted only on creation.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the duration.</summary>
    public Optional<int?> DurationMinutes { get; init; }

    /// <summary>Gets the capacity.</summary>
    public Optional<int?> MaxParticipants { get; init; }

    /// <summary>Gets the price per student.</summary>
    public Optional<decimal?> PricePerStudent { get; init; }

    /// <summary>Gets the names by language.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> NameTranslations { get; init; }

    /// <summary>Gets the descriptions by language.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> DescriptionTranslations { get; init; }

    /// <summary>Gets whether it can be booked.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Copies the sent fields, the code excluded, on a workshop.</summary>
    /// <param name="workshop">The workshop.</param>
    public void ApplyTo(Domain.AdventureParks.EducationalWorkshop workshop)
    {
        ArgumentNullException.ThrowIfNull(workshop);
        workshop.DurationMinutes = DurationMinutes.Value ?? workshop.DurationMinutes;
        workshop.MaxParticipants = MaxParticipants.Value ?? workshop.MaxParticipants;
        workshop.PricePerStudent = PricePerStudent.Value is { } price
            ? Math.Round(price, 2, MidpointRounding.AwayFromZero)
            : workshop.PricePerStudent;
        workshop.IsActive = IsActive.Value ?? workshop.IsActive;
        if (NameTranslations.HasValue)
        {
            workshop.NameTranslations = NameTranslations.Value ?? new Dictionary<string, string?>(StringComparer.Ordinal);
        }

        if (DescriptionTranslations.HasValue)
        {
            workshop.DescriptionTranslations = DescriptionTranslations.Value ?? new Dictionary<string, string?>(StringComparer.Ordinal);
        }
    }
}
