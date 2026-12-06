// <copyright file="ConsentProofChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The channels a consent was captured through.
/// </summary>
public static class ConsentProofChannels
{
    /// <summary>
    /// A web form.
    /// </summary>
    public const string WebForm = "web_form";

    /// <summary>
    /// A double opt-in e-mail.
    /// </summary>
    public const string DoubleOptInEmail = "double_opt_in_email";

    /// <summary>
    /// A signed paper form.
    /// </summary>
    public const string SignedPaper = "signed_paper";

    /// <summary>
    /// The customer portal.
    /// </summary>
    public const string CustomerPortal = "customer_portal";

    /// <summary>
    /// An API webhook.
    /// </summary>
    public const string ApiWebhook = "api_webhook";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [WebForm, DoubleOptInEmail, SignedPaper, CustomerPortal, ApiWebhook];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
