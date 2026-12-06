// <copyright file="SamlProviderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// The SAML provider of a tenant as shown to administrators. The service provider signing key is never returned.
/// </summary>
public sealed record SamlProviderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the identity provider entity identifier.</summary>
    public string IdpEntityId { get; init; } = string.Empty;

    /// <summary>Gets the identity provider single sign-on URL.</summary>
    public string IdpSsoUrl { get; init; } = string.Empty;

    /// <summary>Gets the identity provider single logout URL.</summary>
    public string? IdpSloUrl { get; init; }

    /// <summary>Gets the number of trusted signing certificates.</summary>
    public int IdpCertificatesCount { get; init; }

    /// <summary>Gets the metadata URL.</summary>
    public string? IdpMetadataUrl { get; init; }

    /// <summary>Gets the moment the metadata was last refreshed.</summary>
    public DateTime? MetadataRefreshedAt { get; init; }

    /// <summary>Gets the attribute that carries the e-mail address.</summary>
    public string? EmailAttribute { get; init; }

    /// <summary>Gets the attribute that carries the display name.</summary>
    public string? NameAttribute { get; init; }

    /// <summary>Gets the attribute that carries the roles.</summary>
    public string? RoleAttribute { get; init; }

    /// <summary>Gets the external value to tenant role mapping.</summary>
    public IReadOnlyDictionary<string, string> RoleMapping { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the default role.</summary>
    public string? DefaultRole { get; init; }

    /// <summary>Gets a value indicating whether the role is refreshed at every sign-in.</summary>
    public bool SyncRoleOnLogin { get; init; }

    /// <summary>Gets a value indicating whether unknown users are created.</summary>
    public bool JitProvisioning { get; init; }

    /// <summary>Gets the e-mail domains allowed to sign in.</summary>
    public IReadOnlyList<string> AllowedEmailDomains { get; init; } = [];

    /// <summary>Gets a value indicating whether a service provider signing key is stored.</summary>
    public bool HasSpSigningKey { get; init; }

    /// <summary>Gets a value indicating whether the provider is enabled.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets a value indicating whether the provider can sign users in.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets the service provider endpoints to register at the identity provider.</summary>
    public required SamlServiceProviderUrls Sp { get; init; }

    /// <summary>
    /// Projects a provider.
    /// </summary>
    /// <param name="provider">The entity.</param>
    /// <param name="urls">The service provider endpoints.</param>
    /// <returns>The DTO.</returns>
    public static SamlProviderDto From(SamlProvider provider, SamlServiceProviderUrls urls)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(urls);
        return new SamlProviderDto
        {
            Id = provider.Id,
            Name = provider.Name,
            IdpEntityId = provider.IdpEntityId,
            IdpSsoUrl = provider.IdpSsoUrl,
            IdpSloUrl = provider.IdpSloUrl,
            IdpCertificatesCount = provider.IdpCertificates.Count,
            IdpMetadataUrl = provider.IdpMetadataUrl,
            MetadataRefreshedAt = provider.MetadataRefreshedAt,
            EmailAttribute = provider.EmailAttribute,
            NameAttribute = provider.NameAttribute,
            RoleAttribute = provider.RoleAttribute,
            RoleMapping = SsoRoleMapping.Parse(provider.RoleMappingJson),
            DefaultRole = provider.DefaultRole,
            SyncRoleOnLogin = provider.SyncRoleOnLogin,
            JitProvisioning = provider.JitProvisioning,
            AllowedEmailDomains = provider.AllowedEmailDomains,
            HasSpSigningKey = !string.IsNullOrEmpty(provider.SpPrivateKeyProtected),
            Enabled = provider.Enabled,
            Ready = provider.IdpCertificates.Count > 0 && provider.AllowedEmailDomains.Count > 0,
            Sp = urls,
        };
    }
}
