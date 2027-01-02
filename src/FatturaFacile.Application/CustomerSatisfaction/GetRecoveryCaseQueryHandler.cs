// <copyright file="GetRecoveryCaseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads one recovery case.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="views">The views.</param>
public sealed class GetRecoveryCaseQueryHandler(IRepository<DetractorRecoveryCase> cases, SurveyAnswerViews views)
    : IRequestHandler<GetRecoveryCaseQuery, RecoveryCaseDto>
{
    /// <inheritdoc/>
    public Task<RecoveryCaseDto> Handle(GetRecoveryCaseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecoveryCaseDto> HandleCoreAsync(GetRecoveryCaseQuery request, CancellationToken cancellationToken)
    {
        var row = await cases.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.CaseNotFound();
        return (await views.CasesAsync([row], cancellationToken).ConfigureAwait(false))[0];
    }
}
