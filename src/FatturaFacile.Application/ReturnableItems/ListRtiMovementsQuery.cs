// <copyright file="ListRtiMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the movements.</summary>
/// <param name="MovementType">The movement type.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="UnitId">The unit identifier.</param>
/// <param name="OpenOnly">The open only.</param>
/// <param name="From">The from.</param>
/// <param name="To">The to.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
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
