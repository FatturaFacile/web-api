// <copyright file="WorkflowApprovalSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>The secrets of approval links: shown once in the link, stored only as SHA-256.</summary>
public static class WorkflowApprovalSecrets
{
    private const int SecretBytes = 48;

    /// <summary>A new secret of 64 URL safe characters.</summary>
    /// <returns>The secret.</returns>
    public static string Generate() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(SecretBytes));

    /// <summary>The stored form of a secret.</summary>
    /// <param name="secret">The secret.</param>
    /// <returns>The hash, in lower case hex.</returns>
    public static string Hash(string secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
    }
}
