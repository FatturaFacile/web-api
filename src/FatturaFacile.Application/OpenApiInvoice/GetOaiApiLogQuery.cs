// <copyright file="GetOaiApiLogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Shows one recorded call.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiApiLogQuery(Guid Id) : IRequest<OaiApiLogDto>;
