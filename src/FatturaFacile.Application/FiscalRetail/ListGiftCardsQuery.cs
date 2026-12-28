// <copyright file="ListGiftCardsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the cards, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Type">The kind filter.</param>
public sealed record ListGiftCardsQuery(GridRequest Grid, string? Status, string? Type) : IRequest<GridResult<GiftCardDto>>;
