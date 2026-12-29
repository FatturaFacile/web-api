// <copyright file="ListChildcareMonthlyBillsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the bills of a month.</summary>
/// <param name="Grid">Paging, sorting and filters.</param>
/// <param name="Period">The month, yyyy-MM.</param>
public sealed record ListChildcareMonthlyBillsQuery(GridRequest Grid, string? Period) : IRequest<GridResult<ChildcareMonthlyBillDto>>;
