// <copyright file="SsoProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// The OpenID Connect single sign-on provider of a tenant (table "sso_providers"). The client secret is kept
/// protected: this entity only ever holds the protected value.
/// </summary>
public sealed class SsoProvider : BaseEnterpriseEntity, ITenantEntity
{
    private readonly List<string> _allowedEmailDomains = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="SsoProvider"/> class.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="issuer">The issuer URL.</param>
    /// <param name="redirectUri">The redirect URI registered at the provider.</param>
    /// <param name="clientId">The client identifier.</param>
    public SsoProvider(string name, string issuer, string redirectUri, string clientId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(redirectUri);
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        Name = name.Trim();
        Issuer = issuer.Trim();
        RedirectUri = redirectUri.Trim();
        ClientId = clientId.Trim();
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the issuer URL.
    /// </summary>
    public string Issuer { get; private set; }

    /// <summary>
    /// Gets the authorization endpoint.
    /// </summary>
    public string? AuthorizationEndpoint { get; private set; }

    /// <summary>
    /// Gets the token endpoint.
    /// </summary>
    public string? TokenEndpoint { get; private set; }

    /// <summary>
    /// Gets the JWKS URI.
    /// </summary>
    public string? JwksUri { get; private set; }

    /// <summary>
    /// Gets the end session endpoint.
    /// </summary>
    public string? EndSessionEndpoint { get; private set; }

    /// <summary>
    /// Gets the URI the provider returns to after a logout.
    /// </summary>
    public string? PostLogoutRedirectUri { get; private set; }

    /// <summary>
    /// Gets the redirect URI registered at the provider.
    /// </summary>
    public string RedirectUri { get; private set; }

    /// <summary>
    /// Gets the client identifier.
    /// </summary>
    public string ClientId { get; private set; }

    /// <summary>
    /// Gets the protected client secret.
    /// </summary>
    public string? ClientSecretProtected { get; private set; }

    /// <summary>
    /// Gets the requested scopes.
    /// </summary>
    public string Scopes { get; private set; } = "openid email profile";

    /// <summary>
    /// Gets the client authentication method at the token endpoint.
    /// </summary>
    public string TokenEndpointAuthMethod { get; private set; } = "client_secret_post";

    /// <summary>
    /// Gets the e-mail domains allowed to sign in through the provider; empty means any.
    /// </summary>
    public IReadOnlyList<string> AllowedEmailDomains => _allowedEmailDomains.AsReadOnly();

    /// <summary>
    /// Gets the claim that carries the role.
    /// </summary>
    public string? RoleClaim { get; private set; }

    /// <summary>
    /// Gets the mapping from provider roles to tenant roles (JSON object).
    /// </summary>
    public string? RoleMappingJson { get; private set; }

    /// <summary>
    /// Gets the role of users provisioned without a mapped role.
    /// </summary>
    public string? DefaultRole { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the role is refreshed at every sign-in.
    /// </summary>
    public bool SyncRoleOnLogin { get; private set; }

    /// <summary>
    /// Gets a value indicating whether unknown users are created at their first sign-in.
    /// </summary>
    public bool JitProvisioning { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the provider can be used to sign in.
    /// </summary>
    public bool Enabled { get; private set; }

    /// <summary>
    /// Gets the instant the endpoints were last discovered.
    /// </summary>
    public DateTime? DiscoveredAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the connection settings.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="issuer">The issuer URL.</param>
    /// <param name="redirectUri">The redirect URI.</param>
    /// <param name="clientId">The client identifier.</param>
    /// <param name="scopes">The scopes.</param>
    /// <param name="tokenEndpointAuthMethod">The token endpoint authentication method.</param>
    public void Connect(string name, string issuer, string redirectUri, string clientId, string? scopes, string? tokenEndpointAuthMethod)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(redirectUri);
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        Name = name.Trim();
        Issuer = issuer.Trim();
        RedirectUri = redirectUri.Trim();
        ClientId = clientId.Trim();
        Scopes = string.IsNullOrWhiteSpace(scopes) ? "openid email profile" : scopes.Trim();
        TokenEndpointAuthMethod = string.IsNullOrWhiteSpace(tokenEndpointAuthMethod) ? "client_secret_post" : tokenEndpointAuthMethod.Trim();
    }

    /// <summary>
    /// Stores the protected client secret.
    /// </summary>
    /// <param name="protectedSecret">The protected value, or <see langword="null"/> to clear it.</param>
    public void SetClientSecret(string? protectedSecret) => ClientSecretProtected = string.IsNullOrWhiteSpace(protectedSecret) ? null : protectedSecret;

    /// <summary>
    /// Sets the endpoints (manually or from discovery).
    /// </summary>
    /// <param name="authorizationEndpoint">The authorization endpoint.</param>
    /// <param name="tokenEndpoint">The token endpoint.</param>
    /// <param name="jwksUri">The JWKS URI.</param>
    /// <param name="endSessionEndpoint">The end session endpoint.</param>
    /// <param name="postLogoutRedirectUri">The post logout redirect URI.</param>
    public void SetEndpoints(string? authorizationEndpoint, string? tokenEndpoint, string? jwksUri, string? endSessionEndpoint, string? postLogoutRedirectUri)
    {
        AuthorizationEndpoint = Blank(authorizationEndpoint);
        TokenEndpoint = Blank(tokenEndpoint);
        JwksUri = Blank(jwksUri);
        EndSessionEndpoint = Blank(endSessionEndpoint);
        PostLogoutRedirectUri = Blank(postLogoutRedirectUri);
    }

    /// <summary>
    /// Records a successful discovery.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void MarkDiscovered(DateTime now) => DiscoveredAt = now;

    /// <summary>
    /// Sets the role handling and the sign-in rules.
    /// </summary>
    /// <param name="allowedEmailDomains">The allowed domains.</param>
    /// <param name="roleClaim">The role claim.</param>
    /// <param name="roleMappingJson">The role mapping.</param>
    /// <param name="defaultRole">The default role.</param>
    /// <param name="syncRoleOnLogin">Whether the role is synchronised at each sign-in.</param>
    /// <param name="jitProvisioning">Whether users are created just in time.</param>
    /// <param name="enabled">Whether the provider is enabled.</param>
    public void Configure(IEnumerable<string> allowedEmailDomains, string? roleClaim, string? roleMappingJson, string? defaultRole, bool syncRoleOnLogin, bool jitProvisioning, bool enabled)
    {
        ArgumentNullException.ThrowIfNull(allowedEmailDomains);
        _allowedEmailDomains.Clear();
        _allowedEmailDomains.AddRange(allowedEmailDomains.Where(d => !string.IsNullOrWhiteSpace(d)).Select(d => d.Trim().ToLowerInvariant()).Distinct(StringComparer.Ordinal));
        RoleClaim = Blank(roleClaim);
        RoleMappingJson = Blank(roleMappingJson);
        DefaultRole = Blank(defaultRole);
        SyncRoleOnLogin = syncRoleOnLogin;
        JitProvisioning = jitProvisioning;
        Enabled = enabled;
    }

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
