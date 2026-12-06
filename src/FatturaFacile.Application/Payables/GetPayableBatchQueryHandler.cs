// <copyright file="GetPayableBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Shows one payment batch (Laravel "PaymentRunService::find").
/// </summary>
/// <param name="lifecycle">The approval workflow, which finds the run.</param>
/// <param name="presenter">The batch presenter.</param>
public sealed class GetPayableBatchQueryHandler(PaymentRunLifecycle lifecycle, PayableBatchPresenter presenter)
    : IRequestHandler<GetPayableBatchQuery, PayableBatchDto>
{
    /// <inheritdoc />
    public Task<PayableBatchDto> Handle(GetPayableBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableBatchDto> HandleCoreAsync(GetPayableBatchQuery request, CancellationToken cancellationToken)
    {
        var run = await lifecycle.FindAsync(request.BatchId, cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
