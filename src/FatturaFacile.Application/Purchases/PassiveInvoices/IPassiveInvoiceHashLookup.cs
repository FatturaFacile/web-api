// <copyright file="IPassiveInvoiceHashLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Finds a received document by its hash, including the documents that were deleted: a deleted document still holds its
/// hash (unique per company), so it is reported as already received instead of being registered again (Laravel
/// "PassiveInvoice::withTrashed()->where('document_hash', ...)").
/// </summary>
public interface IPassiveInvoiceHashLookup
{
    /// <summary>
    /// Finds a document of the active tenant by its hash.
    /// </summary>
    /// <param name="documentHash">The hash.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, deleted or not, or <see langword="null"/> when none has the hash.</returns>
    public Task<PassiveInvoice?> FindAsync(string documentHash, CancellationToken cancellationToken);
}
