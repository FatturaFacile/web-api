// <copyright file="UsTaxExemptionCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A sales tax exemption certificate of a customer (table "us_tax_exemption_certificates", Laravel
/// "UsTaxExemptionCertificate"): the customer buys tax free in a state, or in one jurisdiction of it, while the certificate is
/// active and inside its period.
/// </summary>
public sealed class UsTaxExemptionCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the certificate number.
    /// </summary>
    public const int NumberMaxLength = 60;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsTaxExemptionCertificate"/> class.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="state">The two letter state code.</param>
    /// <param name="certificateNumber">The number of the certificate.</param>
    /// <param name="issuedOn">The day the certificate was issued.</param>
    /// <exception cref="ArgumentException">The state is not valid or the number is blank.</exception>
    public UsTaxExemptionCertificate(Guid contactId, string state, string certificateNumber, DateOnly issuedOn)
    {
        ContactId = contactId;
        State = UsTaxVocabulary.NormalizeState(state);
        Revise(jurisdictionId: null, certificateNumber, UsTaxVocabulary.ReasonResale, issuedOn, expiresOn: null, isActive: true, notes: null);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer; it never changes.
    /// </summary>
    public Guid ContactId { get; }

    /// <summary>
    /// Gets the two letter state code, upper case; it never changes.
    /// </summary>
    public string State { get; }

    /// <summary>
    /// Gets the jurisdiction the certificate is limited to; <see langword="null"/> for the whole state.
    /// </summary>
    public Guid? JurisdictionId { get; private set; }

    /// <summary>
    /// Gets the number of the certificate.
    /// </summary>
    public string CertificateNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the reason of the exemption.
    /// </summary>
    public string Reason { get; private set; } = UsTaxVocabulary.ReasonResale;

    /// <summary>
    /// Gets the day the certificate was issued.
    /// </summary>
    public DateOnly IssuedOn { get; private set; }

    /// <summary>
    /// Gets the day the certificate expires; <see langword="null"/> when it does not.
    /// </summary>
    public DateOnly? ExpiresOn { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the certificate can be used.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the changeable attributes of the certificate.
    /// </summary>
    /// <param name="jurisdictionId">The jurisdiction the certificate is limited to, or <see langword="null"/>.</param>
    /// <param name="certificateNumber">The number of the certificate.</param>
    /// <param name="reason">The reason (see <see cref="UsTaxVocabulary.Reasons"/>).</param>
    /// <param name="issuedOn">The day the certificate was issued.</param>
    /// <param name="expiresOn">The day it expires, or <see langword="null"/>.</param>
    /// <param name="isActive">Whether the certificate can be used.</param>
    /// <param name="notes">The notes.</param>
    /// <exception cref="ArgumentException">The reason is not supported or the number is blank.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The certificate expires before it is issued.</exception>
    public void Revise(Guid? jurisdictionId, string certificateNumber, string reason, DateOnly issuedOn, DateOnly? expiresOn, bool isActive, string? notes)
    {
        if (!UsTaxVocabulary.IsReason(reason))
        {
            throw new ArgumentException("The reason is not supported.", nameof(reason));
        }

        if (expiresOn is { } end && end < issuedOn)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresOn), expiresOn, "The certificate cannot expire before it is issued.");
        }

        CertificateNumber = CatalogText.Required(certificateNumber, NumberMaxLength, nameof(certificateNumber));
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        JurisdictionId = jurisdictionId;
        Reason = reason;
        IssuedOn = issuedOn;
        ExpiresOn = expiresOn;
        IsActive = isActive;
    }

    /// <summary>
    /// Determines whether the certificate exempts a jurisdiction on a day.
    /// </summary>
    /// <param name="day">The day of the sale.</param>
    /// <param name="jurisdictionId">The jurisdiction.</param>
    /// <returns><see langword="true"/> when the certificate is active, inside its period and covers the jurisdiction.</returns>
    public bool Exempts(DateOnly day, Guid jurisdictionId) =>
        IsActive && IsInPeriod(day) && Covers(jurisdictionId);

    private bool IsInPeriod(DateOnly day) => IssuedOn <= day && (ExpiresOn is null || ExpiresOn >= day);

    private bool Covers(Guid jurisdictionId) => JurisdictionId is null || JurisdictionId == jurisdictionId;
}
