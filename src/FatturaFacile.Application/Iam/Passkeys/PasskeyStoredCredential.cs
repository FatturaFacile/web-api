// <copyright file="PasskeyStoredCredential.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// The stored data needed to verify an assertion.
/// </summary>
/// <param name="CredentialId">The credential identifier (Base64Url).</param>
/// <param name="UserId">The owner (compared with the user handle of the assertion).</param>
/// <param name="PublicKey">The public key (Base64).</param>
/// <param name="SignCount">The last known signature counter.</param>
public sealed record PasskeyStoredCredential(string CredentialId, Guid UserId, string PublicKey, long SignCount);
