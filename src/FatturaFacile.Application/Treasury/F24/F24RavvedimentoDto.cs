// <copyright file="F24RavvedimentoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The penalty and interest of a late payment.</summary>
/// <param name="LegalInterestPercent">The rate used.</param>
/// <param name="Lines">The lines.</param>
public sealed record F24RavvedimentoDto(
    decimal LegalInterestPercent,
    IReadOnlyList<F24DraftLineDto> Lines);
