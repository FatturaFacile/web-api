// <copyright file="GetSurveyResponseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads one answer.
/// </summary>
/// <param name="responses">The answers.</param>
/// <param name="views">The views.</param>
public sealed class GetSurveyResponseQueryHandler(IRepository<SurveyResponse> responses, SurveyAnswerViews views)
    : IRequestHandler<GetSurveyResponseQuery, SurveyResponseDto>
{
    /// <inheritdoc/>
    public Task<SurveyResponseDto> Handle(GetSurveyResponseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SurveyResponseDto> HandleCoreAsync(GetSurveyResponseQuery request, CancellationToken cancellationToken)
    {
        var row = await responses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.ResponseNotFound();
        return (await views.ResponsesAsync([row], cancellationToken).ConfigureAwait(false))[0];
    }
}
