// <copyright file="JobOpeningInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The fields a job opening is created or changed with; a field that was not sent is left as it is on a change.</summary>
public sealed record JobOpeningInput
{
    /// <summary>Gets the position the opening fills.</summary>
    public Optional<Guid?> PositionId { get; init; }

    /// <summary>Gets the place of work.</summary>
    public Optional<string?> LocationSite { get; init; }

    /// <summary>Gets the employment type.</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the seats to fill (1 when left out on creation).</summary>
    public Optional<int?> OpeningsCount { get; init; }

    /// <summary>Gets the public salary range, a JSON object with min, max and currency; null clears it.</summary>
    public Optional<JsonElement?> SalaryRangePublic { get; init; }

    /// <summary>Gets the languages the opening is published in.</summary>
    public Optional<IReadOnlyList<string>?> PublishedLanguages { get; init; }

    /// <summary>Gets the texts by locale, a JSON object of locale to title, description, requirements and benefits.</summary>
    public Optional<JsonElement?> Translations { get; init; }

    /// <summary>Gets the last day the opening is shown.</summary>
    public Optional<DateOnly?> ClosesAt { get; init; }
}
