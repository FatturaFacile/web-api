// <copyright file="EbillHubDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Sends an issued invoice through the biller profile: as an eBill when the customer is subscribed, and through the fallback channel of
/// the profile otherwise or when the user forces it.
/// </summary>
/// <param name="store">The biller profiles.</param>
/// <param name="factory">The factory of the transmissions.</param>
/// <param name="transmissions">The transmission look-ups.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="delivery">The delivery.</param>
/// <param name="fallback">The fallback channel.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EbillHubDispatcher(
    EbillBillerStore store,
    EbillHubTransmissionFactory factory,
    EbillTransmissionStore transmissions,
    EbillTransmissionLifecycle lifecycle,
    EbillHubDelivery delivery,
    EbillHubFallback fallback,
    IUnitOfWork unitOfWork)
{
    private const int SuffixLength = 12;
    private const string SuffixAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Sends an invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="billerProfileId">The biller profile; the oldest active one when <see langword="null"/>.</param>
    /// <param name="forceFallback">Whether the fallback channel is used even when the customer is subscribed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new transmission with the outcome of its delivery.</returns>
    public Task<EbillTransmission> DispatchAsync(Guid invoiceId, Guid? billerProfileId, bool forceFallback, CancellationToken cancellationToken) =>
        DispatchCoreAsync(invoiceId, billerProfileId, forceFallback, cancellationToken);

    private async Task<EbillTransmission> DispatchCoreAsync(Guid invoiceId, Guid? billerProfileId, bool forceFallback, CancellationToken cancellationToken)
    {
        var profile = await ResolveProfileAsync(billerProfileId, cancellationToken).ConfigureAwait(false);
        var billerId = BillerIdValidator.Normalize(profile.BillerId);
        if (!BillerIdValidator.IsValid(billerId))
        {
            throw HubErrors.BillerIdInvalid();
        }

        var data = await factory.LoadAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (await transmissions.HasActiveAsync(invoiceId, exceptId: null, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException(EbillErrors.AlreadyTransmitted, "This invoice already has an active eBill transmission.");
        }

        var subscription = await factory.FindSubscriptionAsync(data.Invoice.ContactId, profile.Id, cancellationToken).ConfigureAwait(false);
        var viaNetwork = !forceFallback && EbillHubTransmissionFactory.CanReceive(subscription);
        var key = $"hub-{invoiceId:D}-{RandomNumberGenerator.GetString(SuffixAlphabet, SuffixLength)}";
        var transmission = viaNetwork
            ? await factory.BuildNetworkAsync(data, profile, subscription!, key, cancellationToken).ConfigureAwait(false)
            : EbillHubTransmissionFactory.BuildFallback(data, billerId, key);
        transmission.AssignBillerProfile(profile.Id);
        await transmissions.AddAsync(transmission, cancellationToken).ConfigureAwait(false);
        await lifecycle.PrepareAsync(transmission, cancellationToken).ConfigureAwait(false);
        await lifecycle.TransitionAsync(transmission, EbillTransmissionStatuses.Queued, EbillEventSources.User, note: null, cancellationToken).ConfigureAwait(false);
        if (viaNetwork)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await delivery.DeliverAsync(transmission, profile, data.Invoice.InvoiceNumber).ConfigureAwait(false);
            return transmission;
        }

        await fallback.ExecuteAsync(transmission, profile, forceFallback ? EbillHubFallback.Forced : EbillHubFallback.NotSubscribed, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return transmission;
    }

    private async Task<EbillBillerProfile> ResolveProfileAsync(Guid? billerProfileId, CancellationToken cancellationToken)
    {
        var profile = billerProfileId is { } id
            ? await store.FindAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HubErrors.InvalidBiller()
            : await store.FindDefaultAsync(cancellationToken).ConfigureAwait(false) ?? throw HubErrors.NoBiller();
        return profile.Active ? profile : throw HubErrors.BillerInactive();
    }
}
