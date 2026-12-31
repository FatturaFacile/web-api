// <copyright file="CustomsAssessmentDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>
/// An assessment decision as issued by customs ("customs_assessment_decisions"). Rows are append-only: a corrected
/// decision is a new row with a higher version.
/// </summary>
public sealed class CustomsAssessmentDecision : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration the decision belongs to.</summary>
    public Guid? DeclarationId { get; set; }

    /// <summary>Gets or sets the movement reference number.</summary>
    public string Mrn { get; set; } = string.Empty;

    /// <summary>Gets or sets the version of the decision.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the document type, see <see cref="CustomsAssessmentDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = CustomsAssessmentDocumentTypes.CustomsDuties;

    /// <summary>Gets or sets "import" or "export".</summary>
    public string Direction { get; set; } = CustomsDeclarationTypes.Import;

    /// <summary>Gets or sets the day of the document.</summary>
    public DateOnly DocumentDate { get; set; }

    /// <summary>Gets or sets the declaration number of the trader.</summary>
    public string? TraderDeclarationNumber { get; set; }

    /// <summary>Gets or sets the duty assessed.</summary>
    public decimal DutyAmount { get; set; }

    /// <summary>Gets or sets the VAT assessed.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the VAT base of the goods items.</summary>
    public decimal VatBaseAmount { get; set; }

    /// <summary>Gets or sets the VAT rate, when the goods items share one.</summary>
    public decimal? VatRate { get; set; }

    /// <summary>Gets or sets a value indicating whether the amount is not collected.</summary>
    public bool AmountNotCharged { get; set; }

    /// <summary>Gets or sets the path of the archived XML.</summary>
    public string XmlPath { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the XML.</summary>
    public string XmlSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the path of the archived PDF.</summary>
    public string? PdfPath { get; set; }

    /// <summary>Gets or sets the SHA-256 of the PDF.</summary>
    public string? PdfSha256 { get; set; }

    /// <summary>Gets or sets the path of the signed message.</summary>
    public string? EnvelopePath { get; set; }

    /// <summary>Gets or sets the SHA-256 of the signed message.</summary>
    public string? EnvelopeSha256 { get; set; }

    /// <summary>Gets or sets the outcome of the signature check, see <see cref="CustomsSignatureStatuses"/>.</summary>
    public string SignatureStatus { get; set; } = CustomsSignatureStatuses.NotSigned;

    /// <summary>Gets or sets the verification record as a JSON object.</summary>
    public string? SignatureReport { get; set; }

    /// <summary>Gets or sets the channel the decision came from, "upload" for a file.</summary>
    public string Gateway { get; set; } = string.Empty;

    /// <summary>Gets or sets when the decision was archived.</summary>
    public DateTime RetrievedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
