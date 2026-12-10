// <copyright file="ClmSignatureWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The e-signature workflow of a contract (table "clm_contract_signatures"): the primary signature and, when onerous clauses
/// need it, the second signature of Articles 1341 and 1342 of the Italian Civil Code.
/// </summary>
public sealed class ClmSignatureWorkflow : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ClmSignatureWorkflow"/> class, waiting for the primary signature.
    /// </summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="request">What the contract is sent with.</param>
    public ClmSignatureWorkflow(Guid contractId, ClmSignatureRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ContractId = contractId;
        ContractVersionId = request.ContractVersionId;
        EnvelopeId = request.EnvelopeId;
        GoverningLaw = CatalogText.Required(request.GoverningLaw, 24, nameof(request));
        Jurisdiction = CatalogText.Required(request.Jurisdiction, 20, nameof(request));
        RequiresDoubleSignatureArt1341 = request.RequiresDoubleSignatureArt1341;
        OnerousClauseIds = request.OnerousClauseIdsJson;
        OnerousClauseSummary = request.OnerousClauseSummaryJson;
        SignerName = CatalogText.Required(request.SignerName, ClmContractAgreement.TitleMaxLength, nameof(request));
        SignerEmail = CatalogText.Required(request.SignerEmail, ClmContractAgreement.TitleMaxLength, nameof(request));
        SentAt = request.SentAt;
    }

    /// <summary>Initializes a new instance of the <see cref="ClmSignatureWorkflow"/> class for the persistence layer.</summary>
    private ClmSignatureWorkflow()
    {
        GoverningLaw = string.Empty;
        Jurisdiction = string.Empty;
        SignerName = string.Empty;
        SignerEmail = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; }

    /// <summary>Gets the version that is signed.</summary>
    public Guid? ContractVersionId { get; }

    /// <summary>Gets the envelope of the signature provider.</summary>
    public Guid? EnvelopeId { get; }

    /// <summary>Gets the governing law of the contract.</summary>
    public string GoverningLaw { get; }

    /// <summary>Gets the signature jurisdiction.</summary>
    public string Jurisdiction { get; }

    /// <summary>Gets a value indicating whether the second signature of Articles 1341 and 1342 is needed.</summary>
    public bool RequiresDoubleSignatureArt1341 { get; }

    /// <summary>Gets the onerous clauses as a JSON array of identifiers.</summary>
    public string? OnerousClauseIds { get; }

    /// <summary>Gets the onerous clauses as a JSON array of objects with the identifier, the code and the title.</summary>
    public string? OnerousClauseSummary { get; }

    /// <summary>Gets the state, see <see cref="ClmSignatureStatuses"/>.</summary>
    public string Status { get; private set; } = ClmSignatureStatuses.PendingSignature;

    /// <summary>Gets the name of the signer.</summary>
    public string SignerName { get; }

    /// <summary>Gets the e-mail address of the signer.</summary>
    public string SignerEmail { get; }

    /// <summary>Gets when the primary signature was recorded.</summary>
    public DateTime? PrimarySignatureSignedAt { get; private set; }

    /// <summary>Gets the hash that seals the primary signature.</summary>
    public string? PrimarySignatureHash { get; private set; }

    /// <summary>Gets when the second signature was recorded.</summary>
    public DateTime? DoubleSignatureSignedAt { get; private set; }

    /// <summary>Gets the hash that seals the second signature.</summary>
    public string? DoubleSignatureHash { get; private set; }

    /// <summary>Gets the acknowledgment text of the second signature.</summary>
    public string? DoubleSignatureAcknowledgmentText { get; private set; }

    /// <summary>Gets when the contract was sent for signature.</summary>
    public DateTime? SentAt { get; private set; }

    /// <summary>Gets when every needed signature was recorded.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets a value indicating whether the workflow still waits for a signature.</summary>
    public bool IsOpen => string.Equals(Status, ClmSignatureStatuses.PendingSignature, StringComparison.Ordinal)
        || string.Equals(Status, ClmSignatureStatuses.PrimarySigned, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the primary signature.</summary>
    /// <param name="signedAt">The UTC instant.</param>
    /// <param name="hash">The hash that seals the signature.</param>
    public void RecordPrimary(DateTime signedAt, string hash)
    {
        PrimarySignatureSignedAt = signedAt;
        PrimarySignatureHash = CatalogText.Required(hash, 64, nameof(hash));
        if (RequiresDoubleSignatureArt1341)
        {
            Status = ClmSignatureStatuses.PrimarySigned;
            return;
        }

        Status = ClmSignatureStatuses.Completed;
        CompletedAt = signedAt;
    }

    /// <summary>Records the second signature of Articles 1341 and 1342, which completes the workflow.</summary>
    /// <param name="signedAt">The UTC instant.</param>
    /// <param name="hash">The hash that seals the signature.</param>
    /// <param name="acknowledgmentText">The text the signer approved.</param>
    public void RecordDouble(DateTime signedAt, string hash, string acknowledgmentText)
    {
        DoubleSignatureSignedAt = signedAt;
        DoubleSignatureHash = CatalogText.Required(hash, 64, nameof(hash));
        DoubleSignatureAcknowledgmentText = CatalogText.Required(acknowledgmentText, int.MaxValue, nameof(acknowledgmentText));
        Status = ClmSignatureStatuses.Completed;
        CompletedAt = signedAt;
    }
}
