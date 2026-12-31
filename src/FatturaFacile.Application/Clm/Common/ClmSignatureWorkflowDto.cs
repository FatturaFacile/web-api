// <copyright file="ClmSignatureWorkflowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The e-signature workflow of a contract as the API returns it (Laravel "ClmSignatureWorkflowResource").
/// </summary>
/// <param name="Id">The workflow.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="ContractVersionId">The version that is signed.</param>
/// <param name="EnvelopeId">The envelope of the signature provider.</param>
/// <param name="GoverningLaw">The governing law.</param>
/// <param name="Jurisdiction">The signature jurisdiction.</param>
/// <param name="RequiresDoubleSignatureArt1341">Whether the second signature is needed.</param>
/// <param name="OnerousClauseIds">The onerous clauses.</param>
/// <param name="OnerousClauseSummary">The onerous clauses with their code and title.</param>
/// <param name="Status">The state.</param>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerEmail">The e-mail address of the signer.</param>
/// <param name="PrimarySignatureSignedAt">When the primary signature was recorded.</param>
/// <param name="PrimarySignatureHash">The hash of the primary signature.</param>
/// <param name="DoubleSignatureSignedAt">When the second signature was recorded.</param>
/// <param name="DoubleSignatureHash">The hash of the second signature.</param>
/// <param name="DoubleSignatureAcknowledgmentText">The text the signer approved.</param>
/// <param name="SentAt">When the contract was sent.</param>
/// <param name="CompletedAt">When the workflow was completed.</param>
public sealed record ClmSignatureWorkflowDto(
    Guid Id,
    Guid ContractId,
    Guid? ContractVersionId,
    Guid? EnvelopeId,
    string GoverningLaw,
    string Jurisdiction,
    [property: JsonPropertyName("requires_double_signature_art_1341")] bool RequiresDoubleSignatureArt1341,
    JsonElement OnerousClauseIds,
    JsonElement OnerousClauseSummary,
    string Status,
    string SignerName,
    string SignerEmail,
    DateTime? PrimarySignatureSignedAt,
    string? PrimarySignatureHash,
    DateTime? DoubleSignatureSignedAt,
    string? DoubleSignatureHash,
    string? DoubleSignatureAcknowledgmentText,
    DateTime? SentAt,
    DateTime? CompletedAt);
