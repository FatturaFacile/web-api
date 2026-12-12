// <copyright file="IAdrLoadAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Classifies the goods of a load under ADR (Laravel "AdrLoadAssessor"); the dangerous goods module provides the real one.
/// </summary>
public interface IAdrLoadAssessor
{
    /// <summary>Assesses a load.</summary>
    /// <param name="items">The products and quantities.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    public Task<AdrAssessment> AssessAsync(IReadOnlyList<AdrLoadItem> items, CancellationToken cancellationToken);
}
