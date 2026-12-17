// <copyright file="CmmsWorkOrderPartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>A spare part planned on a work order.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="QuantityPlanned">The planned quantity.</param>
/// <param name="UnitCost">The unit cost.</param>
public sealed record CmmsWorkOrderPartDto(Guid ProductId, decimal QuantityPlanned, decimal UnitCost);
