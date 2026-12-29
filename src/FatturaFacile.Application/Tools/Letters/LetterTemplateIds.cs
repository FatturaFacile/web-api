// <copyright file="LetterTemplateIds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>The starting texts offered for a letter; the client names each one from its identifier.</summary>
public static class LetterTemplateIds
{
    /// <summary>The template with its own salutation.</summary>
    public const string Dismissal = "dismissal";

    /// <summary>Gets the templates in the order offered.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "resignation",
        Dismissal,
        "work_certificate",
        "interim_certificate",
        "employment_confirmation",
        "payment_reminder",
        "invoice_dispute",
        "order_confirmation",
        "quote_request",
        "contract_cancellation",
        "health_insurance_cancellation",
        "tenancy_termination",
    ];

    /// <summary>Gets the certificates, which address nobody and have no salutation or closing formula.</summary>
    public static IReadOnlySet<string> Certificates { get; } =
        new HashSet<string>(StringComparer.Ordinal) { "work_certificate", "interim_certificate", "employment_confirmation" };
}
