// <copyright file="CalculatedOptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>What calculated measures allow.</summary>
/// <param name="Functions">The functions.</param>
/// <param name="Formats">The formats.</param>
/// <param name="MaxFields">The most fields.</param>
public sealed record CalculatedOptionsDto(IReadOnlyList<string> Functions, IReadOnlyList<string> Formats, int MaxFields);
