// <copyright file="ArubaEsitoStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The states of an answer of the buyer.</summary>
public static class ArubaEsitoStatuses
{
    /// <summary>The answer was sent to Aruba.</summary>
    public const string Submitted = "submitted";

    /// <summary>The SDI accepted the answer.</summary>
    public const string Accepted = "accepted";

    /// <summary>Aruba or the SDI refused the answer.</summary>
    public const string Error = "error";

    /// <summary>Tells whether the state can not change any more.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when the answer is settled.</returns>
    public static bool IsFinal(string status) => !string.Equals(status, Submitted, StringComparison.Ordinal);
}
