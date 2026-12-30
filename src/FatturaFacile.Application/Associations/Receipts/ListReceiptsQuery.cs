// <copyright file="ListReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Receipts;

/// <summary>Lists the fee receipts, the latest number first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MemberId">Only this person.</param>
/// <param name="FiscalYear">Only this year.</param>
public sealed record ListReceiptsQuery(GridRequest Grid, Guid? MemberId, int? FiscalYear) : IRequest<GridResult<ReceiptDto>>;
