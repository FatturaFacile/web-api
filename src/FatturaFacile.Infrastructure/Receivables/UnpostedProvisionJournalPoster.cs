// <copyright file="UnpostedProvisionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;

namespace FatturaFacile.Infrastructure.Receivables;

/// <summary>
/// Default <see cref="IProvisionJournalPoster"/>: a documented stub that books nothing in the ledger. The general ledger is
/// ported with the accounting slice (B3); until then the provision posting is recorded without a journal entry. Register
/// another poster before <see cref="ProvisionInfrastructureRegistration.AddProvisionInfrastructure"/> to replace it.
/// </summary>
public sealed class UnpostedProvisionJournalPoster : IProvisionJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAsync(ProvisionJournalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult<Guid?>(null);
    }
}
