// <copyright file="ArubaFinancialCommunicationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The states of a financial communication.</summary>
public static class ArubaFinancialCommunicationStatuses
{
    /// <summary>The file was stored and is not sent yet.</summary>
    public const string Pending = "pending";

    /// <summary>The file was sent to Aruba.</summary>
    public const string Submitted = "submitted";

    /// <summary>The Tax Agency processed the communication.</summary>
    public const string Completed = "completed";

    /// <summary>Aruba or the Tax Agency refused the communication.</summary>
    public const string Error = "error";

    /// <summary>Tells whether the state can not change any more.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when the communication is settled.</returns>
    public static bool IsFinal(string status) => status is not (Pending or Submitted);
}
