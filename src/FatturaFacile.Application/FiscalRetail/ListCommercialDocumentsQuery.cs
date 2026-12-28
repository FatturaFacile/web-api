// <copyright file="ListCommercialDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the commercial documents, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="DocumentType">The type filter.</param>
/// <param name="GatewayStatus">The transmission filter.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ListCommercialDocumentsQuery(GridRequest Grid, string? DocumentType, string? GatewayStatus, DateOnly? From, DateOnly? To) : IRequest<GridResult<CommercialDocumentDto>>;
