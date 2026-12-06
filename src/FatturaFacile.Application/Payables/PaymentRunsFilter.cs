// <copyright file="PaymentRunsFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The query string of the payment run list as the client sent it.
/// </summary>
/// <param name="Status">The status of the run.</param>
/// <param name="SupplierId">The supplier whose invoices the run pays.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Page">The page.</param>
public sealed record PaymentRunsFilter(string? Status, string? SupplierId, string? PerPage, string? Page);
