// <copyright file="MarginClassCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The number of values of each ABC class.</summary>
/// <param name="A">The class A values.</param>
/// <param name="B">The class B values.</param>
/// <param name="C">The class C values.</param>
public sealed record MarginClassCountsDto(int A, int B, int C);
