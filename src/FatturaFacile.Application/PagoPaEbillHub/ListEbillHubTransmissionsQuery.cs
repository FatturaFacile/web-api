// <copyright file="ListEbillHubTransmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Lists the transmissions of the eBill hub, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListEbillHubTransmissionsQuery(GridRequest Grid) : IRequest<GridResult<EbillHubTransmissionDto>>;
