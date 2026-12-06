// <copyright file="RegisteredPasskeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// The answer of a registration: the passkey plus the recovery codes issued with the first one.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The user chosen name.</param>
/// <param name="Aaguid">The authenticator model identifier.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="LastUsedAt">The last use.</param>
/// <param name="RecoveryCodes">The recovery codes issued now, or <see langword="null"/> when none were issued.</param>
public sealed record RegisteredPasskeyDto(Guid Id, string Name, string? Aaguid, DateTime? CreatedAt, DateTime? LastUsedAt, IReadOnlyList<string>? RecoveryCodes);
