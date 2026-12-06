// <copyright file="ExecutePaymentRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Pays an authorized run (Laravel "PaymentRunService::execute").
/// </summary>
/// <param name="executor">The run executor.</param>
/// <param name="presenter">The run presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecutePaymentRunCommandHandler(
    PaymentRunExecutor executor,
    PaymentRunPresenter presenter,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExecutePaymentRunCommand, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(ExecutePaymentRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(ExecutePaymentRunCommand request, CancellationToken cancellationToken)
    {
        var run = await executor.ExecuteAsync(request.Id, currentUser.UserId, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
