// <copyright file="OaiInvoiceStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The states of an invoice. NEW to ERROR are told by the service; QUEUED and FAILED are local.</summary>
public static class OaiInvoiceStates
{
    /// <summary>Waiting for the transmission.</summary>
    public const string Queued = "QUEUED";

    /// <summary>Accepted by the service.</summary>
    public const string New = "NEW";

    /// <summary>Sent on.</summary>
    public const string Sent = "SENT";

    /// <summary>Received.</summary>
    public const string Received = "RECEIVED";

    /// <summary>Completed.</summary>
    public const string Done = "DONE";

    /// <summary>Refused by the service or the exchange.</summary>
    public const string Error = "ERROR";

    /// <summary>The transmission gave up.</summary>
    public const string Failed = "FAILED";

    /// <summary>Gets all states.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, New, Sent, Received, Done, Error, Failed];

    /// <summary>Reads a state told by the service.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The state, or <see langword="null"/> when it is unknown.</returns>
    public static string? FromRemote(string? value) => All.FirstOrDefault(s => string.Equals(s, value, StringComparison.OrdinalIgnoreCase));
}
