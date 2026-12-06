// <copyright file="ScimTokenSecretDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A freshly issued SCIM bearer token. The plain value is returned once and stored only as a hash.
/// </summary>
/// <param name="Token">The plain bearer token.</param>
/// <param name="TokenHint">The last characters of the token.</param>
/// <param name="ExpiresAt">When the token expires (UTC), if ever.</param>
public sealed record ScimTokenSecretDto(string Token, string TokenHint, DateTime? ExpiresAt);
