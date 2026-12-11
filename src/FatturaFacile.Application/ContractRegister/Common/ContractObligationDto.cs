// <copyright file="ContractObligationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// An obligation or milestone of a contract as the API returns it (Laravel "ContractObligationResource").
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="ContractKind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="Type">The kind of item: obligation or milestone.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="ResponsibleParty">Who is in charge: own or counterparty.</param>
/// <param name="OwnerUserId">The user in charge.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="Amount">The amount of a milestone.</param>
/// <param name="Currency">The currency of the amount.</param>
/// <param name="Status">The state: open, completed or waived.</param>
/// <param name="IsOverdue">Whether the item is open and past its due day.</param>
/// <param name="RemindDaysBefore">The number of days before the due day the reminder is raised.</param>
/// <param name="RemindedAt">When the reminder was raised.</param>
/// <param name="CompletedAt">When the item was closed.</param>
/// <param name="CompletionNote">The note written when the item was closed.</param>
public sealed record ContractObligationDto(
    Guid Id,
    string ContractKind,
    Guid ContractId,
    string Type,
    string Title,
    string? Description,
    string ResponsibleParty,
    Guid? OwnerUserId,
    DateOnly DueDate,
    decimal? Amount,
    string? Currency,
    string Status,
    bool IsOverdue,
    int RemindDaysBefore,
    DateTime? RemindedAt,
    DateTime? CompletedAt,
    string? CompletionNote);
