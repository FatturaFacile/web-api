// <copyright file="ListInternalTransfersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Lists the internal transfer invoices, the newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListInternalTransfersQuery(GridRequest Grid) : IQuery<GridResult<InternalTransferDto>>;
