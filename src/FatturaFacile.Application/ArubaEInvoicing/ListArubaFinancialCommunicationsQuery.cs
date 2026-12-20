// <copyright file="ListArubaFinancialCommunicationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the financial communications, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListArubaFinancialCommunicationsQuery(GridRequest Grid) : IRequest<GridResult<ArubaFinancialCommunicationDto>>;
