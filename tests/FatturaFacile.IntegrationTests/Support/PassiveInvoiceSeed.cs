// <copyright file="PassiveInvoiceSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The attributes of a received document written straight into the database.
/// </summary>
public sealed record PassiveInvoiceSeed
{
    public string Number { get; init; } = "INV-SEED-1";

    public string DocumentType { get; init; } = "TD01";

    public decimal Net { get; init; } = 100m;

    public decimal Paid { get; init; }

    public string? ApprovalStatus { get; init; }

    public string? Hash { get; init; }

    public int Lines { get; init; } = 2;

    public decimal? ExchangeRate { get; init; }

    /// <summary>
    /// Gets a value indicating whether the document is in the ledger, so that its payments are posted.
    /// </summary>
    public bool Posted { get; init; }
}
