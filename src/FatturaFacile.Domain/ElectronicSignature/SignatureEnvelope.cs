// <copyright file="SignatureEnvelope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>A document sent to its recipients for signature, with the rules that apply to the signature.</summary>
public sealed class SignatureEnvelope : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the kind of business document, see <see cref="SignableTypes"/>.</summary>
    public string SignableType { get; set; } = SignableTypes.Upload;

    /// <summary>Gets or sets the business document that is signed, when it is not an upload.</summary>
    public Guid? SignableId { get; set; }

    /// <summary>Gets or sets the public code printed on the signed document, used to verify it (XXXXX-XXXXX-XXXXX-XXXXX).</summary>
    public string VerificationCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject of the mails.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the message to the recipients.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets the tier required, see <see cref="SignatureLevels"/>.</summary>
    public string RequiredLevel { get; set; } = SignatureLevels.Fes;

    /// <summary>Gets or sets the legal framework, see <see cref="SignatureJurisdictions"/>.</summary>
    public string Jurisdiction { get; set; } = SignatureJurisdictions.Eidas;

    /// <summary>Gets or sets the routing, see <see cref="SignatureRoutingModes"/>.</summary>
    public string RoutingMode { get; set; } = SignatureRoutingModes.Sequential;

    /// <summary>Gets or sets the status, see <see cref="SignatureEnvelopeStatuses"/>.</summary>
    public string Status { get; set; } = SignatureEnvelopeStatuses.Draft;

    /// <summary>Gets or sets the configuration of the provider.</summary>
    public Guid? ProviderConfigId { get; set; }

    /// <summary>Gets or sets the engine, see <see cref="SignatureProviders"/>.</summary>
    public string Provider { get; set; } = SignatureProviders.Native;

    /// <summary>Gets or sets the language of the mails and of the certificate.</summary>
    public string Locale { get; set; } = "en";

    /// <summary>Gets or sets the format of the signed document: pades, cades or xades.</summary>
    public string DocumentFormat { get; set; } = "pades";

    /// <summary>Gets or sets the name of the file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the storage path of the original document.</summary>
    public string? OriginalPath { get; set; }

    /// <summary>Gets or sets the storage path of the working copy.</summary>
    public string? WorkingPath { get; set; }

    /// <summary>Gets or sets the storage path of the signed document.</summary>
    public string? SignedPath { get; set; }

    /// <summary>Gets or sets the SHA-256 of the original document.</summary>
    public string? OriginalSha256 { get; set; }

    /// <summary>Gets or sets the SHA-256 of the signed document.</summary>
    public string? SignedSha256 { get; set; }

    /// <summary>Gets or sets the identifier of the envelope at the provider.</summary>
    public string? ExternalId { get; set; }

    /// <summary>Gets or sets when the envelope was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets when the links expire.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Gets or sets when the last signature was made.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the last reminder was sent.</summary>
    public DateTime? LastReminderAt { get; set; }

    /// <summary>Gets or sets the JSON list of the reminder thresholds (days to the expiry) that were already served.</summary>
    public string? RemindersSentJson { get; set; }

    /// <summary>Gets or sets the JSON of the other facts (reminder days, amount, currency, template and sandbox flag).</summary>
    public string? MetadataJson { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
