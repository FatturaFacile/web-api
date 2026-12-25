// <copyright file="UploadCustomsAssessmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="UploadCustomsAssessmentCommand"/>.</summary>
/// <param name="archive">The archive.</param>
/// <param name="presenter">The presentation.</param>
public sealed class UploadCustomsAssessmentCommandHandler(CustomsAssessmentArchive archive, CustomsAssessmentPresenter presenter)
    : IRequestHandler<UploadCustomsAssessmentCommand, CustomsUploadedAssessmentDto>
{
    private const string Gateway = "upload";

    /// <inheritdoc/>
    public Task<CustomsUploadedAssessmentDto> Handle(UploadCustomsAssessmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsUploadedAssessmentDto> HandleCoreAsync(UploadCustomsAssessmentCommand request, CancellationToken cancellationToken)
    {
        var assessment = CustomsAssessmentParser.Open(request.Xml) with { Pdf = request.Pdf };
        var result = await archive.StoreAsync(assessment, Gateway, cancellationToken).ConfigureAwait(false);
        var postings = await presenter.PostingsAsync([result.Decision.Id], cancellationToken).ConfigureAwait(false);
        return new CustomsUploadedAssessmentDto(presenter.Present(result.Decision, postings.GetValueOrDefault(result.Decision.Id)), result.IsNew);
    }
}
