// <copyright file="IntercompanyDocumentSignalInterceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FatturaFacile.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Notes the sales documents a save posts or settles, whatever code path wrote them, for the intercompany hooks that run
/// after the command. Nothing is written here; a signal of a save that is rolled back is discarded by the reader, which
/// reads the document again.
/// </summary>
/// <param name="signals">The signals of the scope.</param>
public sealed class IntercompanyDocumentSignalInterceptor(IntercompanyDocumentSignals signals) : SaveChangesInterceptor
{
    /// <inheritdoc/>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Capture(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc/>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Capture(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static bool IsNowPosted(EntityEntry<Invoice> entry)
    {
        var posted = string.Equals(entry.Entity.Status, InvoiceStatuses.Posted, StringComparison.Ordinal);
        return posted && (entry.State == EntityState.Added || (entry.State == EntityState.Modified && !WasPosted(entry)));
    }

    private static bool WasPosted(EntityEntry<Invoice> entry) =>
        string.Equals(entry.Property(i => i.Status).OriginalValue, InvoiceStatuses.Posted, StringComparison.Ordinal);

    /// <summary>
    /// Tells whether the save settles a document. An update of an untracked document marks every column changed and keeps no
    /// original value, so a settled document may be signalled again: the payment sync ignores a payment it already carried.
    /// </summary>
    /// <param name="entry">The tracked document.</param>
    /// <returns><see langword="true"/> when the save settles it.</returns>
    private static bool IsNowPaid(EntityEntry<Invoice> entry)
    {
        var paid = !entry.Entity.IsCreditNote && string.Equals(entry.Entity.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal);
        return paid && IsNewValue(entry);
    }

    private static bool IsNewValue(EntityEntry<Invoice> entry) =>
        entry.State == EntityState.Added || (entry.State == EntityState.Modified && entry.Property(i => i.PaymentStatus).IsModified);

    private void Capture(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<Invoice>())
        {
            if (entry.Entity.TenantId is not { } tenantId || entry.Entity.IsProforma)
            {
                continue;
            }

            if (IsNowPosted(entry))
            {
                signals.Add(new IntercompanyDocumentSignal(tenantId, entry.Entity.Id, IsPayment: false));
            }

            if (IsNowPaid(entry))
            {
                signals.Add(new IntercompanyDocumentSignal(tenantId, entry.Entity.Id, IsPayment: true));
            }
        }
    }
}
