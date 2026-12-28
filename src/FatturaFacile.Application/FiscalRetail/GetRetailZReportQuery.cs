// <copyright file="GetRetailZReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the Z report of a closed session.</summary>
/// <param name="SessionId">The session.</param>
public sealed record GetRetailZReportQuery(Guid SessionId) : IRequest<RetailZReportDto>;
