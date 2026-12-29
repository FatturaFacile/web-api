// <copyright file="FundDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>A fund.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="FundType">The kind.</param>
/// <param name="TargetAmount">The target.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="IsActive">Whether it is in use.</param>
public sealed record FundDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string FundType,
    decimal? TargetAmount,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    bool IsActive)
{
    /// <summary>Maps a fund.</summary>
    /// <param name="fund">The fund.</param>
    /// <returns>The result.</returns>
    public static FundDto From(AssociationFundProject fund)
    {
        ArgumentNullException.ThrowIfNull(fund);
        return new FundDto(fund.Id, fund.Code, fund.Name, fund.Description, fund.FundType, fund.TargetAmount, fund.StartsOn, fund.EndsOn, fund.IsActive);
    }
}
