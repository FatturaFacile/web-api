// <copyright file="ListRtiMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the movements.</summary>
public sealed record ListRtiMovementsQuery(
    string? MovementType,
    Guid? ContainerTypeId,
    string? CounterpartyType,
    Guid? CounterpartyId,
    Guid? UnitId,
    bool? OpenOnly,
    DateOnly? From,
    DateOnly? To,
    int Page,
    int PerPage) : IQuery<GridPagedResult<RtiMovementDto>>;
