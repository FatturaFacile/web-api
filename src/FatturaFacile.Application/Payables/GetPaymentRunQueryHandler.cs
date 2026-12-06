// <copyright file="GetPaymentRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Shows a payment run of the tenant (Laravel "PaymentRunService::find").
/// </summary>
/// <param name="lifecycle">The approval workflow, which finds the run.</param>
/// <param name="presenter">The run presenter.</param>
public sealed class GetPaymentRunQueryHandler(PaymentRunLifecycle lifecycle, PaymentRunPresenter presenter)
    : IRequestHandler<GetPaymentRunQuery, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(GetPaymentRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(GetPaymentRunQuery request, CancellationToken cancellationToken)
    {
        var run = await lifecycle.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
