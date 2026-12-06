// <copyright file="UpsertSamlProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Creates or updates the SAML provider of the current tenant. The identity provider values come from the metadata
/// (URL or XML) and can be overridden field by field.
/// </summary>
public sealed record UpsertSamlProviderCommand : ICommand<SamlProviderDto>, ITransactionalRequest
{
    /// <summary>Gets the display name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the metadata URL.</summary>
    public Optional<string?> IdpMetadataUrl { get; init; }

    /// <summary>Gets the metadata document.</summary>
    public Optional<string?> IdpMetadataXml { get; init; }

    /// <summary>Gets the identity provider entity identifier.</summary>
    public Optional<string?> IdpEntityId { get; init; }

    /// <summary>Gets the identity provider single sign-on URL.</summary>
    public Optional<string?> IdpSsoUrl { get; init; }

    /// <summary>Gets the identity provider single logout URL.</summary>
    public Optional<string?> IdpSloUrl { get; init; }

    /// <summary>Gets the trusted signing certificates.</summary>
    public Optional<IReadOnlyList<string>?> IdpCertificates { get; init; }

    /// <summary>Gets the e-mail attribute.</summary>
    public Optional<string?> EmailAttribute { get; init; }

    /// <summary>Gets the name attribute.</summary>
    public Optional<string?> NameAttribute { get; init; }

    /// <summary>Gets the role attribute.</summary>
    public Optional<string?> RoleAttribute { get; init; }

    /// <summary>Gets the role mapping.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> RoleMapping { get; init; }

    /// <summary>Gets the default role.</summary>
    public Optional<string?> DefaultRole { get; init; }

    /// <summary>Gets a value indicating whether roles are synchronized at every sign-in.</summary>
    public Optional<bool?> SyncRoleOnLogin { get; init; }

    /// <summary>Gets a value indicating whether users are provisioned just in time.</summary>
    public Optional<bool?> JitProvisioning { get; init; }

    /// <summary>Gets the allowed e-mail domains.</summary>
    public Optional<IReadOnlyList<string>?> AllowedEmailDomains { get; init; }

    /// <summary>Gets the service provider private key (PEM); an explicit null clears it.</summary>
    public Optional<string?> SpPrivateKey { get; init; }

    /// <summary>Gets the service provider certificate (PEM).</summary>
    public Optional<string?> SpCertificate { get; init; }

    /// <summary>Gets a value indicating whether the provider is enabled.</summary>
    public Optional<bool?> Enabled { get; init; }
}
