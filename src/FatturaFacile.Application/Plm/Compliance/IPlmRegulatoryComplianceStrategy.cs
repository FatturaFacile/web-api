// <copyright file="IPlmRegulatoryComplianceStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Evaluates the technical dossier and the environmental compliance of a revision.</summary>
public interface IPlmRegulatoryComplianceStrategy
{
    /// <summary>Gets the code of the strategy.</summary>
    public string Code { get; }

    /// <summary>Evaluates a revision.</summary>
    /// <param name="revision">The revision.</param>
    /// <param name="dossier">The dossier of the revision, when there is one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<ComplianceEvaluationDto> EvaluateAsync(ItemRevision revision, TechnicalDossier? dossier, CancellationToken cancellationToken);
}
