// <copyright file="SupplierListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The columns of the supplier list that the grid protocol can sort, filter and enumerate. Money columns are compared as
/// doubles because SQLite cannot order or compare decimals.
/// </summary>
public static class SupplierListing
{
    /// <summary>
    /// Gets the grid columns of the supplier list.
    /// </summary>
    public static GridColumnMap<Supplier> Columns { get; } = new GridColumnMap<Supplier>()
        .Add("id", s => s.Id)
        .Add("supplier_code", s => s.SupplierCode)
        .Add("company_name", s => s.CompanyName)
        .Add("vat_number", s => s.VatNumber)
        .Add("fiscal_code", s => s.FiscalCode)
        .Add("status", s => s.Status)
        .Add("is_approved_vendor", s => s.IsApprovedVendor)
        .Add("rating", s => s.Rating)
        .Add("credit_limit", s => (double)s.CreditLimit)
        .Add("currency", s => s.Currency)
        .Add("payment_terms_code", s => s.PaymentTermsCode)
        .Add("incoterms", s => s.Incoterms)
        .Add("is_locked", s => s.IsLocked)
        .Add("contact_id", s => s.ContactId)
        .Add("supplier_category_id", s => s.SupplierCategoryId)
        .Add("qualification_status", s => s.QualificationStatus)
        .Add("qualified_at", s => s.QualifiedAt)
        .Add("qualification_review_date", s => s.QualificationReviewDate)
        .Add("created_at", s => s.CreatedAt);
}
