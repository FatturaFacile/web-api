// <copyright file="UpdateFundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Changes a fund. Absent fields stay as they are.</summary>
/// <param name="Id">The fund.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="FundType">The kind.</param>
/// <param name="Description">The description; null clears it.</param>
/// <param name="TargetAmount">The target; null clears it.</param>
/// <param name="StartsOn">The first day; null clears it.</param>
/// <param name="EndsOn">The last day; null clears it.</param>
/// <param name="IsActive">Whether it is in use.</param>
public sealed record UpdateFundCommand(
    Guid Id,
    Optional<string?> Code,
    Optional<string?> Name,
    Optional<string?> FundType,
    Optional<string?> Description,
    Optional<decimal?> TargetAmount,
    Optional<DateOnly?> StartsOn,
    Optional<DateOnly?> EndsOn,
    bool? IsActive) : IRequest<FundDto>;
