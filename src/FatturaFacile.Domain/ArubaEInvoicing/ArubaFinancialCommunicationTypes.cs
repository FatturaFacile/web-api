// <copyright file="ArubaFinancialCommunicationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The types of a financial communication sent through Aruba.</summary>
public static class ArubaFinancialCommunicationTypes
{
    /// <summary>The data of the issued invoices.</summary>
    public const string Issued = "DTE";

    /// <summary>The data of the received invoices.</summary>
    public const string Received = "DTR";

    /// <summary>The cancellation of a communication.</summary>
    public const string Cancellation = "ANN";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Issued, Received, Cancellation];
}
