// <copyright file="RejectPaymentRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The CFO refuses the run (Laravel "PaymentRunService::reject").
/// </summary>
/// <param name="lifecycle">The approval workflow.</param>
/// <param name="presenter">The run presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectPaymentRunCommandHandler(
    PaymentRunLifecycle lifecycle,
    PaymentRunPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectPaymentRunCommand, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(RejectPaymentRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(RejectPaymentRunCommand request, CancellationToken cancellationToken)
    {
        var rejecter = currentUser.UserId ?? throw new ForbiddenAccessException();
        var run = await lifecycle.RejectAsync(request.Id, rejecter, request.Reason.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
