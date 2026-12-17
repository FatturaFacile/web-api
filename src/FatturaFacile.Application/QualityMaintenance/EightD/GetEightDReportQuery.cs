// <copyright file="GetEightDReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Reads an 8D report.</summary>
/// <param name="Id">The report.</param>
public sealed record GetEightDReportQuery(Guid Id) : IRequest<EightDDto>;
