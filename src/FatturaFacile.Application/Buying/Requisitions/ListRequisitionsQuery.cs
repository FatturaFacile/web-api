// <copyright file="ListRequisitionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Lists the requisitions with their lines, newest first ("GET .../purchase-requisitions" and ".../requisitions").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The exact status filter.</param>
/// <param name="Urgency">The exact urgency filter.</param>
/// <param name="CostCenterId">Restricts to a cost center (header or line).</param>
/// <param name="ProjectId">Restricts to a project (header or line).</param>
/// <param name="RequesterId">Restricts to a requester.</param>
/// <param name="DateFrom">The first creation day.</param>
/// <param name="DateTo">The last creation day.</param>
/// <param name="Search">A text searched in the number, the title, the justification and the line descriptions.</param>
/// <param name="PendingForCaller">Restricts to the requisitions the caller can decide now.</param>
/// <param name="Sort">The legacy sort column, descending when prefixed with "-".</param>
public sealed record ListRequisitionsQuery(
    GridRequest Grid,
    string? Status = null,
    string? Urgency = null,
    Guid? CostCenterId = null,
    Guid? ProjectId = null,
    Guid? RequesterId = null,
    DateOnly? DateFrom = null,
    DateOnly? DateTo = null,
    string? Search = null,
    bool PendingForCaller = false,
    string? Sort = null) : IQuery<GridResult<RequisitionDto>>;
