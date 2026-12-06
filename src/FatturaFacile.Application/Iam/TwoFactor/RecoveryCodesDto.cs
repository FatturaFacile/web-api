// <copyright file="RecoveryCodesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Freshly generated recovery codes: shown once, stored only as hashes.
/// </summary>
/// <param name="RecoveryCodes">The codes.</param>
public sealed record RecoveryCodesDto(IReadOnlyList<string> RecoveryCodes);
