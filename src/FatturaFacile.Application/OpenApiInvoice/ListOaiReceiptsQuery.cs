// <copyright file="ListOaiReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the receipts or e-receipts, newest document first.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Type">The types, comma separated.</param>
/// <param name="Status">The statuses, comma separated.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
/// <param name="StoreId">The store.</param>
/// <param name="DocumentNumber">A part of the document number.</param>
public sealed record ListOaiReceiptsQuery(string Segment, GridRequest Grid, string? Type, string? Status, string? FiscalId, string? StoreId, string? DocumentNumber)
    : IRequest<GridResult<OaiReceiptDto>>;
