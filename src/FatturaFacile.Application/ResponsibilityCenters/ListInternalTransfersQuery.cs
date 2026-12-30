// <copyright file="ListInternalTransfersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Lists the internal transfers, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="CenterId">Only the transfers this center supplies or receives.</param>
/// <param name="From">The first date.</param>
/// <param name="To">The last date.</param>
public sealed record ListInternalTransfersQuery(GridRequest Grid, Guid? CenterId, DateOnly? From, DateOnly? To)
    : IQuery<GridResult<InternalTransferDto>>;
