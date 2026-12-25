// <copyright file="GetCustomsAssessmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="GetCustomsAssessmentQuery"/>.</summary>
/// <param name="presenter">The decisions.</param>
public sealed class GetCustomsAssessmentQueryHandler(CustomsAssessmentPresenter presenter)
    : IRequestHandler<GetCustomsAssessmentQuery, CustomsAssessmentDecisionDto>
{
    /// <inheritdoc/>
    public Task<CustomsAssessmentDecisionDto> Handle(GetCustomsAssessmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsAssessmentDecisionDto> HandleCoreAsync(GetCustomsAssessmentQuery request, CancellationToken cancellationToken)
    {
        var decision = await presenter.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var postings = await presenter.PostingsAsync([decision.Id], cancellationToken).ConfigureAwait(false);
        return presenter.Present(decision, postings.GetValueOrDefault(decision.Id));
    }
}
