// <copyright file="PasskeyAssertion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// A verified assertion.
/// </summary>
/// <param name="CredentialId">The credential that signed (Base64Url).</param>
/// <param name="SignCount">The new signature counter.</param>
public sealed record PasskeyAssertion(string CredentialId, long SignCount);
