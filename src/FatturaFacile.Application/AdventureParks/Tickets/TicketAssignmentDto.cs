// <copyright file="TicketAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// A PPE item handed to a participant.
/// </summary>
/// <param name="Id">The assignment.</param>
/// <param name="PpeId">The item.</param>
/// <param name="SerialCode">The serial code of the item.</param>
/// <param name="Category">The category of the item.</param>
/// <param name="AssignedAt">When it was handed out.</param>
/// <param name="ReturnedAt">When it came back, empty while it is out.</param>
public sealed record TicketAssignmentDto(Guid Id, Guid PpeId, string? SerialCode, string? Category, DateTime AssignedAt, DateTime? ReturnedAt);
