// <copyright file="GetRetailOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets the figures of the retail hub.</summary>
public sealed record GetRetailOverviewQuery : IRequest<RetailOverviewDto>;
