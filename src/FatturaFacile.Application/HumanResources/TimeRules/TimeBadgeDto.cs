// <copyright file="TimeBadgeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The code a reader sends, linked to a user.</summary>
public sealed record TimeBadgeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the code.</summary>
    public string BadgeCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the badge is in use.</summary>
    public bool IsActive { get; init; }
}
