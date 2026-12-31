// <copyright file="GetCustomsAssessmentIntegrityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="GetCustomsAssessmentIntegrityQuery"/>.</summary>
/// <param name="presenter">The decisions.</param>
/// <param name="archive">The archive.</param>
public sealed class GetCustomsAssessmentIntegrityQueryHandler(CustomsAssessmentPresenter presenter, CustomsAssessmentArchive archive)
    : IRequestHandler<GetCustomsAssessmentIntegrityQuery, CustomsIntegrityDto>
{
    /// <inheritdoc/>
    public Task<CustomsIntegrityDto> Handle(GetCustomsAssessmentIntegrityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsIntegrityDto> HandleCoreAsync(GetCustomsAssessmentIntegrityQuery request, CancellationToken cancellationToken)
    {
        var decision = await presenter.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await archive.VerifyAsync(decision, cancellationToken).ConfigureAwait(false);
    }
}
