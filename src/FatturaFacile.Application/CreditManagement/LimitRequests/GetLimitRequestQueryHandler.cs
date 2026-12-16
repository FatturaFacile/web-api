// <copyright file="GetLimitRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Handles <see cref="GetLimitRequestQuery"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class GetLimitRequestQueryHandler(IRepository<CreditLimitRequest> requests, LimitRequestPresenter presenter)
    : IRequestHandler<GetLimitRequestQuery, LimitRequestDto>
{
    /// <inheritdoc/>
    public Task<LimitRequestDto> Handle(GetLimitRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitRequestDto> HandleCoreAsync(GetLimitRequestQuery request, CancellationToken cancellationToken)
    {
        var limitRequest = await requests.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.LimitRequestNotFound();
        return await presenter.PresentAsync(limitRequest, cancellationToken).ConfigureAwait(false);
    }
}
