// <copyright file="Tenant.Identity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <content>
/// The identity of a tenant that is mirrored from another store (the desktop keeps its tenants in its own table).
/// </content>
public sealed partial class Tenant
{
    /// <summary>
    /// Gives the tenant the identifier it has in the store it is mirrored from, so that the journal rows written for it point to
    /// the same tenant.
    /// </summary>
    /// <param name="id">The identifier of the tenant.</param>
    /// <returns>The same tenant, for chaining.</returns>
    /// <exception cref="ArgumentException">The identifier is empty.</exception>
    public Tenant WithIdentity(Guid id)
    {
        AssignId(id);
        return this;
    }
}
