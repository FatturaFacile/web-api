// <copyright file="ClmContractClauseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// A clause of a contract as the API returns it (Laravel "ClmContractClauseResource").
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="ClauseTemplateId">The template the clause was cloned from.</param>
/// <param name="ClauseCode">The code.</param>
/// <param name="Category">The category.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The clause text.</param>
/// <param name="IsOnerousArt1341">Whether the clause is onerous under Articles 1341 and 1342.</param>
/// <param name="IsCustomOverride">Whether the clause was written for the contract.</param>
/// <param name="ClauseVersion">The revision of the template.</param>
/// <param name="SortOrder">The position in the contract.</param>
/// <param name="Art1341AcknowledgedAt">When the clause was specifically approved.</param>
/// <param name="Art1341AcknowledgedBy">Who approved the clause.</param>
public sealed record ClmContractClauseDto(
    Guid Id,
    Guid ContractId,
    Guid? ClauseTemplateId,
    string ClauseCode,
    string Category,
    string Title,
    string Body,
    [property: JsonPropertyName("is_onerous_art_1341")] bool IsOnerousArt1341,
    bool IsCustomOverride,
    int ClauseVersion,
    int SortOrder,
    [property: JsonPropertyName("art_1341_acknowledged_at")] DateTime? Art1341AcknowledgedAt,
    [property: JsonPropertyName("art_1341_acknowledged_by")] string? Art1341AcknowledgedBy);
