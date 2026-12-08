// <copyright file="ListSdiTransmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Sdi.Transmissions;

/// <summary>
/// Lists the invoices handed to SDI, latest first.
/// </summary>
/// <param name="Status">Restricts to one SDI status.</param>
/// <param name="Search">Part of the invoice number.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 25 when not given.</param>
public sealed record ListSdiTransmissionsQuery(string? Status, string? Search, int? Page, int? PerPage) : IRequest<GridPagedResult<SdiTransmissionDto>>;
