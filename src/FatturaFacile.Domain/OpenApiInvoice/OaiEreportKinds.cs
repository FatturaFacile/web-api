// <copyright file="OaiEreportKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The kinds of the French reporting rows.</summary>
public static class OaiEreportKinds
{
    /// <summary>A transaction or payment report.</summary>
    public const string Report = "report";

    /// <summary>A payment notification.</summary>
    public const string PaymentNotification = "payment_notification";
}
