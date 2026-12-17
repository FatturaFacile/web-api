// <copyright file="ConfirmationOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>A confirmation and whether this request posted it.</summary>
/// <param name="Confirmation">The confirmation.</param>
/// <param name="Created">False when the posting uuid replayed an earlier one.</param>
public sealed record ConfirmationOutcomeDto(OperationConfirmationDto Confirmation, bool Created);
