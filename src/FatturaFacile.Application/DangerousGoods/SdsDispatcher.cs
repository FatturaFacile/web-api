// <copyright file="SdsDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Chooses the revision a customer gets and records and sends each delivery.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="deliveries">The ledger.</param>
/// <param name="storage">The file storage.</param>
/// <param name="mailer">The outgoing mail port of the safety sheets.</param>
/// <param name="clock">The clock.</param>
public sealed class SdsDispatcher(
    IRepository<SdsDocumentRevision> revisions,
    IRepository<CustomerSdsDelivery> deliveries,
    SafetySheetFileStorage storage,
    ISafetySheetMailer mailer,
    IDateTimeProvider clock)
{
    private static readonly string[] SentStatuses = ["queued", "sent", "delivered"];
    private static readonly string[] Fallback = ["it", "de", "fr", "en"];

    /// <summary>Picks the active revision in the wanted language, else in a fallback one.</summary>
    /// <param name="customer">The customer.</param>
    /// <param name="productId">The product.</param>
    /// <param name="language">The wanted language; the customer's when not stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision, or none.</returns>
    public Task<SdsDocumentRevision?> ResolveAsync(Contact customer, Guid productId, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return ResolveCoreAsync(customer, productId, language, cancellationToken);
    }

    private async Task<SdsDocumentRevision?> ResolveCoreAsync(Contact customer, Guid productId, string? language, CancellationToken cancellationToken)
    {
        var active = await revisions.ListAsync(r => r.ProductId == productId && r.Status == SdsDocumentRevision.Active, cancellationToken).ConfigureAwait(false);
        var wanted = language ?? CustomerLanguage(customer);
        return new[] { wanted }.Concat(Fallback).Select(l => active.FirstOrDefault(r => string.Equals(r.Language, l, StringComparison.Ordinal))).FirstOrDefault(r => r is not null);
    }

    /// <summary>Tells whether a customer already got a revision.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="revisionId">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether a delivery is queued or done.</returns>
    public Task<bool> AlreadyDeliveredAsync(Guid customerId, Guid revisionId, CancellationToken cancellationToken) =>
        deliveries.AnyAsync(
            d => d.CustomerId == customerId && d.SdsDocumentRevisionId == revisionId && SentStatuses.Contains(d.DeliveryStatus),
            cancellationToken);

    /// <summary>Records a delivery and sends it; a failure stays on the ledger entry. The caller saves.</summary>
    /// <param name="customer">The customer.</param>
    /// <param name="revision">The revision.</param>
    /// <param name="trigger">The trigger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    public Task<CustomerSdsDelivery> DeliverAsync(Contact customer, SdsDocumentRevision revision, string trigger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(revision);
        return DeliverCoreAsync(customer, revision, trigger, cancellationToken);
    }

    private async Task<CustomerSdsDelivery> DeliverCoreAsync(Contact customer, SdsDocumentRevision revision, string trigger, CancellationToken cancellationToken)
    {
        var pec = string.IsNullOrEmpty(customer.Pec) || !string.Equals(customer.Country, "IT", StringComparison.OrdinalIgnoreCase) ? null : customer.Pec;
        var delivery = new CustomerSdsDelivery
        {
            CustomerId = customer.Id,
            ProductId = revision.ProductId,
            SdsDocumentRevisionId = revision.Id,
            TriggerType = trigger,
            RecipientEmail = string.IsNullOrEmpty(customer.Email) ? null : customer.Email,
            RecipientPec = pec,
            DispatchChannel = pec is null ? "email" : "pec",
            LanguageSent = revision.Language,
            SdsSha256Snapshot = revision.FileHashSha256,
            DeliveryStatus = "failed",
        };
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        var recipient = pec ?? delivery.RecipientEmail;
        if (recipient is null)
        {
            delivery.ErrorMessage = "NO_RECIPIENT";
            return delivery;
        }

        await SendAsync(delivery, revision, recipient, cancellationToken).ConfigureAwait(false);
        return delivery;
    }

    private static string CustomerLanguage(Contact customer)
    {
        if (customer.DocumentLanguage is { Length: >= 2 } language)
        {
            return language[..2].ToLowerInvariant();
        }

        return customer.Country switch
        {
            "IT" => "it",
            "DE" or "AT" or "CH" => "de",
            "FR" => "fr",
            _ => "en",
        };
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any sending failure is recorded on the evidentiary ledger entry.")]
    private async Task SendAsync(CustomerSdsDelivery delivery, SdsDocumentRevision revision, string recipient, CancellationToken cancellationToken)
    {
        try
        {
            var file = await storage.LoadAsync(revision.FilePath, revision.FileName, "application/pdf", cancellationToken).ConfigureAwait(false);
            if (!string.Equals(Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)), revision.FileHashSha256, StringComparison.Ordinal))
            {
                delivery.ErrorMessage = "SDS_INTEGRITY_MISMATCH";
                return;
            }

            await mailer.SendAsync(revision.VersionNumber, recipient, [file], cancellationToken).ConfigureAwait(false);
            delivery.DeliveryStatus = "sent";
            delivery.SentAt = clock.UtcNow;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            delivery.ErrorMessage = exception.Message.Length > 500 ? exception.Message[..500] : exception.Message;
        }
    }
}
