// <copyright file="PublicSigningConsentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The translation keys of the two consents the signer gives.</summary>
/// <param name="Terms">The key of the terms of use.</param>
/// <param name="Legal">The key of the legal effect of the tier and jurisdiction.</param>
public sealed record PublicSigningConsentsDto(string Terms, string Legal);
