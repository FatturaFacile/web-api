// <copyright file="RunReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Handles <see cref="RunReconciliationCommand"/>.
/// </summary>
/// <param name="service">The reconciliation service.</param>
public sealed class RunReconciliationCommandHandler(AccountingReconciliationService service) : IRequestHandler<RunReconciliationCommand, ReconciliationRunDto>
{
    /// <inheritdoc/>
    public Task<ReconciliationRunDto> Handle(RunReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReconciliationRunDto> HandleCoreAsync(RunReconciliationCommand request, CancellationToken cancellationToken)
    {
        var run = await service.RunAsync(request.ReconciliationType!, Guid.ParseExact(request.FiscalPeriodId!, "D"), cancellationToken).ConfigureAwait(false);
        return ReconciliationRunDto.From(run);
    }
}
