// <copyright file="ClmContractAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// A contract of the contract lifecycle management module (table "clm_contract_agreements"): its terms, its notice deadline,
/// its signature and its indexation. Its clauses, obligations, versions, links and signature workflows are separate rows.
/// </summary>
public sealed class ClmContractAgreement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest contract number.</summary>
    public const int NumberMaxLength = 64;

    /// <summary>Longest title and counterparty name.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>Longest description.</summary>
    public const int DescriptionMaxLength = 5000;

    /// <summary>Longest protocol reference of a termination notice.</summary>
    public const int ProtocolMaxLength = 120;

    /// <summary>The number of decimals of the amounts.</summary>
    public const int AmountScale = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClmContractAgreement"/> class as a draft.
    /// </summary>
    /// <param name="terms">The terms.</param>
    public ClmContractAgreement(ClmContractTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        ContractNumber = string.Empty;
        Title = string.Empty;
        CounterpartyType = string.Empty;
        Category = string.Empty;
        RenewalType = string.Empty;
        Currency = string.Empty;
        IndexationRule = string.Empty;
        GoverningLaw = string.Empty;
        Apply(terms);
        Status = ClmContractStatuses.Draft;
        CurrentVersionNumber = 1;
    }

    /// <summary>Initializes a new instance of the <see cref="ClmContractAgreement"/> class for the persistence layer.</summary>
    private ClmContractAgreement()
    {
        ContractNumber = string.Empty;
        Title = string.Empty;
        CounterpartyType = string.Empty;
        Category = string.Empty;
        RenewalType = string.Empty;
        Currency = string.Empty;
        IndexationRule = string.Empty;
        GoverningLaw = string.Empty;
        Status = ClmContractStatuses.Draft;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the legal entity that signs.</summary>
    public Guid? LegalEntityId { get; private set; }

    /// <summary>Gets the contract number, unique in the company.</summary>
    public string ContractNumber { get; private set; }

    /// <summary>Gets the title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the kind of counterparty.</summary>
    public string CounterpartyType { get; private set; }

    /// <summary>Gets the counterparty record.</summary>
    public Guid? CounterpartyId { get; private set; }

    /// <summary>Gets the counterparty name.</summary>
    public string? CounterpartyName { get; private set; }

    /// <summary>Gets the category.</summary>
    public string Category { get; private set; }

    /// <summary>Gets the first day of the contract.</summary>
    public DateOnly EffectiveDate { get; private set; }

    /// <summary>Gets the end of the current term.</summary>
    public DateOnly? InitialEndDate { get; private set; }

    /// <summary>Gets the renewal type.</summary>
    public string RenewalType { get; private set; }

    /// <summary>Gets the months a renewal adds.</summary>
    public int? RenewalTermMonths { get; private set; }

    /// <summary>Gets the days of notice before the end of the term.</summary>
    public int TerminationNoticeDays { get; private set; }

    /// <summary>Gets the last day a termination notice is valid.</summary>
    public DateOnly? LastValidCancellationDate { get; private set; }

    /// <summary>Gets the total value.</summary>
    public decimal TotalContractValue { get; private set; }

    /// <summary>Gets the value consumed through the linked records.</summary>
    public decimal ConsumedContractValue { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; private set; }

    /// <summary>Gets the indexation rule.</summary>
    public string IndexationRule { get; private set; }

    /// <summary>Gets the indexation percentage.</summary>
    public decimal? IndexationPercentage { get; private set; }

    /// <summary>Gets when the contract was last indexed.</summary>
    public DateTime? LastIndexedAt { get; private set; }

    /// <summary>Gets the next indexation day.</summary>
    public DateOnly? NextIndexationDate { get; private set; }

    /// <summary>Gets the lifecycle state.</summary>
    public string Status { get; private set; }

    /// <summary>Gets a value indicating whether the contract needs the second signature of Articles 1341 and 1342.</summary>
    public bool RequiresDoubleSignatureArt1341 { get; private set; }

    /// <summary>Gets the governing law.</summary>
    public string GoverningLaw { get; private set; }

    /// <summary>Gets the user who owns the contract.</summary>
    public Guid? OwnerUserId { get; private set; }

    /// <summary>Gets the document of the document management system, when there is one.</summary>
    public Guid? DmsDocumentId { get; private set; }

    /// <summary>Gets the e-signature envelope, when a provider created one.</summary>
    public Guid? SignatureEnvelopeId { get; private set; }

    /// <summary>Gets when the primary signature was recorded.</summary>
    public DateTime? PrimarySignedAt { get; private set; }

    /// <summary>Gets when the second signature of Articles 1341 and 1342 was recorded.</summary>
    public DateTime? DoubleSignatureArt1341SignedAt { get; private set; }

    /// <summary>Gets the day the termination notice was sent.</summary>
    public DateOnly? NoticeSentDate { get; private set; }

    /// <summary>Gets how the termination notice was sent.</summary>
    public string? NoticeMethod { get; private set; }

    /// <summary>Gets the protocol reference of the termination notice.</summary>
    public string? NoticeProtocolReference { get; private set; }

    /// <summary>Gets the attachment of the termination notice.</summary>
    public Guid? NoticeAttachmentId { get; private set; }

    /// <summary>Gets a value indicating whether the termination notice was sent after the deadline.</summary>
    public bool NoticeIsLate { get; private set; }

    /// <summary>Gets the number of the latest version snapshot.</summary>
    public int CurrentVersionNumber { get; private set; }

    /// <summary>Gets the free metadata as a JSON object.</summary>
    public string? MetadataJson { get; private set; }

    /// <summary>Gets the value that is left to consume, never below zero.</summary>
    public decimal RemainingValue => Math.Max(0m, TotalContractValue - ConsumedContractValue);

    /// <summary>Gets the share of the total value that was consumed, in percent, between 0 and 100.</summary>
    public decimal BurnDownPercentage =>
        TotalContractValue <= 0m ? 0m : Math.Round(Math.Min(100m, ConsumedContractValue / TotalContractValue * 100m), 2, MidpointRounding.AwayFromZero);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the terms and recalculates the notice deadline.</summary>
    /// <param name="terms">The terms.</param>
    public void ApplyTerms(ClmContractTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Apply(terms);
    }

    /// <summary>Changes the lifecycle state.</summary>
    /// <param name="status">The state, see <see cref="ClmContractStatuses"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The state is not one of <see cref="ClmContractStatuses"/>.</exception>
    public void ChangeStatus(string status) =>
        Status = ClmContractStatuses.All.Contains(status, StringComparer.Ordinal)
            ? status
            : throw new ArgumentOutOfRangeException(nameof(status), status, "The status is not accepted.");

    /// <summary>Records the number of the latest version snapshot.</summary>
    /// <param name="versionNumber">The version number.</param>
    public void RecordVersion(int versionNumber) => CurrentVersionNumber = versionNumber;

    /// <summary>Links the document of the document management system.</summary>
    /// <param name="documentId">The document.</param>
    public void LinkDmsDocument(Guid documentId) => DmsDocumentId = documentId;

    /// <summary>Replaces the value consumed through the linked records.</summary>
    /// <param name="consumed">The consumed value.</param>
    public void SetConsumedValue(decimal consumed) => ConsumedContractValue = Math.Round(Math.Max(0m, consumed), AmountScale, MidpointRounding.AwayFromZero);

    /// <summary>Sends the contract for e-signature.</summary>
    /// <param name="requiresDoubleSignature">Whether the second signature of Articles 1341 and 1342 is needed.</param>
    /// <param name="envelopeId">The envelope of the signature provider, or null.</param>
    public void SendForSignature(bool requiresDoubleSignature, Guid? envelopeId)
    {
        Status = ClmContractStatuses.PendingSignature;
        RequiresDoubleSignatureArt1341 = requiresDoubleSignature;
        SignatureEnvelopeId = envelopeId;
    }

    /// <summary>Records the primary signature: the contract becomes active unless the second signature is still due.</summary>
    /// <param name="signedAt">The UTC instant.</param>
    /// <param name="requiresDoubleSignature">Whether the workflow still waits for the second signature.</param>
    public void RecordPrimarySignature(DateTime signedAt, bool requiresDoubleSignature)
    {
        PrimarySignedAt = signedAt;
        Status = requiresDoubleSignature ? ClmContractStatuses.PendingSignature : ClmContractStatuses.Active;
    }

    /// <summary>Records the second signature of Articles 1341 and 1342: the contract becomes active.</summary>
    /// <param name="signedAt">The UTC instant.</param>
    public void RecordDoubleSignature(DateTime signedAt)
    {
        DoubleSignatureArt1341SignedAt = signedAt;
        Status = ClmContractStatuses.Active;
    }

    /// <summary>Records the termination notice.</summary>
    /// <param name="sentDate">The day the notice was sent.</param>
    /// <param name="method">How the notice was sent, see <see cref="ClmNoticeMethods"/>.</param>
    /// <param name="protocolReference">The protocol reference, or null.</param>
    /// <param name="attachmentId">The attachment, or null.</param>
    /// <param name="isLate">Whether the notice is after the cancellation deadline.</param>
    public void RecordTerminationNotice(DateOnly sentDate, string method, string? protocolReference, Guid? attachmentId, bool isLate)
    {
        NoticeSentDate = sentDate;
        NoticeMethod = CatalogText.Required(method, 40, nameof(method));
        NoticeProtocolReference = CatalogText.Optional(protocolReference, ProtocolMaxLength, nameof(protocolReference));
        NoticeAttachmentId = attachmentId;
        NoticeIsLate = isLate;
        Status = ClmContractStatuses.NoticeGiven;
    }

    /// <summary>Renews the contract for a new term and applies the indexation.</summary>
    /// <param name="newEndDate">The end of the new term.</param>
    /// <param name="newTotalValue">The indexed total value.</param>
    /// <param name="appliedPercentage">The applied percentage, or null when the contract is not indexed.</param>
    /// <param name="indexedAt">The UTC instant of the indexation.</param>
    /// <param name="nextIndexationDate">The next indexation day, or null to keep the stored one.</param>
    public void Renew(DateOnly newEndDate, decimal newTotalValue, decimal? appliedPercentage, DateTime indexedAt, DateOnly? nextIndexationDate)
    {
        InitialEndDate = newEndDate;
        LastValidCancellationDate = ClmCancellationDeadline.Calculate(newEndDate, TerminationNoticeDays, RenewalType);
        TotalContractValue = Math.Round(newTotalValue, AmountScale, MidpointRounding.AwayFromZero);
        if (appliedPercentage is { } percentage)
        {
            IndexationPercentage = Math.Round(percentage, AmountScale, MidpointRounding.AwayFromZero);
            LastIndexedAt = indexedAt;
            NextIndexationDate = nextIndexationDate ?? NextIndexationDate;
        }
        else
        {
            IndexationPercentage = null;
        }

        Status = ClmContractStatuses.Active;
    }

    private static string Known(string value, IReadOnlyList<string> allowed, string parameterName) =>
        allowed.Contains(value, StringComparer.Ordinal) ? value : throw new ArgumentOutOfRangeException(parameterName, value, "The value is not accepted.");

    private void Apply(ClmContractTerms terms)
    {
        LegalEntityId = terms.LegalEntityId;
        ContractNumber = CatalogText.Required(terms.ContractNumber, NumberMaxLength, nameof(terms));
        Title = CatalogText.Required(terms.Title, TitleMaxLength, nameof(terms));
        Description = CatalogText.Optional(terms.Description, DescriptionMaxLength, nameof(terms));
        CounterpartyType = Known(terms.CounterpartyType, ClmCounterpartyTypes.All, nameof(terms));
        CounterpartyId = terms.CounterpartyId;
        CounterpartyName = CatalogText.Optional(terms.CounterpartyName, TitleMaxLength, nameof(terms));
        Category = Known(terms.Category, ClmContractCategories.All, nameof(terms));
        EffectiveDate = terms.EffectiveDate;
        InitialEndDate = terms.InitialEndDate;
        RenewalType = Known(terms.RenewalType, ClmRenewalTypes.All, nameof(terms));
        RenewalTermMonths = terms.RenewalTermMonths;
        TerminationNoticeDays = Math.Max(0, terms.TerminationNoticeDays);
        TotalContractValue = Math.Round(terms.TotalContractValue, AmountScale, MidpointRounding.AwayFromZero);
        Currency = CatalogText.Required(terms.Currency, 3, nameof(terms)).ToUpperInvariant();
        IndexationRule = Known(terms.IndexationRule, ClmIndexationRules.All, nameof(terms));
        IndexationPercentage = terms.IndexationPercentage is { } percentage ? Math.Round(percentage, AmountScale, MidpointRounding.AwayFromZero) : null;
        NextIndexationDate = terms.NextIndexationDate;
        GoverningLaw = Known(terms.GoverningLaw, ClmGoverningLaws.All, nameof(terms));
        OwnerUserId = terms.OwnerUserId;
        RequiresDoubleSignatureArt1341 = terms.RequiresDoubleSignatureArt1341;
        MetadataJson = terms.MetadataJson;
        LastValidCancellationDate = ClmCancellationDeadline.Calculate(InitialEndDate, TerminationNoticeDays, RenewalType);
    }
}
