// <copyright file="GetReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Handles <see cref="GetReconciliationQuery"/>.
/// </summary>
/// <param name="runs">The run repository.</param>
public sealed class GetReconciliationQueryHandler(IRepository<ReconciliationRun> runs) : IRequestHandler<GetReconciliationQuery, ReconciliationRunDto>
{
    /// <inheritdoc/>
    public Task<ReconciliationRunDto> Handle(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReconciliationRunDto> HandleCoreAsync(GetReconciliationQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ReconciliationErrors.Missing();
        return ReconciliationRunDto.From(run);
    }
}
