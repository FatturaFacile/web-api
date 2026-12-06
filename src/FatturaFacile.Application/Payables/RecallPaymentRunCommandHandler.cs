// <copyright file="RecallPaymentRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Takes a run back from the CFO to edit it (Laravel "PaymentRunService::recall").
/// </summary>
/// <param name="lifecycle">The approval workflow.</param>
/// <param name="presenter">The run presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecallPaymentRunCommandHandler(PaymentRunLifecycle lifecycle, PaymentRunPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<RecallPaymentRunCommand, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(RecallPaymentRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(RecallPaymentRunCommand request, CancellationToken cancellationToken)
    {
        var run = await lifecycle.RecallAsync(request.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
