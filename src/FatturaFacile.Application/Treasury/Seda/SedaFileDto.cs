// <copyright file="SedaFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>The XML of a message.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The XML.</param>
public sealed record SedaFileDto(string FileName, string Content);
