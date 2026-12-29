// <copyright file="BillingIssues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Why an invoice or quote cannot be printed yet; the client translates the codes.</summary>
public static class BillingIssues
{
    /// <summary>The sender lacks a name, street, postal code or town.</summary>
    public const string SenderIncomplete = "sender_incomplete";

    /// <summary>The customer lacks a name, postal code or town.</summary>
    public const string CustomerIncomplete = "customer_incomplete";

    /// <summary>The number holds no letter or digit.</summary>
    public const string NumberMissing = "number_missing";

    /// <summary>The document has no date.</summary>
    public const string DateMissing = "date_missing";

    /// <summary>A line has a price but no quantity.</summary>
    public const string LineIncomplete = "line_incomplete";

    /// <summary>The total is not above zero.</summary>
    public const string NoAmount = "no_amount";

    /// <summary>The total is above what a QR-bill can carry.</summary>
    public const string TooLarge = "too_large";

    /// <summary>The number has letters, which a QR reference cannot hold: a reference of digits must be entered.</summary>
    public const string NumberNeedsReference = "number_needs_reference";
}
