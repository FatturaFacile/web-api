// <copyright file="RevokedSessionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Siem;

/// <summary>The answer to a bulk revocation.</summary>
/// <param name="Revoked">The number of ended sessions.</param>
public sealed record RevokedSessionsDto(int Revoked);
