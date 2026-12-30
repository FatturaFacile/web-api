// <copyright file="CreateFundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Opens a fund.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="FundType">The kind.</param>
/// <param name="Description">The description.</param>
/// <param name="TargetAmount">The target.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="IsActive">Whether it is in use; true when absent.</param>
public sealed record CreateFundCommand(
    string? Code,
    string? Name,
    string? FundType,
    string? Description,
    decimal? TargetAmount,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    bool? IsActive) : IRequest<FundDto>;
