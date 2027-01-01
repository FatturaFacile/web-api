// <copyright file="RtiAdjustInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A reconciliation of a pool balance.</summary>
public sealed record RtiAdjustInput(
    string? CounterpartyType = null,
    Guid? CounterpartyId = null,
    Guid? ContainerTypeId = null,
    decimal? Delta = null,
    DateOnly? MovementDate = null,
    bool? WaiveDemurrage = null,
    string? Notes = null);
