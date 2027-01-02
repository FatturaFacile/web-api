// <copyright file="GetSurveyDispatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads one invitation.
/// </summary>
/// <param name="dispatches">The invitations.</param>
/// <param name="views">The views.</param>
/// <param name="responses">The answers.</param>
/// <param name="answerViews">The views of the answers.</param>
public sealed class GetSurveyDispatchQueryHandler(
    IRepository<SurveyDispatch> dispatches,
    SurveyViews views,
    IRepository<SurveyResponse> responses,
    SurveyAnswerViews answerViews)
    : IRequestHandler<GetSurveyDispatchQuery, SurveyDispatchDto>
{
    /// <inheritdoc/>
    public Task<SurveyDispatchDto> Handle(GetSurveyDispatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SurveyDispatchDto> HandleCoreAsync(GetSurveyDispatchQuery request, CancellationToken cancellationToken)
    {
        var row = await dispatches.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.DispatchNotFound();
        var view = (await views.DispatchesAsync([row], cancellationToken).ConfigureAwait(false))[0];
        var answers = await responses.ListAsync(r => r.SurveyDispatchId == row.Id, cancellationToken).ConfigureAwait(false);
        return answers.Count == 0
            ? view
            : view with { Response = (await answerViews.ResponsesAsync(answers, cancellationToken).ConfigureAwait(false))[0] };
    }
}
