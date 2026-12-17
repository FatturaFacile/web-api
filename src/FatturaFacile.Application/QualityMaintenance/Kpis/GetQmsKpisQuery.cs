// <copyright file="GetQmsKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Reads the quality indicators.</summary>
/// <param name="From">The first day, by default 90 days before the last.</param>
/// <param name="To">The last day, by default today.</param>
public sealed record GetQmsKpisQuery(string? From, string? To) : IRequest<QmsKpiDto>, IKpiPeriodRequest;
