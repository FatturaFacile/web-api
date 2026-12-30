// <copyright file="OaiSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The connection settings. The token is never returned.</summary>
public sealed record OaiSettingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets a value indicating whether the integration is enabled.</summary>
    public bool IsEnabled { get; init; }

    /// <summary>Gets the environment.</summary>
    public string Environment { get; init; } = string.Empty;

    /// <summary>Gets the address of the environment.</summary>
    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a token is stored.</summary>
    public bool HasApiToken { get; init; }

    /// <summary>Gets the timeout in seconds.</summary>
    public int TimeoutSeconds { get; init; }

    /// <summary>Gets a value indicating whether invoices are synchronised periodically.</summary>
    public bool AutoSyncInvoices { get; init; }

    /// <summary>Gets the enabled countries.</summary>
    public IReadOnlyList<string> EnabledCountries { get; init; } = [];

    /// <summary>Gets the webhook address.</summary>
    public string WebhookUrl { get; init; } = string.Empty;

    /// <summary>Gets the webhook secret, only right after a rotation.</summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Gets the outcome of the last test.</summary>
    public string ConnectionStatus { get; init; } = string.Empty;

    /// <summary>Gets when the connection was last tested.</summary>
    public DateTime? LastConnectionTestedAt { get; init; }

    /// <summary>Gets the latency of the last test.</summary>
    public int? LastConnectionLatencyMs { get; init; }

    /// <summary>Gets the message of the last test.</summary>
    public string? LastConnectionMessage { get; init; }
}
