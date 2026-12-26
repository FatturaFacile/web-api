// <copyright file="OaiEreportSyncBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The filters of a French report synchronisation.</summary>
/// <param name="FiscalId">The fiscal identifier.</param>
/// <param name="State">The state.</param>
/// <param name="Type">The type.</param>
/// <param name="Kind">The kind.</param>
public sealed record OaiEreportSyncBody(string? FiscalId, string? State, string? Type, string? Kind);
