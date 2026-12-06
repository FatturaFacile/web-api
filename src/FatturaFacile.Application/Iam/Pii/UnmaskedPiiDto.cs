// <copyright file="UnmaskedPiiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Pii;

/// <summary>
/// The clear value of an unmasked personal data field.
/// </summary>
/// <param name="Value">The clear value.</param>
public sealed record UnmaskedPiiDto(string Value);
