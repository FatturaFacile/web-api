// <copyright file="EfSelfBillingLock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals.SelfBilling;
using FatturaFacile.Domain.SupplierPortals;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>
/// Takes the write lock of a row with an update that changes nothing, which SQLite and PostgreSQL both hold until the
/// transaction ends, and reloads the tracked record.
/// </summary>
/// <param name="context">The database.</param>
public sealed class EfSelfBillingLock(ApplicationDbContext context) : ISelfBillingLock
{
    /// <inheritdoc />
    public Task LockAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return LockCoreAsync(agreement, cancellationToken);
    }

    /// <inheritdoc />
    public Task LockAsync(SelfBillingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return LockCoreAsync(run, cancellationToken);
    }

    private async Task LockCoreAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken)
    {
        _ = await context.Set<SelfBillingAgreement>()
            .Where(a => a.Id == agreement.Id)
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.SeriesNextNumber, a => a.SeriesNextNumber), cancellationToken)
            .ConfigureAwait(false);
        await context.Entry(agreement).ReloadAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task LockCoreAsync(SelfBillingRun run, CancellationToken cancellationToken)
    {
        _ = await context.Set<SelfBillingRun>()
            .Where(r => r.Id == run.Id)
            .ExecuteUpdateAsync(set => set.SetProperty(r => r.LineCount, r => r.LineCount), cancellationToken)
            .ConfigureAwait(false);
        await context.Entry(run).ReloadAsync(cancellationToken).ConfigureAwait(false);
    }
}
