// <copyright file="CreatePortalInvoiceCheckoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Checkout;

/// <summary>
/// Handles <see cref="CreatePortalInvoiceCheckoutCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="paymentLinks">The payment link repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePortalInvoiceCheckoutCommandHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    IRepository<PortalPaymentLink> paymentLinks,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePortalInvoiceCheckoutCommand, PortalCheckoutDto>
{
    private const string LocalProvider = "local";

    /// <inheritdoc/>
    public Task<PortalCheckoutDto> Handle(CreatePortalInvoiceCheckoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsReplaceable(PortalPaymentLink link, string? paymentMethod) =>
        paymentMethod is not null
        && string.Equals(link.Provider, LocalProvider, StringComparison.Ordinal)
        && !string.Equals(link.PaymentMethod, paymentMethod, StringComparison.Ordinal);

    private async Task<PortalCheckoutDto> HandleCoreAsync(CreatePortalInvoiceCheckoutCommand request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is null || invoice.ContactId != session.ContactId)
        {
            throw PortalErrors.ResourceNotFound("Invoice not found.");
        }

        var openLinks = await paymentLinks.ListAsync(
            l => l.InvoiceId == invoice.Id && l.Status == PortalPaymentLink.OpenStatus,
            cancellationToken).ConfigureAwait(false);
        var link = openLinks.OrderByDescending(l => l.CreatedAt).FirstOrDefault();

        // A page opened at a real provider stays: cancelling it here would not close it there.
        if (link is not null && IsReplaceable(link, request.PaymentMethod))
        {
            var tracked = await paymentLinks.GetByIdAsync(link.Id, cancellationToken).ConfigureAwait(false);
            tracked!.Cancel();
            paymentLinks.Update(tracked);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            link = null;
        }

        link ??= await CreateLinkAsync(invoice, session.TenantId, request.PaymentMethod, cancellationToken).ConfigureAwait(false);

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["provider"] = link.Provider,
            ["payment_method"] = link.PaymentMethod,
        };

        _ = await tokenService.LogActivityAsync(
            session,
            "checkout_started",
            subjectType: "invoice",
            subjectId: invoice.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            metadata: metadata,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return new PortalCheckoutDto(
            invoice.Id,
            link.Provider,
            link.PaymentMethod,
            link.Amount,
            link.Currency,
            link.Url ?? string.Empty);
    }

    private async Task<PortalPaymentLink> CreateLinkAsync(
        Invoice invoice,
        Guid? tenantId,
        string? paymentMethod,
        CancellationToken cancellationToken)
    {
        var amount = invoice.OutstandingAmount;
        if (string.Equals(invoice.InvoiceType, InvoiceTypes.Proforma, StringComparison.Ordinal)
            || amount <= 0m
            || invoice.Currency is not ("EUR" or "CHF"))
        {
            throw PortalErrors.InvoiceNotPayable();
        }

        var link = new PortalPaymentLink(invoice.Id, LocalProvider, paymentMethod, amount, invoice.Currency);
        link.AssignTenant(tenantId);
        link.Open($"local_{link.Id:N}", $"/local-payment/{link.Id:D}");

        await paymentLinks.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return link;
    }
}
