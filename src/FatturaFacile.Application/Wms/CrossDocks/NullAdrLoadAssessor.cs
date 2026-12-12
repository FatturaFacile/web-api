// <copyright file="NullAdrLoadAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The default assessor (Laravel "NullAdrLoadAssessor"): without the dangerous goods module no load carries dangerous goods.
/// </summary>
public sealed class NullAdrLoadAssessor : IAdrLoadAssessor
{
    /// <inheritdoc/>
    public Task<AdrAssessment> AssessAsync(IReadOnlyList<AdrLoadItem> items, CancellationToken cancellationToken) =>
        Task.FromResult(AdrAssessment.None);
}
