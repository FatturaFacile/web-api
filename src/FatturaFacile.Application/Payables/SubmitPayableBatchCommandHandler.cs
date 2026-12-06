// <copyright file="SubmitPayableBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Sends the draft to the CFO (Laravel "PaymentRunService::submit").
/// </summary>
/// <param name="lifecycle">The approval workflow.</param>
/// <param name="presenter">The batch presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitPayableBatchCommandHandler(
    PaymentRunLifecycle lifecycle,
    PayableBatchPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitPayableBatchCommand, PayableBatchDto>
{
    /// <inheritdoc />
    public Task<PayableBatchDto> Handle(SubmitPayableBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableBatchDto> HandleCoreAsync(SubmitPayableBatchCommand request, CancellationToken cancellationToken)
    {
        var run = await lifecycle.SubmitAsync(request.BatchId, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
