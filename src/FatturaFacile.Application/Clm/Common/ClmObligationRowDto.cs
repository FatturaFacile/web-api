// <copyright file="ClmObligationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// An obligation of the compliance list, with the contract it belongs to (Laravel "ClmObligationResource" with the contract
/// and the owner loaded).
/// </summary>
/// <param name="Id">The obligation.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="ContractNumber">The number of the contract.</param>
/// <param name="ContractTitle">The title of the contract.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="ObligationType">The kind of obligation.</param>
/// <param name="OwnerUserId">The user in charge.</param>
/// <param name="OwnerName">The name of the user in charge.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="RecurrenceRule">The recurrence rule.</param>
/// <param name="Status">The state.</param>
/// <param name="CompletedAt">When it was closed.</param>
/// <param name="CompletedByUserId">Who closed it.</param>
/// <param name="EvidenceDocumentId">The evidence document.</param>
/// <param name="CompletionNotes">The closing notes.</param>
/// <param name="ParentObligationId">The obligation it recurs from.</param>
public sealed record ClmObligationRowDto(
    Guid Id,
    Guid ContractId,
    string? ContractNumber,
    string? ContractTitle,
    string Title,
    string? Description,
    string ObligationType,
    Guid? OwnerUserId,
    string? OwnerName,
    DateOnly DueDate,
    string? RecurrenceRule,
    string Status,
    DateTime? CompletedAt,
    Guid? CompletedByUserId,
    Guid? EvidenceDocumentId,
    string? CompletionNotes,
    Guid? ParentObligationId);
