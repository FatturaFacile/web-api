// <copyright file="IImpersonationContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Abstractions;

/// <summary>The impersonation behind the current identity, if any.</summary>
public interface IImpersonationContext
{
    /// <summary>Gets the owner acting as the signed-in account, or <see langword="null"/> for an ordinary session.</summary>
    public Guid? ActorId { get; }

    /// <summary>Gets the company the impersonation is limited to.</summary>
    public Guid? ImpersonatedTenantId { get; }

    /// <summary>Gets the instant (UTC) the impersonation ends.</summary>
    public DateTime? ExpiresAt { get; }
}
