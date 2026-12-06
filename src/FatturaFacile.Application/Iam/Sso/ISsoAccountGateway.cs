// <copyright file="ISsoAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Maps a validated identity to an account of the tenant: finds the member by e-mail address or, when allowed,
/// provisions the account and its membership, and synchronizes the role.
/// </summary>
public interface ISsoAccountGateway
{
    /// <summary>
    /// Resolves the account of an identity.
    /// </summary>
    /// <param name="tenantId">The tenant that owns the provider.</param>
    /// <param name="identity">The validated identity.</param>
    /// <param name="role">The tenant role resolved from the mapping or the default; <see langword="null"/> when none.</param>
    /// <param name="provision">Whether an unknown user may be created.</param>
    /// <param name="syncRole">Whether the role of an existing member is replaced.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the account.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The account is unknown (and cannot be provisioned), inactive or suspended.</exception>
    public Task<Guid> ResolveAsync(Guid tenantId, SsoIdentity identity, string? role, bool provision, bool syncRole, CancellationToken cancellationToken);
}
