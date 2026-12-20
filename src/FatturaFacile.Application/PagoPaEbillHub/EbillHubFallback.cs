// <copyright file="EbillHubFallback.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Sends an invoice through the fallback channel of its biller profile instead of the eBill network. The e-mail and the letter are
/// produced outside this service, so the hub records the channel with a reference of the hand-over and the event of the trail.
/// </summary>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="clock">The clock.</param>
public sealed class EbillHubFallback(EbillTransmissionLifecycle lifecycle, IDateTimeProvider clock)
{
    /// <summary>The invoice goes through the fallback channel because its customer is not subscribed.</summary>
    public const string NotSubscribed = "not_subscribed";

    /// <summary>The invoice goes through the fallback channel because the user asked for it.</summary>
    public const string Forced = "forced";

    /// <summary>The invoice goes through the fallback channel because a user asked for it on a transmission.</summary>
    public const string Requested = "requested";

    private const int ReferenceLength = 10;
    private const string ReferenceAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Records that the invoice goes through the fallback channel; the caller saves.</summary>
    /// <param name="transmission">The tracked transmission.</param>
    /// <param name="profile">The biller profile that sends it.</param>
    /// <param name="reason">Why the fallback is used, <see cref="NotSubscribed"/> or <see cref="Forced"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the change is staged.</returns>
    public Task ExecuteAsync(EbillTransmission transmission, EbillBillerProfile profile, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        var at = clock.UtcNow;
        var reference = "FB-" + RandomNumberGenerator.GetString(ReferenceAlphabet, ReferenceLength);
        transmission.RecordFallback(profile.FallbackChannel, reference, at);
        var entry = transmission.Event(
            "fallback_triggered",
            EbillEventSources.User,
            at,
            details: EbillDetails.Of(("method", profile.FallbackChannel), ("reference", reference), ("reason", reason), ("delay_hours", profile.FallbackDelayHours)));
        return lifecycle.AppendAsync(entry, cancellationToken);
    }
}
