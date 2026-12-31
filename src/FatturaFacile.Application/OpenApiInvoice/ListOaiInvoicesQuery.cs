// <copyright file="ListOaiInvoicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the invoices, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Country">The country.</param>
/// <param name="Direction">The direction.</param>
/// <param name="State">The states, comma separated.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
/// <param name="DocumentNumber">A part of the document number.</param>
/// <param name="IssueFrom">The first issue date.</param>
/// <param name="IssueTo">The last issue date.</param>
public sealed record ListOaiInvoicesQuery(GridRequest Grid, string? Country, string? Direction, string? State, string? FiscalId, string? DocumentNumber, DateOnly? IssueFrom, DateOnly? IssueTo)
    : IRequest<GridResult<OaiInvoiceDto>>;
