// <copyright file="SafetyWaiver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Signed liability waiver of a ticket: the adult signer (who answers for the minors), the signature image, the legal text version
/// accepted, the evidence of the signing and the safety briefing given by an instructor.
/// </summary>
public sealed class SafetyWaiver : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest signer name.</summary>
    public const int SignerNameMaxLength = 150;

    /// <summary>Longest waiver version.</summary>
    public const int VersionMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="SafetyWaiver"/> class.
    /// </summary>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="signerFullName">The adult who signed.</param>
    /// <param name="signatureData">The signature image.</param>
    /// <param name="waiverVersionId">The version of the legal text.</param>
    /// <param name="signedAt">When it was signed.</param>
    public SafetyWaiver(Guid ticketId, string signerFullName, string signatureData, string waiverVersionId, DateTime signedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signerFullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(signatureData);
        ArgumentException.ThrowIfNullOrWhiteSpace(waiverVersionId);
        TicketId = ticketId;
        SignerFullName = signerFullName;
        SignatureData = signatureData;
        WaiverVersionId = waiverVersionId;
        SignedAt = signedAt;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; }

    /// <summary>Gets the adult who signed.</summary>
    public string SignerFullName { get; }

    /// <summary>Gets or sets the fiscal code of the signer.</summary>
    public string? SignerFiscalCode { get; set; }

    /// <summary>Gets or sets the phone of the signer.</summary>
    public string? SignerPhone { get; set; }

    /// <summary>Gets or sets the e-mail of the signer.</summary>
    public string? SignerEmail { get; set; }

    /// <summary>Gets or sets the birth date of the signer.</summary>
    public DateOnly? SignerBirthDate { get; set; }

    /// <summary>Gets or sets the height of the signer in centimetres.</summary>
    public decimal? SignerHeightCm { get; set; }

    /// <summary>Gets or sets the weight of the signer in kilograms.</summary>
    public decimal? SignerWeightKg { get; set; }

    /// <summary>Gets the signature image.</summary>
    public string SignatureData { get; }

    /// <summary>Gets or sets the IP address of the signing.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the user agent of the signing.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets the language of the signing.</summary>
    public string Locale { get; set; } = "it";

    /// <summary>Gets the version of the legal text.</summary>
    public string WaiverVersionId { get; }

    /// <summary>Gets or sets a value indicating whether the park rules were accepted.</summary>
    public bool AcceptedRules { get; set; }

    /// <summary>Gets when it was signed.</summary>
    public DateTime SignedAt { get; }

    /// <summary>Gets when the safety briefing was completed.</summary>
    public DateTime? BriefingCompletedAt { get; private set; }

    /// <summary>Gets the instructor who gave the briefing.</summary>
    public Guid? BriefingInstructorId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the safety briefing.</summary>
    /// <param name="instructorId">The instructor.</param>
    /// <param name="at">When it was given.</param>
    public void CompleteBriefing(Guid instructorId, DateTime at)
    {
        BriefingCompletedAt = at;
        BriefingInstructorId = instructorId;
    }
}
