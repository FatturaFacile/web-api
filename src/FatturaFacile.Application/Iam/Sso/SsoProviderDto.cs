// <copyright file="SsoProviderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The OIDC provider of a tenant as shown to administrators. The client secret is never returned.
/// </summary>
public sealed record SsoProviderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the issuer URL.</summary>
    public string Issuer { get; init; } = string.Empty;

    /// <summary>Gets the authorization endpoint.</summary>
    public string? AuthorizationEndpoint { get; init; }

    /// <summary>Gets the token endpoint.</summary>
    public string? TokenEndpoint { get; init; }

    /// <summary>Gets the JWKS URI.</summary>
    public string? JwksUri { get; init; }

    /// <summary>Gets the redirect URI registered at the provider.</summary>
    public string RedirectUri { get; init; } = string.Empty;

    /// <summary>Gets the client identifier.</summary>
    public string ClientId { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a client secret is stored.</summary>
    public bool HasClientSecret { get; init; }

    /// <summary>Gets the token endpoint authentication method.</summary>
    public string TokenEndpointAuthMethod { get; init; } = string.Empty;

    /// <summary>Gets the end session endpoint.</summary>
    public string? EndSessionEndpoint { get; init; }

    /// <summary>Gets the post logout redirect URI.</summary>
    public string? PostLogoutRedirectUri { get; init; }

    /// <summary>Gets the requested scopes.</summary>
    public string Scopes { get; init; } = string.Empty;

    /// <summary>Gets the e-mail domains allowed to sign in.</summary>
    public IReadOnlyList<string> AllowedEmailDomains { get; init; } = [];

    /// <summary>Gets the claim that carries the roles or groups.</summary>
    public string? RoleClaim { get; init; }

    /// <summary>Gets the external value to tenant role mapping.</summary>
    public IReadOnlyDictionary<string, string> RoleMapping { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the role of provisioned users without a mapped role.</summary>
    public string? DefaultRole { get; init; }

    /// <summary>Gets a value indicating whether the role is refreshed at every sign-in.</summary>
    public bool SyncRoleOnLogin { get; init; }

    /// <summary>Gets a value indicating whether unknown users are created at their first sign-in.</summary>
    public bool JitProvisioning { get; init; }

    /// <summary>Gets a value indicating whether the provider is enabled.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets a value indicating whether the provider is complete enough to sign users in.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets the moment the endpoints were last discovered.</summary>
    public DateTime? DiscoveredAt { get; init; }

    /// <summary>
    /// Projects a provider.
    /// </summary>
    /// <param name="provider">The entity.</param>
    /// <returns>The DTO.</returns>
    public static SsoProviderDto From(SsoProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        var hasSecret = !string.IsNullOrEmpty(provider.ClientSecretProtected);
        return new SsoProviderDto
        {
            Id = provider.Id,
            Name = provider.Name,
            Issuer = provider.Issuer,
            AuthorizationEndpoint = provider.AuthorizationEndpoint,
            TokenEndpoint = provider.TokenEndpoint,
            JwksUri = provider.JwksUri,
            RedirectUri = provider.RedirectUri,
            ClientId = provider.ClientId,
            HasClientSecret = hasSecret,
            TokenEndpointAuthMethod = provider.TokenEndpointAuthMethod,
            EndSessionEndpoint = provider.EndSessionEndpoint,
            PostLogoutRedirectUri = provider.PostLogoutRedirectUri,
            Scopes = provider.Scopes,
            AllowedEmailDomains = provider.AllowedEmailDomains,
            RoleClaim = provider.RoleClaim,
            RoleMapping = SsoRoleMapping.Parse(provider.RoleMappingJson),
            DefaultRole = provider.DefaultRole,
            SyncRoleOnLogin = provider.SyncRoleOnLogin,
            JitProvisioning = provider.JitProvisioning,
            Enabled = provider.Enabled,
            Ready = IsReady(provider, hasSecret),
            DiscoveredAt = provider.DiscoveredAt,
        };
    }

    /// <summary>
    /// Determines whether a provider can sign users in (endpoints, secret and at least one allowed domain).
    /// </summary>
    /// <param name="provider">The entity.</param>
    /// <param name="hasSecret">Whether a client secret is stored.</param>
    /// <returns><see langword="true"/> when ready.</returns>
    public static bool IsReady(SsoProvider provider, bool hasSecret)
    {
        ArgumentNullException.ThrowIfNull(provider);
        return hasSecret
            && HasEndpoints(provider)
            && provider.AllowedEmailDomains.Count > 0;
    }

    private static bool HasEndpoints(SsoProvider provider) =>
        !string.IsNullOrEmpty(provider.AuthorizationEndpoint)
        && !string.IsNullOrEmpty(provider.TokenEndpoint)
        && !string.IsNullOrEmpty(provider.JwksUri);
}
