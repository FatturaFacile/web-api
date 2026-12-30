// <copyright file="Art36ConsolidatedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The consolidated settlement of every separate activity.</summary>
/// <param name="Vp">The LIPE Quadro VP.</param>
/// <param name="F24">The F24 payment.</param>
public sealed record Art36ConsolidatedDto(Art36VpDto Vp, Art36F24Dto F24);
