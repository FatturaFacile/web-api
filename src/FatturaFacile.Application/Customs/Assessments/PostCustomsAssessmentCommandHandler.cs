// <copyright file="PostCustomsAssessmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="PostCustomsAssessmentCommand"/>.</summary>
/// <param name="gate">The finance gate.</param>
/// <param name="presenter">The decisions.</param>
/// <param name="poster">The posting.</param>
/// <param name="user">The caller.</param>
public sealed class PostCustomsAssessmentCommandHandler(CustomsFinanceGate gate, CustomsAssessmentPresenter presenter, CustomsLedgerPoster poster, ICurrentUserService user)
    : IRequestHandler<PostCustomsAssessmentCommand, CustomsLedgerPostingDto>
{
    /// <inheritdoc/>
    public Task<CustomsLedgerPostingDto> Handle(PostCustomsAssessmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsLedgerPostingDto> HandleCoreAsync(PostCustomsAssessmentCommand request, CancellationToken cancellationToken)
    {
        var decision = await presenter.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await gate.RequireAsync(cancellationToken).ConfigureAwait(false);
        var posting = await poster.PostAsync(decision, user.UserId, cancellationToken).ConfigureAwait(false);
        return presenter.Present(posting);
    }
}
