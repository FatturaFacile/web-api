// <copyright file="SearchPreservationItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Searches the preserved documents and writes the search in the access log.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="DocumentClass">Only this class of document.</param>
/// <param name="PackageId">Only the documents of this package.</param>
/// <param name="Number">Text looked for in the number of the document.</param>
/// <param name="Counterpart">Text looked for in the name of the counterpart.</param>
/// <param name="VatNumber">Text looked for in the VAT number of the counterpart or of the company.</param>
/// <param name="DateFrom">Only documents dated on or after this day.</param>
/// <param name="DateTo">Only documents dated on or before this day.</param>
/// <param name="Sha256">Only the document with this hash.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record SearchPreservationItemsQuery(
    GridRequest Grid,
    string? DocumentClass,
    Guid? PackageId,
    string? Number,
    string? Counterpart,
    string? VatNumber,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    string? Sha256,
    string? IpAddress) : IRequest<GridResult<PreservationItemDto>>;
