// <copyright file="SupplierTwoFactorSetupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The start of a second factor setup.</summary>
/// <param name="Method">"totp" or "email".</param>
/// <param name="Secret">The authenticator secret.</param>
/// <param name="OtpauthUri">The address the authenticator app reads.</param>
/// <param name="Sent">Whether a code was mailed.</param>
/// <param name="ExpiresInSeconds">How long the mailed code is valid.</param>
public sealed record SupplierTwoFactorSetupDto(string Method, string? Secret, string? OtpauthUri, bool Sent, int? ExpiresInSeconds);
