// <copyright file="GetRetailXReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the X report of an open session.</summary>
/// <param name="SessionId">The session.</param>
public sealed record GetRetailXReportQuery(Guid SessionId) : IRequest<RetailXReportDto>;
