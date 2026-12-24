// <copyright file="ListTaxF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the delegations, latest due date first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only this status.</param>
/// <param name="TransmissionChannel">Only this channel.</param>
/// <param name="From">The first due date, "yyyy-MM-dd".</param>
/// <param name="To">The last due date, "yyyy-MM-dd".</param>
public sealed record ListTaxF24Query(GridRequest Grid, string? Status, string? TransmissionChannel, string? From, string? To) : IRequest<GridResult<TaxF24Dto>>;
