// <copyright file="CancelLimitRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Handles <see cref="CancelLimitRequestCommand"/> (Laravel "LimitRequestService::cancel").</summary>
/// <param name="requests">The requests.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class CancelLimitRequestCommandHandler(IRepository<CreditLimitRequest> requests, IUnitOfWork unitOfWork, LimitRequestPresenter presenter)
    : IRequestHandler<CancelLimitRequestCommand, LimitRequestDto>
{
    /// <inheritdoc/>
    public Task<LimitRequestDto> Handle(CancelLimitRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitRequestDto> HandleCoreAsync(CancelLimitRequestCommand command, CancellationToken cancellationToken)
    {
        var limitRequest = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.LimitRequestNotFound();
        LimitRequestRules.EnsurePending(limitRequest);
        limitRequest.Status = CreditLimitRequestStatuses.Cancelled;
        requests.Update(limitRequest);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(limitRequest, cancellationToken).ConfigureAwait(false);
    }
}
