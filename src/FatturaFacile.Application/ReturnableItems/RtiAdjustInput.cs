// <copyright file="RtiAdjustInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A reconciliation of a pool balance.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="Delta">The delta.</param>
/// <param name="MovementDate">The movement date.</param>
/// <param name="WaiveDemurrage">The waive demurrage.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiAdjustInput(
    string? CounterpartyType = null,
    Guid? CounterpartyId = null,
    Guid? ContainerTypeId = null,
    decimal? Delta = null,
    DateOnly? MovementDate = null,
    bool? WaiveDemurrage = null,
    string? Notes = null);
