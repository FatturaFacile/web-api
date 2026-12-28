// <copyright file="NoImpersonation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>The context of hosts that cannot impersonate.</summary>
public sealed class NoImpersonation : IImpersonationContext
{
    /// <inheritdoc/>
    public Guid? ActorId => null;

    /// <inheritdoc/>
    public Guid? ImpersonatedTenantId => null;

    /// <inheritdoc/>
    public DateTime? ExpiresAt => null;
}
