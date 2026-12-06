// <copyright file="SbcCustomerDossierListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// Listing rules of the customer dossier records: the grid columns and the order.
/// </summary>
public sealed class SbcCustomerDossierListing : ISbcListing<SbcCustomerDossier>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcCustomerDossier> Columns { get; } = new GridColumnMap<SbcCustomerDossier>()
        .Add("id", e => e.Id)
        .Add("parent_dossier_id", e => e.ParentDossierId)
        .Add("contact_id", e => e.ContactId)
        .Add("customer_code", e => e.CustomerCode)
        .Add("company_name", e => e.CompanyName)
        .Add("hierarchy_role", e => e.HierarchyRole)
        .Add("country", e => e.Country)
        .Add("currency", e => e.Currency)
        .Add("uid_number", e => e.UidNumber)
        .Add("vat_number", e => e.VatNumber)
        .Add("fiscal_code", e => e.FiscalCode)
        .Add("sdi_code", e => e.SdiCode)
        .Add("pec_email", e => e.PecEmail)
        .Add("qr_iban", e => e.QrIban)
        .Add("credit_limit", e => e.CreditLimit)
        .Add("current_exposure", e => e.CurrentExposure)
        .Add("overdue_balance", e => e.OverdueBalance)
        .Add("insolvency_status", e => e.InsolvencyStatus)
        .Add("risk_score", e => e.RiskScore)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcCustomerDossier> Order(IQueryable<SbcCustomerDossier> query) =>
        query.OrderBy(e => e.CompanyName).ThenBy(e => e.Id);
}
