// <copyright file="ClmContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// A contract as the API returns it (Laravel "ClmContractResource"). The values are decimal strings with four decimals; the
/// owner name, the counts and the related rows are sent only when the answer loaded them.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="TenantId">The company.</param>
/// <param name="LegalEntityId">The legal entity that signs.</param>
/// <param name="ContractNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="CounterpartyType">The kind of counterparty.</param>
/// <param name="CounterpartyId">The counterparty record.</param>
/// <param name="CounterpartyName">The counterparty name.</param>
/// <param name="Category">The category.</param>
/// <param name="EffectiveDate">The first day.</param>
/// <param name="InitialEndDate">The end of the current term.</param>
/// <param name="RenewalType">The renewal type.</param>
/// <param name="RenewalTermMonths">The months a renewal adds.</param>
/// <param name="TerminationNoticeDays">The days of notice.</param>
/// <param name="LastValidCancellationDate">The last day a termination notice is valid.</param>
/// <param name="DaysUntilCancellationDeadline">The days left to the deadline.</param>
/// <param name="RadarBucket">The radar bucket.</param>
/// <param name="TotalContractValue">The total value.</param>
/// <param name="ConsumedContractValue">The consumed value.</param>
/// <param name="RemainingValue">The value left.</param>
/// <param name="BurnDownPercentage">The share of the value consumed, in percent.</param>
/// <param name="Currency">The currency.</param>
/// <param name="IndexationRule">The indexation rule.</param>
/// <param name="IndexationPercentage">The indexation percentage.</param>
/// <param name="LastIndexedAt">When the contract was last indexed.</param>
/// <param name="NextIndexationDate">The next indexation day.</param>
/// <param name="Status">The state.</param>
/// <param name="RequiresDoubleSignatureArt1341">Whether the second signature is needed.</param>
/// <param name="GoverningLaw">The governing law.</param>
/// <param name="OwnerUserId">The owner.</param>
/// <param name="DmsDocumentId">The document of the document management system.</param>
/// <param name="SignatureEnvelopeId">The e-signature envelope.</param>
/// <param name="PrimarySignedAt">When the primary signature was recorded.</param>
/// <param name="DoubleSignatureArt1341SignedAt">When the second signature was recorded.</param>
/// <param name="NoticeSentDate">The day the termination notice was sent.</param>
/// <param name="NoticeMethod">How the notice was sent.</param>
/// <param name="NoticeProtocolReference">The protocol reference of the notice.</param>
/// <param name="NoticeAttachmentId">The attachment of the notice.</param>
/// <param name="NoticeIsLate">Whether the notice was sent after the deadline.</param>
/// <param name="CurrentVersionNumber">The number of the latest version.</param>
/// <param name="CreatedAt">When the contract was created.</param>
/// <param name="UpdatedAt">When the contract last changed.</param>
public sealed record ClmContractDto(
    Guid Id,
    Guid? TenantId,
    Guid? LegalEntityId,
    string ContractNumber,
    string Title,
    string? Description,
    string CounterpartyType,
    Guid? CounterpartyId,
    string? CounterpartyName,
    string Category,
    DateOnly EffectiveDate,
    DateOnly? InitialEndDate,
    string RenewalType,
    int? RenewalTermMonths,
    int TerminationNoticeDays,
    DateOnly? LastValidCancellationDate,
    int? DaysUntilCancellationDeadline,
    string? RadarBucket,
    string TotalContractValue,
    string ConsumedContractValue,
    string RemainingValue,
    decimal BurnDownPercentage,
    string Currency,
    string IndexationRule,
    string? IndexationPercentage,
    DateTime? LastIndexedAt,
    DateOnly? NextIndexationDate,
    string Status,
    [property: JsonPropertyName("requires_double_signature_art_1341")] bool RequiresDoubleSignatureArt1341,
    string GoverningLaw,
    Guid? OwnerUserId,
    Guid? DmsDocumentId,
    Guid? SignatureEnvelopeId,
    DateTime? PrimarySignedAt,
    [property: JsonPropertyName("double_signature_art_1341_signed_at")] DateTime? DoubleSignatureArt1341SignedAt,
    DateOnly? NoticeSentDate,
    string? NoticeMethod,
    string? NoticeProtocolReference,
    Guid? NoticeAttachmentId,
    bool NoticeIsLate,
    int CurrentVersionNumber,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>Gets the name of the owner.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OwnerName { get; init; }

    /// <summary>Gets the number of obligations; only the list sends it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ObligationsCount { get; init; }

    /// <summary>Gets the number of clauses.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ClausesCount { get; init; }

    /// <summary>Gets the number of linked records; only the list sends it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LinkedRecordsCount { get; init; }

    /// <summary>Gets the clauses.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ClmContractClauseDto>? Clauses { get; init; }

    /// <summary>Gets the obligations.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ClmObligationDto>? Obligations { get; init; }

    /// <summary>Gets the versions, newest first.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ClmVersionDto>? Versions { get; init; }

    /// <summary>Gets the linked records.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ClmLinkedRecordDto>? LinkedRecords { get; init; }

    /// <summary>Gets the signature workflows, newest first.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ClmSignatureWorkflowDto>? SignatureWorkflows { get; init; }
}
