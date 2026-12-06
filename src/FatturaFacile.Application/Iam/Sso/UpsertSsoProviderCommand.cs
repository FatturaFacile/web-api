// <copyright file="UpsertSsoProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Creates or updates the single sign-on provider of the current tenant. Every field is optional on the wire:
/// an optional field that is absent keeps its stored value (name, issuer, redirect URI, client id and allowed domains are required).
/// </summary>
public sealed record UpsertSsoProviderCommand : ICommand<SsoProviderDto>, ITransactionalRequest
{
    /// <summary>Gets the display name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the issuer URL.</summary>
    public Optional<string?> Issuer { get; init; }

    /// <summary>Gets a value indicating whether the endpoints are read from the discovery document.</summary>
    public Optional<bool?> UseDiscovery { get; init; }

    /// <summary>Gets the authorization endpoint.</summary>
    public Optional<string?> AuthorizationEndpoint { get; init; }

    /// <summary>Gets the token endpoint.</summary>
    public Optional<string?> TokenEndpoint { get; init; }

    /// <summary>Gets the JWKS URI.</summary>
    public Optional<string?> JwksUri { get; init; }

    /// <summary>Gets the redirect URI.</summary>
    public Optional<string?> RedirectUri { get; init; }

    /// <summary>Gets the client identifier.</summary>
    public Optional<string?> ClientId { get; init; }

    /// <summary>Gets the client secret; an explicit null clears it.</summary>
    public Optional<string?> ClientSecret { get; init; }

    /// <summary>Gets the token endpoint authentication method.</summary>
    public Optional<string?> TokenEndpointAuthMethod { get; init; }

    /// <summary>Gets the end session endpoint.</summary>
    public Optional<string?> EndSessionEndpoint { get; init; }

    /// <summary>Gets the post logout redirect URI.</summary>
    public Optional<string?> PostLogoutRedirectUri { get; init; }

    /// <summary>Gets the scopes.</summary>
    public Optional<string?> Scopes { get; init; }

    /// <summary>Gets the allowed e-mail domains.</summary>
    public Optional<IReadOnlyList<string>?> AllowedEmailDomains { get; init; }

    /// <summary>Gets the role claim.</summary>
    public Optional<string?> RoleClaim { get; init; }

    /// <summary>Gets the role mapping.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> RoleMapping { get; init; }

    /// <summary>Gets the default role.</summary>
    public Optional<string?> DefaultRole { get; init; }

    /// <summary>Gets a value indicating whether roles are synchronized at every sign-in.</summary>
    public Optional<bool?> SyncRoleOnLogin { get; init; }

    /// <summary>Gets a value indicating whether users are provisioned just in time.</summary>
    public Optional<bool?> JitProvisioning { get; init; }

    /// <summary>Gets a value indicating whether the provider is enabled.</summary>
    public Optional<bool?> Enabled { get; init; }
}
