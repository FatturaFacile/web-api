// <copyright file="IAuditLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Appends entries to the probative audit ledger of the current tenant. The entry is added to the unit of work: it is stored with
/// the changes of the caller, so that the record and the entry that proves it are committed together.
/// </summary>
public interface IAuditLedger
{
    /// <summary>
    /// Appends an entry.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry was added.</returns>
    public Task AppendAsync(AppendAuditEntry entry, CancellationToken cancellationToken);
}
