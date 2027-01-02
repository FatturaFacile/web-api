// <copyright file="GetPublicSurveyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads the public page of a survey.
/// </summary>
/// <param name="access">The anonymous access.</param>
/// <param name="responses">The answers.</param>
/// <param name="options">The survey settings.</param>
public sealed class GetPublicSurveyQueryHandler(
    SurveyPublicAccess access,
    IRepository<SurveyResponse> responses,
    IOptions<CustomerSatisfactionOptions> options)
    : IRequestHandler<GetPublicSurveyQuery, PublicSurveyDto>
{
    /// <inheritdoc/>
    public Task<PublicSurveyDto> Handle(GetPublicSurveyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicSurveyDto> HandleCoreAsync(GetPublicSurveyQuery request, CancellationToken cancellationToken)
    {
        var (dispatch, template) = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var response = (await responses.ListAsync(r => r.SurveyDispatchId == dispatch.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        string? Question(string band) => SurveyLocales.Pick(template.FollowUpConfig.GetValueOrDefault(band), dispatch.Locale);
        var scale = SurveyScale.For(template.SurveyType);
        return new PublicSurveyDto
        {
            SurveyType = template.SurveyType,
            Scale = new SurveyScaleDto(scale.Min, scale.Max),
            Locale = dispatch.Locale,
            Answered = response is not null,
            Score = response?.Score,
            Band = response?.NormalizedBand,
            Prompt = response is null ? null : Question(SurveyScoring.PromptKey(response.NormalizedBand)),
            Prompts = new PublicSurveyPromptsDto(Question("low"), Question("mid"), Question("high")),
            AllowVoiceComment = template.AllowVoiceComment,
            HasComment = response is not null && (response.CommentText is not null || response.VoicePath is not null),
            VoiceMaxKb = options.Value.VoiceMaxKb,
        };
    }
}
