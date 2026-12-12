// <copyright file="RibaFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The frozen CBI flat file of an exported Ri.Ba. batch.
/// </summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The text of the file.</param>
public sealed record RibaFileDto(string FileName, string Content);
