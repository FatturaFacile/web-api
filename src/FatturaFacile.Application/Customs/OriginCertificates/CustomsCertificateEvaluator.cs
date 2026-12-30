// <copyright file="CustomsCertificateEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Reads an invoice and evaluates its preferential origin, as the invoice declaration does.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="tenants">The companies.</param>
/// <param name="contacts">The customers.</param>
/// <param name="agreements">The free trade agreements.</param>
public sealed class CustomsCertificateEvaluator(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts,
    IRepository<FreeTradeAgreement> agreements)
{
    /// <summary>Presents an evaluation.</summary>
    /// <param name="evaluation">The evaluation.</param>
    /// <returns>The presentation.</returns>
    public static CustomsCertificateEvaluationDto Present(CustomsOriginEvaluation evaluation)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        return new CustomsCertificateEvaluationDto(
            evaluation.ExporterCountry,
            evaluation.ImporterCountry,
            evaluation.Agreement?.Id,
            evaluation.Agreement?.Code,
            evaluation.PreferentialValue,
            evaluation.Threshold,
            evaluation.ThresholdCurrency,
            evaluation.AboveThreshold,
            evaluation.AuthorizationNumber,
            evaluation.AuthorizationType,
            evaluation.DeclarationAllowed,
            evaluation.DutyExemptionEligible);
    }

    /// <summary>Reads and evaluates an invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice and its evaluation.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The invoice does not exist in the company.</exception>
    public async Task<CustomsCertificateSource> EvaluateAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.InvalidReference("invoice_id");
        var tenant = await tenants.GetByIdAsync(invoice.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.InvalidReference("invoice_id");
        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var lines = (await items.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Position)
            .ThenBy(i => i.Id)
            .ToList();
        var active = await agreements.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        var evaluation = CustomsOriginRules.Evaluate(new CustomsOriginInput(invoice, lines, tenant, contact?.Country, active, AuthorizationOverride: null));
        return new CustomsCertificateSource(invoice, lines, tenant, contact, evaluation);
    }
}
