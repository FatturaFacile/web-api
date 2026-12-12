// <copyright file="F24ValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The outcome of a validation.</summary>
/// <param name="Valid">No problem.</param>
/// <param name="Issues">The problems.</param>
/// <param name="Delegation">The delegation.</param>
public sealed record F24ValidationDto(
    bool Valid,
    IReadOnlyList<F24IssueDto> Issues,
    F24DelegationDto Delegation);
