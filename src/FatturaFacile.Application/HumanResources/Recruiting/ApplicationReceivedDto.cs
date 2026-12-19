// <copyright file="ApplicationReceivedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The confirmation a candidate gets after applying on the careers page.</summary>
public sealed record ApplicationReceivedDto
{
    /// <summary>Gets the reference of the application.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the confirmation, in the language of the candidate.</summary>
    public string Message { get; init; } = string.Empty;
}
