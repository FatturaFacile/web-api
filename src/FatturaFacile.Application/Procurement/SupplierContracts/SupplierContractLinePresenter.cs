// <copyright file="SupplierContractLinePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Maps the agreement lines to the response contract.
/// </summary>
public static class SupplierContractLinePresenter
{
    /// <summary>
    /// Maps an agreement line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The response record.</returns>
    public static SupplierContractLineDto Map(SupplierContractLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new SupplierContractLineDto(
            line.Id,
            line.SupplierContractId,
            line.SupplierCatalogId,
            line.Description,
            line.Uom,
            ProcurementDecimal.Text(line.UnitPrice, SupplierContractLine.Scale),
            ProcurementDecimal.Text(line.TaxRate),
            ProcurementDecimal.Text(line.CommittedQuantity, SupplierContractLine.Scale),
            ProcurementDecimal.Text(line.ReleasedQuantity, SupplierContractLine.Scale),
            ProcurementDecimal.Text(line.RemainingQuantity, SupplierContractLine.Scale),
            line.PriceValidFrom,
            line.PriceValidTo);
    }
}
