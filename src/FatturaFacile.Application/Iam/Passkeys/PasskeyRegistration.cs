// <copyright file="PasskeyRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// A verified new credential.
/// </summary>
/// <param name="CredentialId">The credential identifier (Base64Url).</param>
/// <param name="PublicKey">The public key (Base64).</param>
/// <param name="SignCount">The initial signature counter.</param>
/// <param name="Aaguid">The authenticator model identifier, when reported.</param>
public sealed record PasskeyRegistration(string CredentialId, string PublicKey, long SignCount, string? Aaguid);
