// <copyright file="ClmSignatureRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// What a contract is sent for e-signature with.
/// </summary>
/// <param name="ContractVersionId">The version that is signed, or null.</param>
/// <param name="EnvelopeId">The envelope of the signature provider, or null.</param>
/// <param name="GoverningLaw">The governing law of the contract.</param>
/// <param name="Jurisdiction">The signature jurisdiction, see <see cref="ClmSignatureJurisdictions"/>.</param>
/// <param name="RequiresDoubleSignatureArt1341">Whether the second signature of Articles 1341 and 1342 is needed.</param>
/// <param name="OnerousClauseIdsJson">The onerous clauses as a JSON array of identifiers, or null.</param>
/// <param name="OnerousClauseSummaryJson">The onerous clauses as a JSON array of objects, or null.</param>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerEmail">The e-mail address of the signer.</param>
/// <param name="SentAt">The UTC instant.</param>
public sealed record ClmSignatureRequest(
    Guid? ContractVersionId,
    Guid? EnvelopeId,
    string GoverningLaw,
    string Jurisdiction,
    bool RequiresDoubleSignatureArt1341,
    string? OnerousClauseIdsJson,
    string? OnerousClauseSummaryJson,
    string SignerName,
    string SignerEmail,
    DateTime SentAt);
