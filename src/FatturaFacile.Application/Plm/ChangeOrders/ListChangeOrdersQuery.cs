// <copyright file="ListChangeOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Lists the change orders, the latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="Priority">The priority.</param>
/// <param name="ChangeType">The change type.</param>
/// <param name="Search">The text to find in the code or title.</param>
/// <param name="AwaitingMe">Only the orders in review where the user is next to decide.</param>
public sealed record ListChangeOrdersQuery(GridRequest Grid, string? Status, string? Priority, string? ChangeType, string? Search, string? AwaitingMe)
    : IQuery<GridResult<ChangeOrderDto>>;
