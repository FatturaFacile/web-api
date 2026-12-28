// <copyright file="GetBulkErrorReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Builds the report of the rejected rows.</summary>
/// <param name="Id">The operation.</param>
/// <param name="Format">"csv" or "xlsx".</param>
public sealed record GetBulkErrorReportQuery(Guid Id, string? Format) : IRequest<BulkFile>;
