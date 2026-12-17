// <copyright file="GenealogyOperationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>A confirmation of an operation of the order.</summary>
/// <param name="ProductionOrderOperationId">The operation.</param>
/// <param name="OperatorId">Who confirmed it.</param>
/// <param name="StartedAt">When the operation started.</param>
/// <param name="CompletedAt">When it was confirmed.</param>
public sealed record GenealogyOperationDto(Guid ProductionOrderOperationId, Guid? OperatorId, DateTime? StartedAt, DateTime CompletedAt);
