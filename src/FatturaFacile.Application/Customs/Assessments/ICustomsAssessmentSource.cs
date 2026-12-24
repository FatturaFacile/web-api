// <copyright file="ICustomsAssessmentSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Reads the assessment decisions of a customs channel; a host may register its own.</summary>
public interface ICustomsAssessmentSource
{
    /// <summary>Lists the decisions issued in a period.</summary>
    /// <param name="channel">The channel of the company.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The references.</returns>
    public Task<IReadOnlyList<CustomsAssessmentReference>> ListAsync(string channel, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    /// <summary>Downloads one decision.</summary>
    /// <param name="channel">The channel of the company.</param>
    /// <param name="reference">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The files of the decision.</returns>
    public Task<CustomsRetrievedAssessment> FetchAsync(string channel, CustomsAssessmentReference reference, CancellationToken cancellationToken);
}
