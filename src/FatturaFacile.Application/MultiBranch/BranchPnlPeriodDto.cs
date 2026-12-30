// <copyright file="BranchPnlPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The period of a branch profit and loss.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record BranchPnlPeriodDto(DateOnly From, DateOnly To);
