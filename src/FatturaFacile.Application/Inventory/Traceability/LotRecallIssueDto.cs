// <copyright file="LotRecallIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A movement that took stock of a lot out of the warehouse.
/// </summary>
/// <param name="MovementId">The movement.</param>
/// <param name="MovementType">The movement type.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="DocumentType">The type of the document that caused the movement.</param>
/// <param name="DocumentId">The document that caused the movement.</param>
/// <param name="ExecutedAt">When the movement was executed.</param>
public sealed record LotRecallIssueDto(Guid MovementId, string? MovementType, decimal Quantity, string? DocumentType, Guid? DocumentId, DateTime? ExecutedAt);
