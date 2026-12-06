// <copyright file="PayableBatchesFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The raw query string of the batches list (Laravel "PayablesBatchIndexRequest"), with the statuses of the web client.
/// </summary>
/// <param name="Status">The client status ("draft", "pending_approval", "approved", "rejected", "executed" or "cancelled").</param>
/// <param name="PerPage">The page size, validated here (1 to 100).</param>
/// <param name="Page">The page, validated here (1 or more).</param>
public sealed record PayableBatchesFilter(string? Status, string? PerPage, string? Page);
