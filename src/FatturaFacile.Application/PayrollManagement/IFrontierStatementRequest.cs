// <copyright file="IFrontierStatementRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A request that carries <see cref="FrontierStatementOptions"/>.</summary>
public interface IFrontierStatementRequest
{
    /// <summary>Gets the options.</summary>
    public FrontierStatementOptions Options { get; }
}
