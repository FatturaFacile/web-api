// <copyright file="IContractOrderSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Reads the lines of the purchase orders that were placed on a framework agreement (the call-off orders), except the
/// cancelled orders (see <see cref="PurchaseOrders.PurchaseOrderContractOrderSource"/>).
/// </summary>
public interface IContractOrderSource
{
    /// <summary>
    /// Lists the lines of the active call-off orders of an agreement.
    /// </summary>
    /// <param name="supplierContractId">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order lines.</returns>
    public Task<IReadOnlyList<ContractOrderLine>> ListAsync(Guid supplierContractId, CancellationToken cancellationToken);
}
