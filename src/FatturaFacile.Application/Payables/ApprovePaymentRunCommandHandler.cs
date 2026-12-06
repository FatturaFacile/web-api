// <copyright file="ApprovePaymentRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The CFO authorizes the run (Laravel "PaymentRunService::approve").
/// </summary>
/// <param name="lifecycle">The approval workflow.</param>
/// <param name="presenter">The run presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApprovePaymentRunCommandHandler(
    PaymentRunLifecycle lifecycle,
    PaymentRunPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApprovePaymentRunCommand, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(ApprovePaymentRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(ApprovePaymentRunCommand request, CancellationToken cancellationToken)
    {
        var approver = currentUser.UserId ?? throw new ForbiddenAccessException();
        var run = await lifecycle.ApproveAsync(request.Id, approver, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
