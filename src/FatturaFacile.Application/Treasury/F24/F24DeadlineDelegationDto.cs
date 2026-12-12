// <copyright file="F24DeadlineDelegationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A delegation paid on the day of a deadline.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalPayable">The balance.</param>
public sealed record F24DeadlineDelegationDto(
    Guid Id,
    string Status,
    decimal TotalPayable);
