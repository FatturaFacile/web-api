// <copyright file="ProductionTransactionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The transactions of an order, oldest first.</summary>
/// <param name="MaterialMovements">The material movements.</param>
/// <param name="Confirmations">The confirmations.</param>
public sealed record ProductionTransactionsDto(IReadOnlyList<MaterialMovementDto> MaterialMovements, IReadOnlyList<OperationConfirmationDto> Confirmations);
