// <copyright file="EsterometroListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Esterometro;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The columns the grid of the self-invoices can filter and sort on.</summary>
public static class EsterometroListings
{
    /// <summary>Gets the columns of the self-invoices.</summary>
    public static GridColumnMap<SelfInvoice> SelfInvoices { get; } = new GridColumnMap<SelfInvoice>()
        .Add("id", x => x.Id)
        .Add("document_type", x => x.DocumentType)
        .Add("status", x => x.Status)
        .Add("sdi_status", x => x.SdiStatus)
        .Add("passive_invoice_id", x => x.PassiveInvoiceId)
        .Add("supplier_id", x => x.SupplierId)
        .Add("document_number", x => x.DocumentNumber)
        .Add("fiscal_year", x => x.FiscalYear)
        .Add("sequential_number", x => x.SequentialNumber)
        .Add("supplier_name", x => x.SupplierName)
        .Add("supplier_country_code", x => x.SupplierCountryCode)
        .Add("integration_date", x => x.IntegrationDate)
        .Add("transmission_deadline_date", x => x.TransmissionDeadlineDate)
        .Add("taxable_amount_eur", x => x.TaxableAmountEur)
        .Add("vat_amount_eur", x => x.VatAmountEur)
        .Add("gross_amount_eur", x => x.GrossAmountEur)
        .Add("is_vat_reconciled", x => x.IsVatReconciled)
        .Add("created_at", x => x.CreatedAt);
}
