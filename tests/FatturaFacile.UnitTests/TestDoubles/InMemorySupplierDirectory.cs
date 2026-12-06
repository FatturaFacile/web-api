// <copyright file="InMemorySupplierDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The supplier directory over the in-memory suppliers: deleted suppliers are kept in the list, as the EF directory sees them.
/// </summary>
/// <param name="suppliers">The in-memory suppliers.</param>
public sealed class InMemorySupplierDirectory(IRepository<Supplier> suppliers) : ISupplierDirectory
{
    public Task<bool> CodeExistsAsync(string supplierCode, CancellationToken cancellationToken) =>
        suppliers.AnyAsync(s => s.SupplierCode == supplierCode, cancellationToken);

    public Task<bool> IsRegisteredAsync(Guid contactId, CancellationToken cancellationToken) =>
        suppliers.AnyAsync(s => s.Id == contactId, cancellationToken);
}
