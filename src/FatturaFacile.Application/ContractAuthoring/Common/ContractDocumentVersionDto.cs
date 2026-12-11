// <copyright file="ContractDocumentVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A version of the text of a contract as the API returns it (Laravel "DocumentVersionResource").
/// </summary>
/// <param name="Id">The version.</param>
/// <param name="ContractKind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="VersionNo">The number of the version.</param>
/// <param name="Source">Where the text comes from: edit, template or counterparty.</param>
/// <param name="TemplateId">The template the text was assembled from.</param>
/// <param name="RoundId">The negotiation round that was open when the text was stored.</param>
/// <param name="AuthorId">The user who stored the text.</param>
/// <param name="Notes">The notes.</param>
/// <param name="BodyHash">The SHA-256 of the text.</param>
/// <param name="Body">The text.</param>
/// <param name="OpenComments">The number of open review comments (the list only), or null.</param>
/// <param name="CreatedAt">When the version was stored.</param>
public sealed record ContractDocumentVersionDto(
    Guid Id,
    string ContractKind,
    Guid ContractId,
    int VersionNo,
    string Source,
    Guid? TemplateId,
    Guid? RoundId,
    Guid? AuthorId,
    string? Notes,
    string BodyHash,
    string Body,
    int? OpenComments,
    DateTime? CreatedAt);
