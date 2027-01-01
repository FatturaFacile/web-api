// <copyright file="ConsignmentMovementResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The outcome of a dispatch or a return.
/// </summary>
/// <param name="DeliveryNoteId">Our delivery note, when we issue one.</param>
/// <param name="DdtNumber">The delivery note number.</param>
/// <param name="Lots">The lot positions.</param>
public sealed record ConsignmentMovementResultDto(Guid? DeliveryNoteId, string? DdtNumber, IReadOnlyList<ConsignmentLotDto> Lots);
