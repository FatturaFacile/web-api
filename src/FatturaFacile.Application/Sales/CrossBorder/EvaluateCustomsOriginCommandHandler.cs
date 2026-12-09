// <copyright file="EvaluateCustomsOriginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Handles <see cref="EvaluateCustomsOriginCommand"/>. Storing the outcome is a change of the invoice: a paid invoice or
/// one SDI has refuses it (403).
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="tenants">The companies.</param>
/// <param name="contacts">The customers.</param>
/// <param name="agreements">The free trade agreements.</param>
/// <param name="metadataStore">The SDI state of the invoices.</param>
public sealed class EvaluateCustomsOriginCommandHandler(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts,
    IRepository<FreeTradeAgreement> agreements,
    IRepository<SdiInvoiceMetadata> metadataStore)
    : IRequestHandler<EvaluateCustomsOriginCommand, CustomsOriginDto>
{
    private static readonly string[] SdiLockedStatuses = [SdiInvoiceStatuses.Sending, SdiInvoiceStatuses.Delivered, SdiInvoiceStatuses.Accepted];

    /// <inheritdoc />
    public Task<CustomsOriginDto> Handle(EvaluateCustomsOriginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsOriginDto> HandleCoreAsync(EvaluateCustomsOriginCommand request, CancellationToken cancellationToken)
    {
        var id = request.InvoiceId;
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        if (request.Apply)
        {
            await EnsureChangeableAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        var tenantId = invoice.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var lines = await items.ListAsync(i => i.InvoiceId == id, cancellationToken).ConfigureAwait(false);
        var active = await agreements.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);

        var evaluation = CustomsOriginRules.Evaluate(new CustomsOriginInput(invoice, lines, tenant, contact?.Country, active, request.CustomsAuthNumber));
        var language = CustomsOriginRules.Language(request.Locale ?? CultureInfo.CurrentUICulture.Name);
        var text = CustomsOriginRules.Declaration(evaluation, language);
        if (request.Apply)
        {
            invoice.ApplyOriginDeclaration(evaluation.Agreement?.Id, text, evaluation.DutyExemptionEligible);
        }

        return new CustomsOriginDto(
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
            evaluation.DutyExemptionEligible,
            language,
            text,
            request.Apply);
    }

    private async Task EnsureChangeableAsync(Invoice document, CancellationToken cancellationToken)
    {
        var invoiceId = document.Id;
        if (string.Equals(document.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal)
            || await metadataStore.AnyAsync(m => m.InvoiceId == invoiceId && SdiLockedStatuses.Contains(m.SdiStatus), cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException("A paid invoice or an invoice transmitted to SDI cannot be changed.");
        }
    }
}
