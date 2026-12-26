// <copyright file="GetOaiEreportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a French report or payment notification.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiEreportQuery(Guid Id) : IRequest<OaiEreportDto>;
