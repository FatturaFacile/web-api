// <copyright file="MarginKeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A row or a column of the cross-tab.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
public sealed record MarginKeyDto(string Key, string Label);
