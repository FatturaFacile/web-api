// <copyright file="OaiDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The counters of the company.</summary>
public sealed record OaiDashboardDto
{
    /// <summary>Gets the invoices per state.</summary>
    public IReadOnlyDictionary<string, int> InvoicesByState { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the invoices per country.</summary>
    public IReadOnlyDictionary<string, int> InvoicesByCountry { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the invoices refused or given up.</summary>
    public int InvoicesFailed { get; init; }

    /// <summary>Gets the invoices still on their way.</summary>
    public int InvoicesInFlight { get; init; }

    /// <summary>Gets the receipts per status.</summary>
    public IReadOnlyDictionary<string, int> ReceiptsByStatus { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the registered companies.</summary>
    public int Configurations { get; init; }

    /// <summary>Gets the cashiers.</summary>
    public int Cashiers { get; init; }

    /// <summary>Gets the callbacks that could not be applied.</summary>
    public int WebhooksFailed { get; init; }

    /// <summary>Gets all callbacks received.</summary>
    public int WebhooksReceived { get; init; }

    /// <summary>Gets the failed calls of the last day.</summary>
    [JsonPropertyName("api_calls_failed_24h")]
    public int ApiCallsFailed24Hours { get; init; }

    /// <summary>Gets the calls of the last day.</summary>
    [JsonPropertyName("api_calls_24h")]
    public int ApiCalls24Hours { get; init; }
}
