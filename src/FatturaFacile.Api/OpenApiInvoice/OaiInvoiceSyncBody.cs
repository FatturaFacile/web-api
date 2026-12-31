// <copyright file="OaiInvoiceSyncBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The filters of an invoice synchronisation.</summary>
/// <param name="Country">The country.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
/// <param name="State">The states.</param>
/// <param name="Direction">The directions.</param>
public sealed record OaiInvoiceSyncBody(string? Country, string? FiscalId, IReadOnlyList<string>? State, IReadOnlyList<string>? Direction);
