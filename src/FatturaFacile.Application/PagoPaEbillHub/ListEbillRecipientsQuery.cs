// <copyright file="ListEbillRecipientsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Lists what the network said about the customers, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListEbillRecipientsQuery(GridRequest Grid) : IRequest<GridResult<EbillSubscriptionDto>>;
