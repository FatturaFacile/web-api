// <copyright file="ListCustomsImportBillsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Lists the import bills, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsImportBillsQuery(GridRequest Grid) : IRequest<GridResult<CustomsImportBillDto>>;
