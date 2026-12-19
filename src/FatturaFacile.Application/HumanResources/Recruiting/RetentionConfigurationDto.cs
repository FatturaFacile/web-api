// <copyright file="RetentionConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The retention of the candidate data.</summary>
public sealed record RetentionConfigurationDto
{
    /// <summary>Gets the months an application is kept by default.</summary>
    public int DefaultMonths { get; init; }
}
