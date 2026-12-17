// <copyright file="IKpiPeriodRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>A request with a reporting period.</summary>
public interface IKpiPeriodRequest
{
    /// <summary>Gets the first day.</summary>
    public string? From { get; }

    /// <summary>Gets the last day.</summary>
    public string? To { get; }
}
