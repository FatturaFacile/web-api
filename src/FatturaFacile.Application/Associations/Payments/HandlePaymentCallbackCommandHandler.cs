// <copyright file="HandlePaymentCallbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Handles <see cref="HandlePaymentCallbackCommand"/>.</summary>
/// <param name="resolver">The payment drivers.</param>
/// <param name="crossTenantLinks">The cross-tenant reader of the links.</param>
/// <param name="links">The payment links.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="recorder">The payment recorder.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="options">The options.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class HandlePaymentCallbackCommandHandler(
    PaymentGatewayResolver resolver,
    ICrossTenantReader<AssociationPaymentLink> crossTenantLinks,
    IRepository<AssociationPaymentLink> links,
    IRepository<AssociationFeeInstalment> instalments,
    AssociationFeePaymentRecorder recorder,
    ITenantProvider tenants,
    IOptions<AssociationOptions> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<HandlePaymentCallbackCommand, PaymentCallbackResultDto>
{
    /// <inheritdoc/>
    public Task<PaymentCallbackResultDto> Handle(HandlePaymentCallbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ForbiddenAccessException Unsigned() =>
        new("associations.payment_signature_invalid", "The payment confirmation is not signed.");

    private async Task<PaymentCallbackResultDto> HandleCoreAsync(HandlePaymentCallbackCommand request, CancellationToken cancellationToken)
    {
        var gateway = resolver.Find(PaymentProviders.Local);
        var secret = options.Value.PaymentWebhookSecret;
        if (gateway is null || string.IsNullOrWhiteSpace(secret))
        {
            throw Unsigned();
        }

        PaymentConfirmation? confirmation;
        try
        {
            confirmation = gateway.ReadWebhook(request.Body, request.Signature, new PaymentGatewayCredentials(SecretKey: null, secret));
        }
        catch (PaymentGatewayException)
        {
            throw Unsigned();
        }

        if (confirmation is null)
        {
            return new PaymentCallbackResultDto("ignored");
        }

        var provider = gateway.Name;
        var reference = confirmation.Reference;
        var found = await crossTenantLinks.ListAsync(l => l.Provider == provider && l.ProviderReference == reference, cancellationToken).ConfigureAwait(false);
        var candidate = found.Count > 0 ? found[0] : null;
        if (candidate?.TenantId is not { } tenantId)
        {
            throw AssociationErrors.NotFound("Unknown payment reference.");
        }

        tenants.SetTenant(tenantId);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var link = await links.GetByIdAsync(candidate.Id, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Unknown payment reference.");
            if (!string.Equals(link.Status, AssociationPaymentLink.PendingStatus, StringComparison.Ordinal))
            {
                return new PaymentCallbackResultDto(link.Status);
            }

            if (!confirmation.Paid)
            {
                link.Status = AssociationPaymentLink.FailedStatus;
            }
            else
            {
                if (confirmation.Amount != link.Amount)
                {
                    throw AssociationErrors.RuleViolation("associations.payment_amount_mismatch", "The confirmed amount does not match the payment link.");
                }

                var instalment = await instalments.GetByIdAsync(link.FeeInstalmentId, cancellationToken).ConfigureAwait(false)
                    ?? throw AssociationErrors.NotFound("Fee instalment not found.");
                var now = timeProvider.GetUtcNow().UtcDateTime;
                var payment = await recorder.RecordAsync(
                    instalment,
                    link.Amount,
                    DateOnly.FromDateTime(now),
                    AssociationFeePayment.OnlineMethod,
                    link.ProviderReference,
                    cancellationToken).ConfigureAwait(false);
                link.Status = AssociationPaymentLink.PaidStatus;
                link.PaidAt = now;
                link.FeePaymentId = payment.Id;
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return new PaymentCallbackResultDto(link.Status);
        }
    }
}
