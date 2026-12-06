// <copyright file="DataProtectionSecretProtector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using Microsoft.AspNetCore.DataProtection;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// Protects secrets with ASP.NET Core Data Protection under a dedicated purpose.
/// </summary>
public sealed class DataProtectionSecretProtector : ISecretProtector
{
    /// <summary>
    /// The Data Protection purpose of the stored secrets.
    /// </summary>
    public const string Purpose = "FatturaFacile.Secrets.v1";

    private readonly IDataProtector _protector;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataProtectionSecretProtector"/> class.
    /// </summary>
    /// <param name="provider">The Data Protection provider.</param>
    public DataProtectionSecretProtector(IDataProtectionProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _protector = provider.CreateProtector(Purpose);
    }

    /// <inheritdoc/>
    public string Protect(string plainText)
    {
        ArgumentNullException.ThrowIfNull(plainText);
        return _protector.Protect(plainText);
    }

    /// <inheritdoc/>
    public string Unprotect(string protectedValue)
    {
        ArgumentNullException.ThrowIfNull(protectedValue);
        return _protector.Unprotect(protectedValue);
    }
}
