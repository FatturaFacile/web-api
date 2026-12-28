// <copyright file="RunIntercompanyReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="RunIntercompanyReconciliationCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="engine">The reconciliation.</param>
/// <param name="presenter">The presenter.</param>
public sealed class RunIntercompanyReconciliationCommandHandler(
    IntercompanyGroupScope scope,
    IntercompanyReconciliationEngine engine,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<RunIntercompanyReconciliationCommand, IntercompanyReconciliationBatchDto>
{
    /// <inheritdoc />
    public Task<IntercompanyReconciliationBatchDto> Handle(RunIntercompanyReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyReconciliationBatchDto> HandleCoreAsync(RunIntercompanyReconciliationCommand request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var batch = await engine.RunAsync(group, request.AsOfDate!.Value, request.AutoMatch ?? true, cancellationToken).ConfigureAwait(false);
        return await presenter.BatchAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
