// <copyright file="IHrAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>A workforce analysis that reads the shared query string.</summary>
public interface IHrAnalyticsQuery
{
    /// <summary>Gets the query string.</summary>
    public HrAnalyticsFilter Filter { get; }
}
