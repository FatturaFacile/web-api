// <copyright file="ImpersonationGrantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>A started impersonation.</summary>
/// <param name="Token">The bearer access token of the impersonated member.</param>
/// <param name="ExpiresAt">When it ends (UTC).</param>
public sealed record ImpersonationGrantDto(string? Token, DateTime ExpiresAt);
