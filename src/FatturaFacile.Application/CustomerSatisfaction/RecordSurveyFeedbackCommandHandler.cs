// <copyright file="RecordSurveyFeedbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Completes the answer recorded by the click, never creating a second one, and analyses its sentiment.
/// </summary>
/// <param name="access">The anonymous access.</param>
/// <param name="responses">The answers.</param>
/// <param name="voices">The voice notes.</param>
/// <param name="options">The survey settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSurveyFeedbackCommandHandler(
    SurveyPublicAccess access,
    IRepository<SurveyResponse> responses,
    ISurveyVoiceStore voices,
    IOptions<CustomerSatisfactionOptions> options,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordSurveyFeedbackCommand, SurveyResponseDto>
{
    /// <inheritdoc/>
    public Task<SurveyResponseDto> Handle(RecordSurveyFeedbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Analyze(SurveyResponse response)
    {
        var text = $"{response.CommentText} {response.VoiceTranscript}".Trim();
        if (text.Length == 0)
        {
            return;
        }

        var analysis = LexiconSentimentAnalyzer.Analyze(text);
        response.SentimentScore = analysis.Score;
        response.SentimentLabel = analysis.Label;
        response.SentimentTopics = [.. analysis.Topics];
    }

    private async Task StoreVoiceAsync(SurveyResponse response, SurveyTemplate template, RecordSurveyFeedbackCommand request, CancellationToken cancellationToken)
    {
        if (request.Voice is not { } audio)
        {
            return;
        }

        var extension = SurveyVoiceFormats.ExtensionOf(request.VoiceContentType);
        if (!template.AllowVoiceComment || extension is null || audio.Length > options.Value.VoiceMaxKb * 1024L)
        {
            throw SurveyErrors.VoiceNotAllowed();
        }

        var path = $"{response.TenantId:N}/voice/{Guid.NewGuid():N}.{extension}";
        await voices.SaveAsync(path, audio, cancellationToken).ConfigureAwait(false);
        response.VoicePath = path;
        response.VoiceDurationSeconds = request.VoiceDurationSeconds;
    }

    private async Task<SurveyResponseDto> HandleCoreAsync(RecordSurveyFeedbackCommand request, CancellationToken cancellationToken)
    {
        var (dispatch, template) = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var response = (await responses.ListAsync(r => r.SurveyDispatchId == dispatch.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw SurveyErrors.ScoreRequired();
        if (string.IsNullOrWhiteSpace(request.CommentText) && request.Voice is null && string.IsNullOrWhiteSpace(request.VoiceTranscript))
        {
            throw SurveyErrors.CommentRequired();
        }

        await StoreVoiceAsync(response, template, request, cancellationToken).ConfigureAwait(false);
        response.CommentText = string.IsNullOrWhiteSpace(request.CommentText) ? response.CommentText : request.CommentText;
        response.VoiceTranscript = string.IsNullOrWhiteSpace(request.VoiceTranscript) ? response.VoiceTranscript : request.VoiceTranscript;
        response.CommentUpdatedAt = clock.UtcNow;
        Analyze(response);
        responses.Update(response);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SurveyAnswerViews.Response(response);
    }
}
