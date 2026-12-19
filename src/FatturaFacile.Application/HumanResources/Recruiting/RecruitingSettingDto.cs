// <copyright file="RecruitingSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The retention of the candidate data of the company.</summary>
public sealed record RecruitingSettingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the days an ended application is kept.</summary>
    public int RetentionDays { get; init; }
}
