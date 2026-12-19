// <copyright file="IConstructionReportRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A request of a construction report.</summary>
public interface IConstructionReportRequest
{
    /// <summary>Gets the query string.</summary>
    public ConstructionReportFields Fields { get; }
}
