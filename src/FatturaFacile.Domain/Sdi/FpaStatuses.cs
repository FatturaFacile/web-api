// <copyright file="FpaStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The lifecycle of an electronic invoice envelope and its legal transitions.
/// </summary>
public static class FpaStatuses
{
    /// <summary>Not validated yet.</summary>
    public const string Draft = "draft";

    /// <summary>Validated.</summary>
    public const string Validated = "validated";

    /// <summary>Validation or transmission failed.</summary>
    public const string ValidationFailed = "validation_failed";

    /// <summary>Signed.</summary>
    public const string DigitallySigned = "signed";

    /// <summary>Waiting for the transmission.</summary>
    public const string Queued = "queued";

    /// <summary>Handed to SDI.</summary>
    public const string Transmitted = "transmitted";

    /// <summary>Delivered to the recipient (RC).</summary>
    public const string Delivered = "delivered";

    /// <summary>Not delivered (MC).</summary>
    public const string Undelivered = "undelivered";

    /// <summary>Rejected by SDI (NS).</summary>
    public const string Rejected = "rejected";

    /// <summary>Accepted by the public administration (NE EC01).</summary>
    public const string PaAccepted = "pa_accepted";

    /// <summary>Refused by the public administration (NE EC02).</summary>
    public const string PaRejected = "pa_rejected";

    /// <summary>The public administration did not answer in time (DT).</summary>
    public const string DeadlinePassed = "deadline_passed";

    /// <summary>Transmission attested without delivery (AT).</summary>
    public const string TransmittedAttested = "transmitted_attested";

    /// <summary>A received file still to process.</summary>
    public const string InboundReceived = "inbound_received";

    /// <summary>A received file turned into a supplier invoice.</summary>
    public const string InboundProcessed = "inbound_processed";

    private static readonly Dictionary<string, string[]> Transitions = new(StringComparer.Ordinal)
    {
        [Draft] = [Validated, ValidationFailed],
        [ValidationFailed] = [Validated, ValidationFailed],
        [Validated] = [DigitallySigned, Queued, ValidationFailed],
        [DigitallySigned] = [Queued],
        [Queued] = [Transmitted],
        [Transmitted] = [Delivered, Undelivered, Rejected, TransmittedAttested, PaAccepted, PaRejected, DeadlinePassed],
        [Undelivered] = [Delivered, TransmittedAttested, PaAccepted, PaRejected, DeadlinePassed],
        [Delivered] = [PaAccepted, PaRejected, DeadlinePassed],
        [InboundReceived] = [InboundProcessed],
    };

    /// <summary>
    /// Tells whether an envelope may move from one status to another.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns><see langword="true"/> when the transition is legal.</returns>
    public static bool CanTransition(string from, string to) =>
        Transitions.TryGetValue(from, out var next) && next.Contains(to, StringComparer.Ordinal);
}
