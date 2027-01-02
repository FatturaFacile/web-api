// <copyright file="GetSurveyVoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads a voice note of the active company.
/// </summary>
/// <param name="responses">The answers.</param>
/// <param name="voices">The voice notes.</param>
public sealed class GetSurveyVoiceQueryHandler(IRepository<SurveyResponse> responses, ISurveyVoiceStore voices)
    : IRequestHandler<GetSurveyVoiceQuery, SurveyVoiceFile>
{
    /// <inheritdoc/>
    public Task<SurveyVoiceFile> Handle(GetSurveyVoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SurveyVoiceFile> HandleCoreAsync(GetSurveyVoiceQuery request, CancellationToken cancellationToken)
    {
        var row = await responses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.ResponseNotFound();
        var path = row.VoicePath ?? throw SurveyErrors.VoiceNotFound();
        var content = await voices.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.VoiceNotFound();
        return new SurveyVoiceFile(content, SurveyVoiceFormats.ContentTypeOf(path));
    }
}
