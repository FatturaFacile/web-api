// <copyright file="TaxMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A translated warning or note.</summary>
/// <param name="Code">The code.</param>
/// <param name="Message">The text.</param>
public sealed record TaxMessageDto(
    string Code,
    string Message);
