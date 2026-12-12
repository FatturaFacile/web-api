// <copyright file="CasesSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>The protest cases.</summary>
/// <param name="OpenCases">The cases not closed.</param>
/// <param name="ByKind">The open cases by kind.</param>
/// <param name="ByRecoveryStatus">Every case by recovery status.</param>
public sealed record CasesSummaryDto(
    int OpenCases,
    IReadOnlyDictionary<string, CaseKindDto> ByKind,
    IReadOnlyDictionary<string, int> ByRecoveryStatus);
