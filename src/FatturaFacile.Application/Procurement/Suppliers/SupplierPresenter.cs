// <copyright file="SupplierPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Maps a supplier to the response contract.
/// </summary>
public static class SupplierPresenter
{
    /// <summary>
    /// Maps a supplier.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="category">The category of the supplier, or <see langword="null"/>.</param>
    /// <returns>The response record.</returns>
    public static SupplierDto Map(Supplier supplier, SupplierCategory? category)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return new SupplierDto(
            supplier.Id,
            supplier.SupplierCode,
            supplier.CompanyName,
            supplier.VatNumber,
            supplier.FiscalCode,
            supplier.Status,
            supplier.IsApprovedVendor,
            supplier.Rating,
            supplier.CreditLimit,
            supplier.Currency,
            supplier.PaymentTermsCode,
            supplier.Incoterms,
            supplier.IsLocked,
            supplier.ContactId,
            supplier.QualificationStatus,
            supplier.QualifiedAt,
            supplier.QualificationReviewDate,
            ProcurementDecimal.Text(supplier.OverReceiptTolerancePercent),
            ProcurementDecimal.Text(supplier.PriceTolerancePercent),
            category is null ? null : new SupplierCategoryDto(category.Id, category.Code, category.Name, category.Description, category.IsActive),
            supplier.CreatedAt);
    }
}
