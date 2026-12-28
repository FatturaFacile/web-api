// <copyright file="CreatePaymentLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="CreatePaymentLinkCommand"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="links">The links.</param>
/// <param name="reader">The gateway settings.</param>
/// <param name="resolver">The drivers.</param>
/// <param name="translator">The translations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePaymentLinkCommandHandler(IRepository<Invoice> invoices, IRepository<PortalPaymentLink> links, PaymentGatewaySettingsReader reader, PaymentGatewayResolver resolver, ITranslator translator, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreatePaymentLinkCommand, PaymentLinkDto>
{
    /// <inheritdoc/>
    public Task<PaymentLinkDto> Handle(CreatePaymentLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsPayable(Invoice invoice) =>
        !invoice.IsProforma && !invoice.IsCreditNote && invoice.OutstandingAmount > 0m && IsOnlineCurrency(invoice.Currency);

    private static bool IsOnlineCurrency(string currency) =>
        string.Equals(currency, "EUR", StringComparison.Ordinal) || string.Equals(currency, "CHF", StringComparison.Ordinal);

    private static bool IsOffered(string method, IPaymentLinkGateway gateway, PaymentGatewaySetting? setting) =>
        gateway.SupportedMethods.Contains(method, StringComparer.Ordinal) && setting?.AllowedPaymentMethods?.Contains(method, StringComparer.Ordinal) != false;

    private static bool IsSafeUrl(string url) =>
        url.Length <= PortalPaymentLink.UrlMaxLength
        && (url.StartsWith("/local-payment/", StringComparison.Ordinal)
            || (Uri.TryCreate(url, UriKind.Absolute, out var parsed) && string.Equals(parsed.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)));

    private async Task<PaymentLinkDto> HandleCoreAsync(CreatePaymentLinkCommand request, CancellationToken cancellationToken)
    {
        var invoiceId = request.InvoiceId!.Value;
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        if (!IsPayable(invoice))
        {
            throw RequestValidationException.ForField("invoice_id", "The invoice has nothing to collect online.");
        }

        if (await links.AnyAsync(l => l.InvoiceId == invoiceId && l.Status == PortalPaymentLink.OpenStatus, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("invoice_id", "A payment link is already open for the invoice.");
        }

        var setting = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        var gateway = resolver.Find(setting?.Provider ?? PaymentProviders.Local)
            ?? throw RequestValidationException.ForField("gateway", "No online payment provider is configured for this company.");
        var method = request.PaymentMethod;
        if (method is not null && !IsOffered(method, gateway, setting))
        {
            throw RequestValidationException.ForField("payment_method", "The payment method is not offered.");
        }

        // Saved before the provider is called, so that an interrupted call leaves a trace; only an open link blocks another.
        var link = new PortalPaymentLink(invoice.Id, gateway.Name, method, invoice.OutstandingAmount, invoice.Currency);
        link.AssignTenant(invoice.TenantId);
        link.Pend();
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = invoice.InvoiceNumber };
        var description = await translator.TranslateAsync("integrations.payments.link_description", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? ("Invoice " + invoice.InvoiceNumber);
        try
        {
            var page = await gateway.CreatePageAsync(
                new PaymentGatewayRequest(link.Id, link.Amount, link.Currency, description, method, request.PublicBaseUrl),
                reader.Credentials(setting),
                cancellationToken).ConfigureAwait(false);
            if (!IsSafeUrl(page.Url) || page.Reference.Length is 0 or > PortalPaymentLink.ShortTextMaxLength)
            {
                throw new PaymentGatewayException("The payment provider returned an unusable page.");
            }

            link.Open(page.Reference, page.Url);
        }
        catch (PaymentGatewayException exception)
        {
            link.Fail();
            links.Update(link);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw RequestValidationException.ForField("gateway", exception.Message);
        }

        links.Update(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PaymentLinkDto>(link);
    }
}
