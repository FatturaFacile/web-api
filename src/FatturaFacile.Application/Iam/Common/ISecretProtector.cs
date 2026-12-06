// <copyright file="ISecretProtector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// Protects secrets (client secrets, private keys, authenticator keys) before they are stored. The implementation uses
/// ASP.NET Core Data Protection, whose key ring must be persisted and shared by every instance of the API.
/// </summary>
public interface ISecretProtector
{
    /// <summary>
    /// Protects a secret.
    /// </summary>
    /// <param name="plainText">The secret.</param>
    /// <returns>The protected value, safe to store.</returns>
    public string Protect(string plainText);

    /// <summary>
    /// Recovers a secret protected by <see cref="Protect"/>.
    /// </summary>
    /// <param name="protectedValue">The protected value.</param>
    /// <returns>The secret.</returns>
    public string Unprotect(string protectedValue);
}
