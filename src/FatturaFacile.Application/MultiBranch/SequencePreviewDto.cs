// <copyright file="SequencePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The numbers a pattern would produce.</summary>
/// <param name="NextNumber">The next progressive number.</param>
/// <param name="NextFormatted">The next number as printed.</param>
/// <param name="Examples">The next three numbers as printed.</param>
public sealed record SequencePreviewDto(long NextNumber, string NextFormatted, IReadOnlyList<string> Examples);
