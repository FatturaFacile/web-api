// <copyright file="IQueryPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Asks the database for the execution plan of a read, without running it.</summary>
public interface IQueryPlanner
{
    /// <summary>Explains a statement.</summary>
    /// <param name="statement">The captured statement.</param>
    /// <param name="timeoutMs">The statement timeout.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan; "unsupported" when the database has no plan support.</returns>
    public Task<QueryPlan> ExplainAsync(CapturedStatement statement, int timeoutMs, CancellationToken cancellationToken);
}
