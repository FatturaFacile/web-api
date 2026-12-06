// <copyright file="ISupplierDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Looks suppliers up the way the registration rules need it: across the whole tenant and including the suppliers that were
/// deleted (a deleted supplier still holds its code and its contact).
/// </summary>
public interface ISupplierDirectory
{
    /// <summary>
    /// Determines whether a supplier code is taken in the active tenant, by a live or a deleted supplier.
    /// </summary>
    /// <param name="supplierCode">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a supplier uses the code.</returns>
    public Task<bool> CodeExistsAsync(string supplierCode, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether a contact is already a supplier, live or deleted.
    /// </summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a supplier record exists for the contact.</returns>
    public Task<bool> IsRegisteredAsync(Guid contactId, CancellationToken cancellationToken);
}
