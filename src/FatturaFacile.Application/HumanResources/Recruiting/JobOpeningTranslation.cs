// <copyright file="JobOpeningTranslation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The texts of a job opening in one language.</summary>
public sealed record JobOpeningTranslation
{
    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the requirements.</summary>
    public string? Requirements { get; init; }

    /// <summary>Gets the benefits.</summary>
    public string? Benefits { get; init; }
}
