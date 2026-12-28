// <copyright file="GetOaiDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Gets the counters of the company.</summary>
public sealed record GetOaiDashboardQuery : IRequest<OaiDashboardDto>;
