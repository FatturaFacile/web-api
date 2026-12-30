// <copyright file="ListCustomsShipmentRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Lists the shipment requests of the company, newest first.</summary>
/// <param name="Status">Only this status.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsShipmentRequestsQuery(string? Status, GridRequest Grid) : IRequest<GridResult<CustomsShipmentRequestDto>>;
