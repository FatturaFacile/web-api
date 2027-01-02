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
public sealed class GetSurveyDispatchQueryHandler(IRepository<SurveyDispatch> dispatches, SurveyViews views)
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
        return (await views.DispatchesAsync([row], cancellationToken).ConfigureAwait(false))[0];
    }
}
