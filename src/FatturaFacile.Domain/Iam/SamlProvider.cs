// <copyright file="SamlProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// The SAML 2.0 identity provider of a tenant (table "saml_providers"). The service provider private key is kept
/// protected: this entity only ever holds the protected value.
/// </summary>
public sealed class SamlProvider : BaseEnterpriseEntity, ITenantEntity
{
    private readonly List<string> _idpCertificates = [];
    private readonly List<string> _allowedEmailDomains = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="SamlProvider"/> class.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="idpEntityId">The entity identifier of the identity provider.</param>
    /// <param name="idpSsoUrl">The single sign-on URL of the identity provider.</param>
    public SamlProvider(string name, string idpEntityId, string idpSsoUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(idpEntityId);
        ArgumentException.ThrowIfNullOrWhiteSpace(idpSsoUrl);
        Name = name.Trim();
        IdpEntityId = idpEntityId.Trim();
        IdpSsoUrl = idpSsoUrl.Trim();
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
    /// Gets the entity identifier of the identity provider.
    /// </summary>
    public string IdpEntityId { get; private set; }

    /// <summary>
    /// Gets the single sign-on URL of the identity provider.
    /// </summary>
    public string IdpSsoUrl { get; private set; }

    /// <summary>
    /// Gets the single logout URL of the identity provider.
    /// </summary>
    public string? IdpSloUrl { get; private set; }

    /// <summary>
    /// Gets the signing certificates (PEM or Base64) of the identity provider.
    /// </summary>
    public IReadOnlyList<string> IdpCertificates => _idpCertificates.AsReadOnly();

    /// <summary>
    /// Gets the metadata URL of the identity provider.
    /// </summary>
    public string? IdpMetadataUrl { get; private set; }

    /// <summary>
    /// Gets the instant the metadata was last refreshed.
    /// </summary>
    public DateTime? MetadataRefreshedAt { get; private set; }

    /// <summary>
    /// Gets the attribute that carries the e-mail address.
    /// </summary>
    public string? EmailAttribute { get; private set; }

    /// <summary>
    /// Gets the attribute that carries the display name.
    /// </summary>
    public string? NameAttribute { get; private set; }

    /// <summary>
    /// Gets the attribute that carries the role.
    /// </summary>
    public string? RoleAttribute { get; private set; }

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
    /// Gets the e-mail domains allowed to sign in; empty means any.
    /// </summary>
    public IReadOnlyList<string> AllowedEmailDomains => _allowedEmailDomains.AsReadOnly();

    /// <summary>
    /// Gets the protected service provider private key.
    /// </summary>
    public string? SpPrivateKeyProtected { get; private set; }

    /// <summary>
    /// Gets the service provider certificate.
    /// </summary>
    public string? SpCertificate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the provider can be used to sign in.
    /// </summary>
    public bool Enabled { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the identity provider connection.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="idpEntityId">The entity identifier.</param>
    /// <param name="idpSsoUrl">The single sign-on URL.</param>
    /// <param name="idpSloUrl">The single logout URL.</param>
    /// <param name="idpMetadataUrl">The metadata URL.</param>
    /// <param name="certificates">The signing certificates.</param>
    public void Connect(string name, string idpEntityId, string idpSsoUrl, string? idpSloUrl, string? idpMetadataUrl, IEnumerable<string> certificates)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(idpEntityId);
        ArgumentException.ThrowIfNullOrWhiteSpace(idpSsoUrl);
        ArgumentNullException.ThrowIfNull(certificates);
        Name = name.Trim();
        IdpEntityId = idpEntityId.Trim();
        IdpSsoUrl = idpSsoUrl.Trim();
        IdpSloUrl = Blank(idpSloUrl);
        IdpMetadataUrl = Blank(idpMetadataUrl);
        // Copied first: a caller that keeps the certificates passes "IdpCertificates", a view of this very list.
        string[] trusted = [.. certificates.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()).Distinct(StringComparer.Ordinal)];
        _idpCertificates.Clear();
        _idpCertificates.AddRange(trusted);
    }

    /// <summary>
    /// Sets the attributes that carry the e-mail address, the display name and the role.
    /// </summary>
    /// <param name="emailAttribute">The e-mail attribute.</param>
    /// <param name="nameAttribute">The name attribute.</param>
    /// <param name="roleAttribute">The role attribute.</param>
    public void MapAttributes(string? emailAttribute, string? nameAttribute, string? roleAttribute)
    {
        EmailAttribute = Blank(emailAttribute);
        NameAttribute = Blank(nameAttribute);
        RoleAttribute = Blank(roleAttribute);
    }

    /// <summary>
    /// Sets how roles are derived from the assertion.
    /// </summary>
    /// <param name="roleMappingJson">The role mapping.</param>
    /// <param name="defaultRole">The default role.</param>
    /// <param name="syncRoleOnLogin">Whether the role is synchronised at each sign-in.</param>
    /// <param name="jitProvisioning">Whether users are created just in time.</param>
    public void HandleRoles(string? roleMappingJson, string? defaultRole, bool syncRoleOnLogin, bool jitProvisioning)
    {
        RoleMappingJson = Blank(roleMappingJson);
        DefaultRole = Blank(defaultRole);
        SyncRoleOnLogin = syncRoleOnLogin;
        JitProvisioning = jitProvisioning;
    }

    /// <summary>
    /// Sets who may sign in and whether the provider is enabled.
    /// </summary>
    /// <param name="allowedEmailDomains">The allowed domains.</param>
    /// <param name="enabled">Whether the provider is enabled.</param>
    public void Allow(IEnumerable<string> allowedEmailDomains, bool enabled)
    {
        ArgumentNullException.ThrowIfNull(allowedEmailDomains);
        _allowedEmailDomains.Clear();
        _allowedEmailDomains.AddRange(allowedEmailDomains.Where(d => !string.IsNullOrWhiteSpace(d)).Select(d => d.Trim().ToLowerInvariant()).Distinct(StringComparer.Ordinal));
        Enabled = enabled;
    }

    /// <summary>
    /// Stores the service provider key pair.
    /// </summary>
    /// <param name="protectedPrivateKey">The protected private key, or <see langword="null"/> to clear it.</param>
    /// <param name="certificate">The certificate.</param>
    public void SetServiceProviderKey(string? protectedPrivateKey, string? certificate)
    {
        SpPrivateKeyProtected = Blank(protectedPrivateKey);
        SpCertificate = Blank(certificate);
    }

    /// <summary>
    /// Records a metadata refresh.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void MarkMetadataRefreshed(DateTime now) => MetadataRefreshedAt = now;

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
