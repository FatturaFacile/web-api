// <copyright file="ContactListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Listing rules of the contacts: the grid columns.
/// </summary>
public static class ContactListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<Contact> Columns { get; } = new GridColumnMap<Contact>()
        .Add("id", c => c.Id)
        .Add("tenant_id", c => c.TenantId)
        .Add("type", c => c.Type)
        .Add("legal_type", c => c.LegalType)
        .Add("country", c => c.Country)
        .Add("company_name", c => c.CompanyName)
        .Add("first_name", c => c.FirstName)
        .Add("last_name", c => c.LastName)
        .Add("email", c => c.Email)
        .Add("phone", c => c.Phone)
        .Add("vat_number", c => c.VatNumber)
        .Add("fiscal_code", c => c.FiscalCode)
        .Add("uid_number", c => c.UidNumber)
        .Add("eori_number", c => c.EoriNumber)
        .Add("sdi_code", c => c.SdiCode)
        .Add("pec", c => c.Pec)
        .Add("document_language", c => c.DocumentLanguage)
        .Add("payment_terms_days", c => c.PaymentTermsDays)
        .Add("price_list_id", c => c.PriceListId)
        .Add("payment_term_id", c => c.PaymentTermId)
        .Add("parent_id", c => c.ParentId)
        .Add("hierarchy_type", c => c.HierarchyType)
        .Add("ebill_status", c => c.EbillStatus)
        .Add("legal_form", c => c.LegalForm)
        .Add("vat_active_status", c => c.VatActiveStatus)
        .Add("is_public_administration", c => c.IsPublicAdministration)
        .Add("is_healthcare_entity", c => c.IsHealthcareEntity)
        .Add("created_at", c => c.CreatedAt)
        .Add("updated_at", c => c.UpdatedAt);

    /// <summary>
    /// Builds the text search of the contact listing: a case-insensitive "contains" over the names, the e-mail address
    /// and the fiscal identifiers.
    /// </summary>
    /// <param name="needle">The lower case text to look for.</param>
    /// <returns>The predicate, translated to SQL by EF Core.</returns>
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "A flat chain of OR conditions translated to a single SQL predicate.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    public static Expression<Func<Contact, bool>> Matches(string needle) => c =>
        (c.CompanyName != null && c.CompanyName.ToLower().Contains(needle))
        || (c.FirstName != null && c.FirstName.ToLower().Contains(needle))
        || (c.LastName != null && c.LastName.ToLower().Contains(needle))
        || (c.Email != null && c.Email.ToLower().Contains(needle))
        || (c.VatNumber != null && c.VatNumber.ToLower().Contains(needle))
        || (c.FiscalCode != null && c.FiscalCode.ToLower().Contains(needle))
        || (c.UidNumber != null && c.UidNumber.ToLower().Contains(needle));
}
