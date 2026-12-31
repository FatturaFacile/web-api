// <copyright file="BranchProfitAndLossDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The profit and loss by branch with the consolidated total.</summary>
/// <param name="Period">The period.</param>
/// <param name="Rows">The branches, the headquarters first.</param>
/// <param name="Consolidated">The total.</param>
public sealed record BranchProfitAndLossDto(BranchPnlPeriodDto Period, IReadOnlyList<BranchPnlRowDto> Rows, BranchPnlFiguresDto Consolidated);
