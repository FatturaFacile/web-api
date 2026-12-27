// <copyright file="OpenApiInvoiceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The configuration section "OpenApiInvoice". The bearer token is stored per company.</summary>
public sealed class OpenApiInvoiceOptions
{
    /// <summary>The name of the section.</summary>
    public const string SectionName = "OpenApiInvoice";

    /// <summary>Gets or sets the address of the live service.</summary>
    public string ProductionBaseUrl { get; set; } = "https://invoice.openapi.com";

    /// <summary>Gets or sets the address of the sandbox.</summary>
    public string SandboxBaseUrl { get; set; } = "https://test.invoice.openapi.com";

    /// <summary>Gets or sets the public address of this API, used in the callbacks; the request address when empty.</summary>
    public string? PublicBaseUrl { get; set; }

    /// <summary>Gets or sets the attempts of a retryable call.</summary>
    public int HttpRetries { get; set; } = 3;

    /// <summary>Gets or sets the first wait between attempts, in milliseconds; it doubles each time.</summary>
    public int RetryBaseMilliseconds { get; set; } = 400;

    /// <summary>Gets or sets the default timeout of a call, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>Gets or sets the most pages of 100 rows a synchronisation reads.</summary>
    public int SyncMaxPages { get; set; } = 20;

    /// <summary>Gets or sets the directory of the downloaded attachments; "App_Data/openapi-invoice" when empty.</summary>
    public string? AttachmentDirectory { get; set; }

    /// <summary>Gets or sets the hosts the signed download addresses may point to, subdomains included.</summary>
    public IReadOnlyList<string> AttachmentHostSuffixes { get; set; } = ["openapi.com", "openapi.it", "amazonaws.com"];

    /// <summary>Gets or sets how long a callback about a document of ours that is not stored yet waits, in seconds.</summary>
    public int CallbackGraceSeconds { get; set; } = 60;

    /// <summary>Gets the address of an environment.</summary>
    /// <param name="environment">The environment.</param>
    /// <returns>The address without a trailing slash.</returns>
    public string HostFor(string environment) =>
        (string.Equals(environment, Domain.OpenApiInvoice.OaiEnvironments.Production, StringComparison.Ordinal) ? ProductionBaseUrl : SandboxBaseUrl).TrimEnd('/');
}
