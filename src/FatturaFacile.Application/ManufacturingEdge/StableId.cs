// <copyright file="StableId.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.ManufacturingEdge;

/// <summary>Identifiers derived from a name, so that the same input always gives the same identifier.</summary>
public static class StableId
{
    /// <summary>Derives an identifier.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The identifier.</returns>
    public static Guid From(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(name));
        return new Guid(hash.AsSpan(0, 16), bigEndian: true);
    }
}
